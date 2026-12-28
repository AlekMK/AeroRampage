# High-Level Game Architecture & Feature Planning

- **Campaign System:** Support multiple campaign stages that unlock sequentially as players progress.
- **Progress Saving:** Persist unlocked and completed stages between game sessions.
- **Stage Selection:** Allow players to individually select and replay any unlocked stage.
- **Aircraft Selection:** Allow players to choose Falcon, Viper, or Titan before starting each stage.
- **Weapon Progression:** Start every stage at weapon Level 1, with upgrades available during gameplay up to Level 3.
- **Hybrid Procedural Generation:** Combine procedurally generated enemy encounters with predefined stage themes and scripted events.
- **Difficulty Progression:** Gradually increase difficulty throughout each stage using configurable difficulty curves.
- **Enemy Variety:** Randomize enemy formations, spawn positions, attack patterns, and encounters within stage-specific rules.
- **Boss Encounters:** End each campaign stage with a predefined boss featuring scripted attack phases and destructible components.
- **Procedural Reproducibility:** Use random seeds to reproduce encounters for debugging and testing.
- **Performance & Balance:** Ensure generated encounters remain fair, playable, and optimized for Windows and mobile.
- **Future Endless Mode:** Design systems to support an optional endless mode with procedurally generated stages.
- **Future Local Co-op:** Plan for two-player shared-screen gameplay on Windows using keyboard + gamepad or two gamepads, while keeping mobile single-player.
- **Modular Architecture:** Keep campaign, stage generation, difficulty, progression, and boss systems independent, configurable, and reusable.
- **Implementation Timing:** Plan for these features architecturally now, but implement their details only when explicitly requested.
