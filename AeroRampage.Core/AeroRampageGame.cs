using System;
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
    private readonly StageDefinition _stage = StageDefinition.LoadStage1();
    private Stage1Background _background = null!;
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
    public AeroRampageGame(int? seed = null, bool startAtBoss = false)
    {
        _startAtBoss = startAtBoss;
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
        if (startAtBoss) StartRun();
        else OpenMenu();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screen = new RenderTarget2D(
            GraphicsDevice, VirtualWidth * RenderScale, VirtualHeight * RenderScale);
        // A single white pixel, stretched and tinted to draw placeholder shapes.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _background = new Stage1Background(
            GraphicsDevice, LoadTexture, VirtualWidth, VirtualHeight);
        _shipSprites = Array.ConvertAll(
            AircraftDefinition.Ids, id => LoadTexture($"Assets.{id}.png"));
        _topSprites = Array.ConvertAll(
            AircraftDefinition.Ids, id => LoadTexture($"Assets.{id}_top.png"));
        _art = new StageArt(
            _pixel,
            new EffectArt(GraphicsDevice),
            Array.ConvertAll(_stage.Bases, item => LoadTexture($"Assets.{item.Sprite}.png")),
            Array.ConvertAll(_enemyTypes, type => LoadTexture($"Assets.{type.Sprite}.png")),
            LoadBossSprites(),
            LoadTexture("Assets.pickup_weapon.png"),
            LoadTexture("Assets.pickup_health.png"));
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
        _background.Update(seconds);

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
        if (_run.IsClear && !wasClear && !_startAtBoss) _progress.CompleteStage(StageRun.StageId);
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
        StartRun(action == MenuAction.Continue ? _progress.Progress.Checkpoint : null);
    }

    private void OpenMenu()
    {
        _inMenu = true;
        var checkpoint = _progress.Progress.Checkpoint;
        var status = checkpoint is null
            ? (_progress.IsCompleted(StageRun.StageId) ? "STAGE 1 COMPLETE" : "")
            : checkpoint.Section >= _stage.Sections.Length
                ? "CONTINUE: STAGE 1 BOSS"
                : $"CONTINUE: STAGE 1 PART {checkpoint.Section + 1}/{_stage.Sections.Length}";
        _title.Open(_chosen, checkpoint is not null, status);
        Window.Title = "Aero Rampage";
    }

    /// <param name="from">Where to resume; the start of the stage when null.</param>
    private void StartRun(Checkpoint? from = null)
    {
        _run = new StageRun(_stage, _enemyTypes, _leviathan, _aircraft[_chosen], _input,
            VirtualWidth, VirtualHeight, _fixedSeed ?? Random.Shared.Next(100_000),
            from, _startAtBoss);
        _run.CheckpointReached += _progress.ReachCheckpoint;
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
        _background.Draw(_spriteBatch);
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
