using System;
using System.Collections.Generic;
using AeroRampage.Bosses;
using AeroRampage.Campaign;
using AeroRampage.Data;
using AeroRampage.Effects;
using AeroRampage.Enemies;
using AeroRampage.Input;
using AeroRampage.Menu;
using AeroRampage.Players;
using AeroRampage.Stages;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

public class AeroRampageGame : Game
{
    // Game logic uses these units. The picture is drawn RenderScale times larger
    // (1920x1080) and then scaled to the window.
    private const int VirtualWidth = 480;
    private const int VirtualHeight = 270;
    private const int RenderScale = 4;

    private readonly GraphicsDeviceManager _graphics;
    private readonly StageDefinition[] _stages = LoadStages();
    private IStageBackground[] _backgrounds = null!; // one per StageBackdrop
    private Texture2D[][] _baseSprites = null!;      // one set per stage
    private int _stage; // index of the stage being flown
    private bool _testRun; // started from the command line; nothing is saved
    private readonly AircraftDefinition[] _aircraft =
        Array.ConvertAll(AircraftDefinition.Ids, AircraftDefinition.Load);
    private readonly IPlayerInput _input =
        new KeyboardGamePadInput(PlayerIndex.One, useKeyboard: true);
    private readonly MenuInput _commands = new();
    private readonly ProgressStore _progress = new(ProgressStore.DefaultPath);
    private readonly TitleScreen _title;
    private bool _inMenu;
    private readonly PauseScreen _pause = new();
    private bool _paused;
    private int _chosen; // index of the aircraft being flown
    private StageRun _run = null!; // only set while a stage is being flown
    private int _shownScore;
    private readonly int? _fixedSeed;
    private readonly bool _startAtBoss;
    private readonly EnemyDefinition[] _enemyTypes = EnemyDefinition.LoadAll();
    private readonly LeviathanDefinition _leviathan = LeviathanDefinition.Load();
    private SpriteBatch _spriteBatch = null!;
    private RenderTarget2D _screen = null!;
    private Texture2D _pixel = null!;
    private Texture2D[] _shipSprites = null!;
    private Texture2D[] _topSprites = null!;
    private StageArt _art = null!;

