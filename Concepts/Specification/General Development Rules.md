# Aero Rampage General Development Rules

## 1. Architecture & Organization
- Maintain clean, modular, and scalable architecture.
- Keep files, folders, classes, and namespaces well organized.
- Follow naming conventions and best practices.
- Keep responsibilities separated and avoid unnecessary dependencies.

## 2. Code Quality
- Write clean, readable, maintainable, and reusable code.
- Avoid duplication, overengineering, and unnecessary complexity.
- Prefer simple solutions that are easy to extend.
- Remove unused code, assets, and dependencies.

## 3. Performance & Optimization
- Prioritize smooth gameplay, low memory usage, and small package size.
- Minimize allocations during gameplay and avoid unnecessary processing.
- Use object pooling for frequently spawned objects when appropriate.
- Optimize without sacrificing code clarity.

## 4. Cross-Platform Compatibility
- Target Windows, Android, and iOS from the beginning.
- Initially develop and test on Windows.
- Keep gameplay logic platform-independent.
- Separate input, rendering, audio, and platform-specific functionality.
- Design controls for keyboard and gamepads.
- Consider mobile performance and different screen resolutions.

## 5. Future Multiplayer Support
- Initially implement single-player gameplay.
- Plan for local two-player cooperative gameplay on Windows.
- Both players share the same screen (no split-screen).
- Support keyboard + gamepad or two gamepads.
- Each player must have independent controls, state, lives, and scoring.
- Design player systems to support multiple players without major refactoring.
- Android and iOS will remain single-player only.
- No online or network multiplayer is planned.
- Do not implement multiplayer until explicitly requested.

## 6. Game Design & Maintainability
- Prefer data-driven configuration over hardcoded values.
- Keep gameplay systems modular and independently testable.
- Use consistent coordinate systems and frame-rate-independent movement.
- Handle errors and edge cases gracefully.

## 7. AI Development Workflow
- Make reasonable assumptions and independent decisions when confidence is high and the impact is low.
- Clearly state any assumptions made and briefly explain significant decisions.
- Do not request user input for routine implementation details or decisions that follow established project conventions.
- Ask for clarification only when requirements are ambiguous, the impact is significant, or the decision is difficult to reverse.
- Never silently assume requirements that could affect gameplay, architecture, compatibility, or user experience.
- Follow these rules for every code change.
- Review existing architecture before introducing new code.
- Reuse existing systems instead of creating duplicates.
- Avoid unrelated changes or unnecessary refactoring.
- Explain significant architectural decisions briefly.
- Ensure changes compile and do not break existing functionality.
- Ask before introducing major dependencies or architectural changes.
- When planning, mark large, decoupled workstreams that can run in a separate session as [SESSION] (include file scope; write a handoff prompt only if asked). Everything else uses default execution; keep core coupled systems (physics, movement, main scene wiring) sequential.
