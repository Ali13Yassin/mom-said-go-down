# Phase 0: Codebase & Asset Audit — «هات عيش وتعالى بسرعة!»

This document completes **Phase 0** of [`agent_implementation_roadmap.md`](./agent_implementation_roadmap.md) by mapping the existing Unity 3D prototype (`Assets/MomSaidGoDown/`) to the new *Scott Pilgrim*-meets-Cairo sandbox design in [`game_design_and_quest_bible.md`](./game_design_and_quest_bible.md).

---

## 1. Live-Editor Workflow (Zero Unity Restarts)

Because Unity Editor (`6000.6.11f1`) is already open for phase-by-phase testing:
- We **do not** run Unity CLI `-batchmode` while the Editor is open (Unity locks the project directory).
- Instead, each phase follows this fast loop:
  1. Edit/add C# scripts (and any 2D sprites / audio clips under `Resources/`).
  2. Run `dotnet build Assembly-CSharp.csproj --no-restore` in the terminal to verify zero compile errors before you switch windows.
  3. Alt-Tab to your already-open Unity Editor → Unity auto-compiles in ~2 seconds (no restart).
  4. If scenes, prefabs, or `GameContent` assets changed, click **Mom Said Go Down → 1. Build Everything** in the Unity menu bar, then press **Play**.

---

## 2. Keep / Refactor / Cut Matrix

### Keep As-Is (High Reuse Value)
| Existing File(s) | Role in New Design |
|---|---|
| `Scripts/Core/ArabicText.cs`, `RtlText.cs`, `UIFont.cs` | Already handles Egyptian Arabic contextual shaping, lam-alef, BiDi numbers/Latin, rich-text colors, and word-wrap on uGUI `Text` (no TextMeshPro migration needed; optionally drop a bold comic Arabic TTF at `Resources/Fonts/GameFont.ttf`). |
| `Scripts/World/WorldKit.cs`, `MaterialLibrary.cs` | Core procedural geometry & textured material cache (tiles, granito, plaster, asphalt, rug, wood). |
| `Scripts/Levels/Builders/BuildingKit.cs`, `StreetKit.cs`, `LevelScaffold.cs` | Procedural Cairo facades, balconies, laundry, Ramadan bunting, tuk-tuks, taxis, microbus, ahwa café, vendor carts, kiosks, streetlights, and URP lighting/SSAO rig. |
| `Scripts/Characters/CharacterBuilder.cs`, `CharacterRig.cs`, `DogRig.cs`, `PropBuilder.cs` | Stylized cartoon character rigs (idle/walk/run/jump/talk/expressions) & vehicles (`TukTuk_Red/Blue`, `Microbus`, `Car_Taxi`, `GasCylinder`, `Basket`). |
| `Scripts/Player/PlayerController.cs`, `CameraController.cs`, `PlayerInteraction.cs`, `CarryVisual.cs` | Solid 3rd-person `CharacterController` + wall-safe orbit camera + proximity interactables (will tune speed/feel and add controller auto-follow + shoulder-weave). |
| `Scripts/NPC/NPCController.cs`, `TrafficMover.cs`, `ObjectiveMarker.cs` | Reusable patrol/wander/chase NPCs (ideal base for little brother **ميدو** on rollerblades & street crowd) + traffic lanes + 3D waypoint. |
| `Scripts/Core/Bootstrap.cs`, `GameEvents.cs`, `SaveManager.cs`, `SceneLoader.cs` | Persistent `GameSystems` root with `EventSystem` + `InputSystemUIInputModule`, string event bus, and settings persistence. |