    /// <param name="seed">Replays the same waves every run; random when omitted.</param>
    /// <param name="startAtBoss">For testing: the boss arrives at once.</param>
    /// <param name="startStage">For testing: fly this stage (from 1) at once.</param>
    public AeroRampageGame(int? seed = null, bool startAtBoss = false, int? startStage = null)
    {
        _startAtBoss = startAtBoss;
        _testRun = startAtBoss || startStage is not null;
        _stage = Math.Clamp(startStage ?? 1, 1, StageDefinition.Count) - 1;
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = VirtualWidth * 3,
            PreferredBackBufferHeight = VirtualHeight * 3
        };
        Window.AllowUserResizing = true;
        IsMouseVisible = true;
        Deactivated += (_, _) => Pause(); // switching to another window pauses a run
        _fixedSeed = seed;
        _title = new TitleScreen(_aircraft);
        _chosen = Math.Max(0, Array.IndexOf(AircraftDefinition.Ids, _progress.Progress.Aircraft));
        if (_testRun) StartRun();
        else OpenMenu();
    }

    private static StageDefinition[] LoadStages()
    {
        var stages = new StageDefinition[StageDefinition.Count];
        for (var i = 0; i < stages.Length; i++) stages[i] = StageDefinition.Load(i + 1);
        return stages;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screen = new RenderTarget2D(
            GraphicsDevice, VirtualWidth * RenderScale, VirtualHeight * RenderScale);
        // A single white pixel, stretched and tinted to draw placeholder shapes.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _backgrounds =
        [
            new Stage1Background(GraphicsDevice, LoadTexture, VirtualWidth, VirtualHeight),
            new CityBackground(GraphicsDevice, LoadTexture, VirtualWidth, VirtualHeight)
        ];
        var buildings = new Dictionary<string, Texture2D>(); // stages share pictures
        _baseSprites = Array.ConvertAll(_stages, stage => Array.ConvertAll(stage.Bases, item =>
        {
            if (!buildings.TryGetValue(item.Sprite, out var texture))
                buildings[item.Sprite] = texture = LoadTexture($"Assets.{item.Sprite}.png");
            return texture;
        }));
        _shipSprites = Array.ConvertAll(
            AircraftDefinition.Ids, id => LoadTexture($"Assets.{id}.png"));
        _topSprites = Array.ConvertAll(
            AircraftDefinition.Ids, id => LoadTexture($"Assets.{id}_top.png"));
        _art = new StageArt(
            _pixel,
            new EffectArt(GraphicsDevice),
            _baseSprites[_stage],
            Array.ConvertAll(_enemyTypes, type => LoadTexture($"Assets.{type.Sprite}.png")),
            LoadBossSprites(),
            LoadTexture("Assets.pickup_weapon.png"),
            LoadTexture("Assets.pickup_health.png"),
            LoadTexture("Assets.girder.png"),
            LoadTexture("Assets.tunnel_wall.png"));
    }

    private LeviathanSprites LoadBossSprites()
    {
        Texture2D[] Damaged(string part, int count)
        {
            var pictures = new Texture2D[count];
            for (var i = 0; i < count; i++)
                pictures[i] = LoadTexture($"Assets.leviathan_{part}{i + 1}_damaged.png");
            return pictures;
        }

        return new LeviathanSprites(
            LoadTexture("Assets.leviathan.png"),
            LoadTexture("Assets.leviathan_siege.png"),
            LoadTexture("Assets.leviathan_overload.png"),
            LoadTexture("Assets.leviathan_destroyed.png"),
            Damaged("turret", _leviathan.Turrets.Length),
            Damaged("bay", _leviathan.MissileBays.Length),
            Damaged("engine", _leviathan.Engines.Length),
            LoadTexture("Assets.enemy_drone.png"),
            LoadTexture("Assets.drone_guardian.png"));
    }

    private Texture2D LoadTexture(string name)
    {
        using var stream = GameData.Open(name);
        return Texture2D.FromStream(GraphicsDevice, stream, DefaultColorProcessors.PremultiplyAlpha);
    }

    protected override void Update(GameTime gameTime)
    {
        _commands.Update();
        if (_paused)
        {
            if (IsActive) UpdatePause();
            base.Update(gameTime);
            return;
        }

        var seconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Background.Update(seconds);

        if (_inMenu)
        {
            if (IsActive) UpdateMenu();
        }
        else if (_run.IsOver && _commands.Back)
            OpenMenu();
        else if (_run.IsOver && _commands.Restart)
        {
            if (_run.IsClear) OpenMenu();
            else StartRun();
        }
        else if (_commands.Pause)
            Pause();
        else
            UpdateRun(seconds);

        base.Update(gameTime);
    }

    private void UpdateRun(float seconds)
    {
        var wasClear = _run.IsClear;
        _run.Update(seconds);
        if (_run.IsClear && !wasClear && !_testRun) _progress.CompleteStage(_stages[_stage].Id);
        if (_run.Player.Score != _shownScore) UpdateTitle();
    }

    // The seed is shown so an interesting run can be replayed with --seed.
    private void UpdateTitle()
    {
        _shownScore = _run.Player.Score;
        Window.Title = $"Aero Rampage - Score {_shownScore} - Seed {_run.Seed}";
    }

    private void Pause()
    {
        if (_inMenu || _paused || _run.IsOver) return;
        _paused = true;
        _pause.Open();
    }

    private void UpdatePause()
    {
        var action = _pause.Update(_commands, ClickInGame());
        if (action == PauseAction.None) return;

        _paused = false;
        if (action == PauseAction.Quit) OpenMenu();
    }

    // Where the mouse was just clicked, in game units; null outside the picture.
    private Point? ClickInGame()
    {
        if (_commands.Click is not { } mouse) return null;

        var view = ViewArea();
        if (view.Width <= 0 || !view.Contains(mouse)) return null;

        return new Point(
            (mouse.X - view.X) * VirtualWidth / view.Width,
            (mouse.Y - view.Y) * VirtualHeight / view.Height);
    }

    private void UpdateMenu()
    {
        var action = _title.Update(_commands, ClickInGame());
        if (action == MenuAction.None) return;
        if (action == MenuAction.Exit)
        {
            Exit();
            return;
        }

        _chosen = _title.Selected;
        _progress.RememberAircraft(AircraftDefinition.Ids[_chosen]);
        var from = action == MenuAction.Continue ? _progress.Progress.Checkpoint : null;
        _stage = from is null ? _title.Stage - 1 : Math.Max(0, StageIndex(from.Stage));
        StartRun(from);
    }

    private int StageIndex(string id) => Array.FindIndex(_stages, stage => stage.Id == id);

    // The menu keeps the first stage's scenery.
    private IStageBackground Background =>
        _backgrounds[(int)(_inMenu ? StageBackdrop.Mountains : _stages[_stage].Backdrop)];

    private void OpenMenu()
    {
        _inMenu = true;
        _testRun = false;

        // Finishing a stage opens the next one.
        var unlocked = 1;
        while (unlocked < _stages.Length && _progress.IsCompleted(_stages[unlocked - 1].Id))
            unlocked++;

        var checkpoint = _progress.Progress.Checkpoint;
        var resume = checkpoint is null ? -1 : StageIndex(checkpoint.Stage);
        var status = "";
        if (resume >= 0)
        {
            var sections = _stages[resume].Sections.Length;
            status = checkpoint!.Section >= sections
                ? $"CONTINUE: STAGE {resume + 1} BOSS"
                : $"CONTINUE: STAGE {resume + 1} PART {checkpoint.Section + 1}/{sections}";
        }
        else if (_progress.IsCompleted(_stages[0].Id)) status = "STAGE 1 COMPLETE";

        _title.Open(_chosen, unlocked, resume >= 0, status);
        Window.Title = "Aero Rampage";
    }

    /// <param name="from">Where to resume; the start of the stage when null.</param>
    private void StartRun(Checkpoint? from = null)
    {
        // At start-up the textures are not loaded yet; LoadContent picks the set then.
        if (_art is not null) _art = _art with { Bases = _baseSprites[_stage] };
        _run = new StageRun(_stages[_stage], _enemyTypes, _leviathan, _aircraft[_chosen], _input,
            VirtualWidth, VirtualHeight, _fixedSeed ?? Random.Shared.Next(100_000),
            from, _startAtBoss && _testRun);
        if (!_testRun) _run.CheckpointReached += _progress.ReachCheckpoint;
        _inMenu = false;
        _paused = false;
        UpdateTitle();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(_screen);
        _spriteBatch.Begin(
            samplerState: SamplerState.LinearClamp,
            transformMatrix: Matrix.CreateScale(RenderScale));
        Background.Draw(_spriteBatch);
        if (_inMenu)
            _title.Draw(_spriteBatch, _pixel, _topSprites);
        else
            DrawStage();
        _spriteBatch.End();

        // Scale to the window, keeping the aspect ratio (black bars if needed).
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(samplerState: SamplerState.LinearClamp);
        _spriteBatch.Draw(_screen, ViewArea(), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // The part of the window the picture fills.
    private Rectangle ViewArea()
    {
        var view = GraphicsDevice.PresentationParameters;
        var scale = Math.Min(
            view.BackBufferWidth / (float)VirtualWidth,
            view.BackBufferHeight / (float)VirtualHeight);
        var width = (int)(VirtualWidth * scale);
        var height = (int)(VirtualHeight * scale);
        return new Rectangle(
            (view.BackBufferWidth - width) / 2,
            (view.BackBufferHeight - height) / 2,
            width, height);
    }

    private void DrawStage()
    {
        _run.Draw(_spriteBatch, _art, _shipSprites[_chosen], _topSprites[_chosen]);
        if (_paused) _pause.Draw(_spriteBatch, _pixel);
        if (!_run.IsOver) return;

        PixelText.DrawCentered(_spriteBatch, _pixel, _run.IsClear ? "STAGE CLEAR" : "GAME OVER",
            VirtualWidth / 2, 120, 6, Color.White);
        PixelText.DrawCentered(_spriteBatch, _pixel,
            _run.IsClear ? "ENTER: MENU" : "ENTER: RETRY   ESC: MENU",
            VirtualWidth / 2, 160, 2, Color.White);
    }
}
