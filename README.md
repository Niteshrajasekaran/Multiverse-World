# MULTIVERSE WORLD

A brand-new Unity 3D action-adventure project, built independently from the earlier `game` repository.

## Unity version
Unity 6000.7.1f1 (Unity 6).

## First playable foundation
- Runtime-generated third-person test world with ground, landmarks, trees and lighting.
- Keyboard movement, mouse-look camera, jump and sprint.
- Elemental energy attacks with starter powers and cycling.
- Hand-to-hand combat: three-hit light combo, heavy strike, blocking and directional dodge, with stamina and knockback.
- Procedural forearm motion as a temporary combat visual; full-body motion-captured animation requires a rig/animation assets.
- High-frame-rate defaults targeting up to 120 FPS, with reduced-cost shadows and quality settings.
- Hostile creatures with health, pursuit and defeat rewards.
- HUD for health, level, XP, selected power and controls.
- Procedural visuals; no external asset packs required.

## Open the project
1. Clone or download this repository.
2. In Unity Hub choose **Add > Add project from disk** and select the repository folder.
3. Open it with Unity **6000.7.1f1**.
4. Open any scene or create an empty scene. The runtime bootstrap creates the initial world when entering Play mode.
5. Press Play.

## Controls
- WASD: move
- Mouse: look
- Space: jump
- Left Shift: sprint
- Left mouse: elemental blast
- R: light melee combo
- F: heavy melee strike
- Hold right mouse: block
- Q: dodge
- Tab: cycle unlocked starter powers

## Status and roadmap
This is a clean new playable foundation, not a finished AAA game. It uses procedural placeholder art and starter systems. Full character rigs/animations, authored 50-universe content, quests, production-grade networking, voice chat, platform builds and QA remain future milestones. No Unity Editor compilation, performance benchmark or device build has been run from this repository yet. The 120 FPS setting is a target/cap, not a guarantee; realistic character models, motion capture, advanced materials, post-processing and environment assets still need to be added and tuned.