### Refactor / Upgrade
| Existing File(s) | What Changes & Which Phase |
|---|---|
| `Scripts/Core/GameInput.cs` | **Phase 1 & 3:** Fix line 108 bug (`if (k == null) return false;` disables gamepad buttons when no keyboard is present). Add radial stick deadzones, frame-rate-independent right-stick look, analog `LT`/`RT` triggers (for scale weighing & noise-equalizer), `LB`/`RB` (parry, special, Chiclets reject, basket tug), `GameInput.Rumble(...)`, and active-device glyph switching. |
| `Scripts/Systems/RunState.cs`, `Economy.cs`, `ScoreManager.cs` | **Phase 1:** Shift from 300 EGP + 0–100 score to **200 EGP unbroken bill + *Fakka* crisis + Chiclets gum (`-200 PTS`)**, **Chaos Multiplier**, **No Game Over**, and **S+ («ابن ناس بجد») → F («ممنوع من النزول لأسبوع»)** animated Bag Inspection (*«تفتيش ماما»*). |
| `Scripts/Systems/TimerManager.cs` | **Phase 1:** Remove hard Game Over at 0s; convert to run stopwatch + **Mama's Patience Meter** (Yellow → Orange Mido chaser → Red **«وضع الطوارئ»** 2x Chaos Multiplier). |
| `Scripts/UI/UIKit.cs`, `UIFx.cs`, `UIManager*.cs` | **Phase 1:** Add *Scott Pilgrim* comic pop-up SFX spawner (*«طاخ!»*, *«K.O.!»*, *«فكة +٢٠!»*), **GTA-style non-intrusive Mama HUD toasts** (icon + 2–4 Ammiya words), visual icon shopping list, and full controller `EventSystem` focus selection (`ISelectHandler`/`IDeselectHandler`). |
| `Scripts/Levels/Builders/ApartmentBuilder.cs` | **Phase 2:** Upgrade `TopFloor` from `5` → `6`, add walkable **Roof (`السطح`)** with satellite dish, pigeon coop, and clothesline zipline anchor, and add the **Balcony Basket (`السبت`)** shaft connecting the 6th-floor balcony to the street. |
| **New Unified Sandbox Scene** (`SandboxBuilder.cs`) | **Phase 1–2:** Combine `ApartmentBuilder` + `StreetKit` + `BuildingKit` into one seamless **«شارع المحطة»** scene featuring all **8 storefronts** (الفرن، البقال، العطار، المكوجي، الصيدلية، الكشري، القهوة، الكشك + glowing Coca-Cola fridge) so shortcuts, Mido chases, and Day Modifiers all operate in one continuous space. |
| `Scripts/Systems/RandomEventManager.cs` | **Phase 2:** Evolve into **Day Modifier Roller** (6 modifiers with comic splash screen) + **Shuffling Side-Quest & Roadblock Spawner**. |
| `Scripts/Audio/AudioManager.cs` + `Editor/ProjectBuilder.cs` | **Phase 1 & 6:** Fix `ProjectBuilder.BuildAudio()` so dropping `.mp3`/`.ogg`/`.wav` replacements in `Resources/Audio/` is never overwritten by `SoundSynth`, protect `Resources/Minigames/` from `Prepare()` wipes, and add `WorldAudioEmitter` for spatial café/bawab/tuk-tuk music. |

### Cut / Archive (Per Strict Guardrails)
| Existing File(s) / Behavior | Reason |
|---|---|
| `Scripts/Systems/PhoneCallManager.cs` (blocking phone call menus) | Replaced by **GTA-style corner HUD toasts** (90%) + **2 rare 5-second visual skill checks** (10%: *«فيديو كول على غفلة!»* & *«اكتم الدوشة!»*). |
| `TimerManager` Game Over (`LevelManager.Fail`) | **No Game Over** guardrail — players always finish at the apartment door for S+..F ranking. |
| `Level01Director`..`Level05Director` scripted linear flow & multi-page dialogue walls (`neighbor_l1`, `mom_list`, etc.) | Replaced by concise 1-line Ammiya barks, icon prompts, and the 12 modular *Scott Pilgrim* side quests. |
| `KickBall.cs` (street football / kid ball minigame) | Cut per guardrail (*no Street Football Derby quest*). |
| `SaveManager` level-unlock gating (`unlockedLevel`) | Cut per **Pure Arcade** guardrail — everything unlocked from Run 1. |
| `docs/Assembly-CSharp.csproj` | Accidental duplicate of `agent_implementation_roadmap.md` (safe to delete). |

---

## 3. Technical Readiness Checklist

- **Unity Version:** `6000.6.11f1` (URP 17.6, Input System 1.20.1, uGUI 2.6.0).
- **CLI Compile Verification:** `/usr/bin/dotnet` is installed for instant `dotnet build Assembly-CSharp.csproj --no-restore` checks.
- **Arabic / RTL:** Existing `ArabicText` + `RtlText` works out of the box on uGUI `Text` with zero extra packages.
- **2D / 3D Mode-Switch & Out-of-Bounds Setpiece Architecture (Phase 3–5):**
  - **2D Mode-Switches** (Quests 1, 2-rhythm, 3-stealth, 4, 6, 7, 8, 10, 11, 12-fighter) will run on a dedicated `ModeSwitchCanvas` (ScreenSpaceOverlay, sortingOrder 50) with comic smash-cut wipes, pausing 3D street actors cleanly via `GameManager.Instance.Lock(this)`.
  - **Out-of-Bounds 3D Setpiece Maps** (built disabled far out-of-bounds at `x = 600, 1200, 1800...` so there is **zero scene-loading hitch**):
    - **Alexandria Corniche & Yellow Tram Runner (Quest 5):** 3am Magdy's Koshk fridge looks like a **completely normal red soda fridge** (zero spoiler labels). Only after asking him for help getting to Alexandria does a short cutscene play where he winks, swings the fridge door open to reveal the subspace glow, and lets you step into the out-of-bounds Alexandria Corniche map!
    - **Tok-Tok Drift & Wedding Stage Alley (Quest 2):** Dedicated out-of-bounds neon alley + *Farah Sha'bi* marquee setpiece map with its own intro cutscene and laser-deflection climax.
    - **Other bespoke setpieces** (e.g., Houda the Sayes neon parking arena, Makwagi steam-iron dive) each get isolated out-of-bounds staging when needed.
- **2D Asset Generation Ownership:** User generates all 2D art assets externally; code provides clean comic-styled procedural fallbacks that automatically load PNG sprites from `Assets/MomSaidGoDown/Resources/Minigames/<quest_id>/` as soon as they are dropped in.
