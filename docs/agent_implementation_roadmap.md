# Agent Implementation Roadmap: «هات عيش وتعالى بسرعة!»
*(Phased Handoff Plan — Refactor & Upgrade Existing Prototype, Do Not Start From Scratch)*

> [!IMPORTANT]
> **Instructions for the Implementing Agent**
> You are upgrading an **existing barebones Unity 3D prototype** into the full vision defined in [game_design_and_quest_bible.md](file:///home/ali13yassin/.gemini/antigravity/brain/20e898d6-0fa1-4dc5-9a79-9843544b6034/game_design_and_quest_bible.md).
> **Core Mandate:** **Reuse first.** Audit the existing scenes, player controller, interactables, UI, 3D models, and audio assets before writing new systems. Refactor and layer new mechanics onto what already works instead of rebuilding from zero.

---

## Strict Design Guardrails (Do NOT Violate)

Before touching any code, lock in these non-negotiables from the creative director:
- **Vibe:** ***Scott Pilgrim vs. the World*** meets modern-day Cairo (comic-book pop-ups, bold on-screen SFX like *«طاخ!»*, *«K.O.!»*, *«فكة +٢٠!»*, minimal reading, effortless genre-hopping). Zero Pharaoh tropes.
- **No Game Over:** Pure arcade score-attack (10–15 min runs). Everything is unlocked from Run 1 (no meta-progression grind).
- **Zero Button-Mashing:** Controller-first input built around timing, directional parries, lane flicks, analog sweet-spots, and rhythm.
- **Explicitly CUT Features (Remove if present in the old prototype):**
  - ❌ **No Grocery Integrity Physics** (no soggy bread, cracked eggs, or leaking bags).
  - ❌ **No Tray Balancing** mini-game.
  - ❌ **No frequent/annoying Mama phone calls** or heavy text walls. Use **GTA-style non-intrusive HUD toast notifications** (icon + 2–4 Ammiya words).
  - ❌ **No PlayStation Café quest** and **No Street Football Derby quest**.
- **Language:** All player-facing dialogue, quest titles, comic SFX, and Mama notifications must be in authentic **Egyptian Arabic (Ammiya)** (ensure Unity TextMeshPro RTL/Arabic shaping support is verified early).

---

## Phase 0: Codebase & Asset Audit (Reuse-First Mapping)

**Goal:** Understand everything the barebones prototype already has so we maximize reuse and eliminate dead weight.

### Agent Tasks
1. **Inventory Existing Assets & Scenes:**
   - Map all existing 3D environments (apartment, stairs, street, shops), character models, animations, props, audio clips, and UI prefabs.
   - Identify existing core scripts (player movement, camera, inventory/shopping list, NPC interaction, dialogue, timer/scoring).
2. **Create a Keep / Refactor / Cut Matrix:**
   - **Keep as-is:** Working 3D movement, basic camera, reusable building/street geometry, core audio/input plumbing.
   - **Refactor:** Shopping list UI → visual icon list; old phone/dialogue system → GTA-style HUD toast notifications; old NPC triggers → modular Side Quest spawner hooks.
   - **Cut/Archive:** Any tedious simulation mechanics, hard Game Over triggers, or text-heavy dialogue boxes.
3. **Verify Technical Prerequisites:**
   - Confirm Unity Input System controller bindings work cleanly (sticks, triggers, bumpers, rumble/haptics).
   - Confirm Arabic/RTL font rendering works in TextMeshPro for Ammiya strings and comic pop-ups.

**Exit Criteria:** A concise audit summary mapping existing assets/scripts to Phases 1–5, with zero broken scenes.

---

## Phase 1: The Core Arcade Loop & *Scott Pilgrim* HUD

**Goal:** Turn the barebones prototype into a fun, replayable 10-minute pure-arcade loop even before adding the wild mini-games.

### Agent Tasks
1. **Run State & Score-Attack Manager:**
   - Implement the **No Game Over** run loop: Start at 6th-floor apartment with **200 EGP** + 2–3 randomized starter icon items → Return to apartment door to finish.
   - Track: Run Time, Exact Change (*الفكة*) vs. Chiclets Gum penalty, Completed Side Quests, and Chaos Multiplier.
2. **The 200 EGP *Fakka* Economy:**
   - Shopkeepers check whether the player has small change; paying with an unbroken 200 EGP note either blocks the purchase (pointing to a favor) or hands back **Chiclets gum** (visible `-200 PTS` icon).
3. **GTA-Style Mama HUD Notifications:**
   - Build a sleek, non-intrusive corner toast component (portrait/item icon + 2–4 Ammiya words, auto-dismisses, never pauses gameplay or opens a phone menu).
4. **Mama's Patience Escalation (Yellow → Orange → Red):**
   - *Yellow:* Triggers quick HUD toast updates.
   - *Orange:* Spawns little brother (**ميدو**) as an active street chaser/hazard (reuse any existing NPC/AI follower prefab).
   - *Red:* Triggers **«وضع الطوارئ»** (faster hazards, energetic music shift, glowing comic border, **2x Chaos Multiplier**).
5. **Comic Pop-Up Juice Layer:**
   - Build a lightweight world-space / screen-space comic SFX spawner (*«طاخ!»*, *«فكة +٢٠!»*, *«+٥٠٠!»*).
6. **End Screen — «تفتيش ماما» (Mama's Bag Inspection):**
   - Fast animated tally pulling items & coins out of the bag and awarding Ranks **S+ («ابن ناس بجد»)** through **F («ممنوع من النزول لأسبوع»)** with Ammiya verdicts and an instant **Play Again** button.

**Exit Criteria:** You can play a full start-to-finish run on a controller with snappy comic feedback, GTA-style Mama toasts, *Fakka* tension, and a hilarious graded ending.

---

## Phase 2: Sandbox Shuffling, Shortcuts & Day Modifiers

**Goal:** Make every single run feel noticeably different using the existing street/building footprint.

### Agent Tasks
1. **Run Randomizer & Day Modifiers:**
   - Add a comic splash-screen intro at the front door rolling 1 of the **6 Day Modifiers**:
     1. *«قبل صلاة الجمعة»* (Pre-Friday Prayer Rush — closing shutters + 1.5x NPC speed)
     2. *«ماتش الأهلي والزمالك»* (Derby Night — quiet street + Ahwa crowd bursts on goals)
     3. *«قطع النور»* (Power Cut — dead elevator, generator hum, neon comic outlines)
     4. *«ضيوف على غفلة»* (Surprise Relatives — extra GTA-style HUD list additions)
     5. *«فرح شعبي في الشارع»* (Street Wedding — glowing marquee roadblock + beat-synced dash boosts)
     6. *«أول الشهر»* (Payday Chaos — 1 EGP coins spawn as glowing street pickups; change is ultra-rare)
2. **Shuffling Spawners:**
   - Convert existing NPCs and street obstacles into tagged spawn pools so each run shuffles which roadblocks and side quests appear around the building and block.
3. **Neighborhood Shortcuts (Reuse Existing Geometry):**
   - Wire unlockable traversal hooks: **Rooftop Clothesline Zipline**, **Balcony Basket (`السبت`)** lift to the 6th floor, and the glowing **Koshk Coca-Cola Fridge** portal trigger.

**Exit Criteria:** Starting 3 consecutive runs produces visibly different modifiers, roadblocks, and quest layouts in the same neighborhood.

---

## Phase 3: Mode-Switch Framework + Rare Visual Mama Skill Checks

**Goal:** Build the clean architectural bridge that lets 3D street exploration snap effortlessly into stylized 2D/3D mini-games (and back) without breaking state.

### Agent Tasks
1. **Stylized Mode-Switch Manager:**
   - Create a unified transition controller: Pause 3D street actors → Play a quick *Scott Pilgrim* comic smash-cut / CRT wipe → Load/activate isolated 2D or 3D mini-game prefab/additive scene → Return cleanly to 3D with rewards (score, *fakka*, shortcuts, multipliers).
2. **Shared Reusable Controller Mini-Mechanics:**
   - Build modular, reusable controller components (zero button-mashing):
     - **Analog Dial Sweet-Spot** (Left Stick + controller rumble for haggling/tuning).
     - **Pendulum Swing** (Left Stick momentum + `RB` release).
     - **Shoulder-Weave** (`LS` move + `RS` torso twist for crowds).
3. **Mama's 2 Rare Visual Skill Checks (Max 1–2 per Run):**
   - **«فيديو كول على غفلة!»:** 5-second 3D selfie-camera tilt (`RS`) to hide a ridiculous background behind a loaf of bread.
   - **«اكتم الدوشة!»:** 5-second dual-trigger (`LT`/`RT`) frequency slider to mask street noise on a visual equalizer.

**Exit Criteria:** Any mini-game can be launched via a single trigger call, played cleanly on a controller, and exited back to the exact 3D street spot with rewards applied.

---

## Phase 4: Flagship Genre-Hopping Quests (Alexandria Runner & 2D Fighting Boss)

**Goal:** Deliver the two biggest "wow-factor" *Scott Pilgrim* genre-switches right away to validate the game's signature identity.

### Agent Tasks
1. **Quest 5 — «مشوار إسكندرية في ٦٠ ثانية» (*Subway Surfers* Tram Runner):**
   - Triggered via **عم مجدي's glowing Koshk Fridge** (Subspace Highway cut) → spawns a stylized 3-lane **Alexandria Corniche & Yellow Tram** runner segment (45 seconds).
   - Controls: Crisp `LS` flicks (Left/Right/Jump/Slide) + `RT` dash.
   - Hazards & Pickups: Seagulls, beach umbrellas, tram wires; collect **سندوتشات كبدة** & **فريسكا** before diving back through a *Freska* umbrella into Cairo.
   - Reward: `+3,000 PTS`, breaks 200 EGP into crisp change, speed aura.
2. **Quest 12 — «حودة السايس – راوند ١» (*2D 1v1 Arcade Fighting Game*):**
   - Triggered when **حودة السايس** demands 20 EGP to pass his alley → comic *«راوند ١ — فاييييت!!»* splash into a 2D 1v1 fighter.
   - Controls: `LS` directional guard/parry + `X`/`Y` light/heavy + `RB` special (mashing gets countered!).
   - Boss Moveset: Sonic Whistle Wave (jump/parry), Flying Traffic Cone (duck & punish), Reversing Microbus Summon (leap off bumper for **«ضربة الشبشب القاضية!»** Super K.O.).
   - Reward: Clears street traffic jams + `+2,500 Boss K.O. Score`.

**Exit Criteria:** Both flagship genre-switches are playable end-to-end on a controller, look punchy, and plug directly into the main Cairo errand loop.

---

## Phase 5: Remaining Side Quests (Batched by Shared Mechanics for Maximum Reuse)

**Goal:** Populate the full 12-quest randomized pool efficiently by grouping quests that share underlying mini-game engines.

### Batch A — Rhythm & Timing Engine (Build once, reskin 3x)
- **Quest 2 — «دريفت التوك توك والمراية» (الكابتن سيكا):** 2D comic rhythm-parry deflecting wedding lasers with `RS` synced to a *tabla* beat.
- **Quest 9 — «إعصار المكوجي» (الأسطى فوزي):** 3D rhythm-glide iron (`LS` + `RT` steam) + slow-mo dive-catch for Dad's wedding suit (+2,500 secret bonus).
- **Quest 10 — «شوطة الكشري السريعة» (المعلم سيد):** 2D counter rhythm-flick (`LS`/`RS`) assembling Koshary orders to the ladle beat → rewards hyper-speed Koshary box + *fakka*.

### Batch B — Stealth, Standoff & Reaction Engine
- **Quest 3 — «طابور الفرن البلدي» (الحاجة كوثر والأسطى رجب):** Tune *Robabekya* megaphone (Analog Dial) + 2D top-down vision-cone stealth grid → 3D pita catch.
- **Quest 7 — «زعيم قطط الشارع» (عنتر):** 2D Western standoff flicking `RS` to toss Shawarma scraps on visual ear-twitch cues → unlocks Cat Escort.
- **Quest 11 — «البقال وحرب اللبان» (الحاج مرزوق):** 2D *WarioWare*-style visual tell counter (`RB` *«لأ يا حاج!»*) to reject Chiclets and unlock **«كارت الفكة»**.

### Batch C — Physics, Puzzle & 2D Arcade Engine
- **Quest 1 — «إشارة الدش والغية» (عم محسن):** Roof dish rumble-tuning + 2D CRT mirror-beam deflection puzzle swatting pixelated pigeons → unlocks Rooftop Zipline.
- **Quest 4 — «شاي عم عبده السري» (عم عبده والحاج شلبي):** Brass-scale trigger weighing (`LT`/`RT`) + short 2D psychedelic platformer inside a tea glass → unlocks Bawab Alibi.
- **Quest 6 — «عملية السبت المستحيلة» (طنط سوسن):** 2D vertical cross-section pendulum swing (`LS` + `RB`) → unlocks Express Balcony Basket Lift.
- **Quest 8 — «دكتور الصيدلية» (دكتور مينا):** 2D visual EKG-scribble prescription matching (analog tuning, zero reading) → free Panadol + exact coins.

**Exit Criteria:** All 12 quests are registered in the randomized run pool, using shared modular mini-game controllers with distinct Egyptian visuals and rewards.

---

## Phase 6: Polish, Audio, Haptics & 12-Minute Pacing Balance

**Goal:** Lock in the *Scott Pilgrim* feel, comedic timing, and replayability.

### Agent Tasks
1. **Audio & Haptic Pass:**
   - Layer snappy comic SFX, Cairo street ambience, beat-synced wedding music, and distinct rumble profiles (dish signal lock, haggling sweet-spot, fighting parries).
2. **Pacing & Scoring Tuning:**
   - Playtest 5+ randomized runs to ensure average completion sits cleanly in **10–15 minutes**, S+ rank is challenging yet achievable without exploits, and no combination of Day Modifier + Quest soft-locks the player.
3. **Final Ammiya Pass:**
   - Verify all HUD toasts, quest titles, comic SFX bubbles, and Mama Inspection grades display cleanly in RTL Egyptian Arabic with zero truncation or overflow.
