# أمك قالتلك انزل — MOM SAID GO DOWN!

An Egyptian comedy-adventure in 3D. Mom sends you downstairs for bread. Then sugar. Then milk ("the blue cap, not the red one!"). Then she keeps calling. You get past the nosy neighbour, cross a street full of tuk-tuks, survive the supermarket and a never-ending errand, and come home for Mom's final inspection.

- **Engine:** Unity **6000.6.12f1**, Universal Render Pipeline 17.6, Input System 1.20
- **Platform built and tested:** Windows 64-bit
- **Language:** Egyptian Arabic (Masri) in Arabic script, with right-to-left text shaping

---

## How to open and run

1. In Unity Hub, choose **Add → Add project from disk** and pick `C:\Users\najwa\MomSaidGoDown`. Open it with **6000.6.12f1**.
2. Open `Assets/MomSaidGoDown/Scenes/MainMenu.unity` (or use the menu **Mom Said Go Down → Open Main Menu Scene**).
3. Press **Play**.

To play the built game without Unity, run `Builds/Windows/MomSaidGoDown.exe`.

### Regenerating the game content
Levels, prefabs, materials, audio and content assets are generated from code, so they stay consistent with the scripts:

- **Mom Said Go Down → 1. Build Everything**: rebuilds the ScriptableObjects, WAV audio, materials, textures, post-processing profiles, prefabs, the 6 scenes and the build settings.
- **Mom Said Go Down → 2. Build Windows Player**: builds to `Builds/Windows/`.

You can also run it from the command line:
```bash
"C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe" -batchmode -projectPath "C:\Users\najwa\MomSaidGoDown" -executeMethod MomGame.EditorTools.ProjectBuilder.BatchBuildAllAndPlayer -logFile build.log
```
Audio files you have replaced in `Resources/Audio` are kept when you rebuild. Everything under `Generated/`, `Prefabs/` and `Resources/Content/` is recreated on each rebuild.

### Automated play test
```bash
Builds/Windows/MomSaidGoDown.exe -autotest -screen-fullscreen 0 -autotestlog results.txt -autotestshots shots
```
The game plays itself through the real systems and writes a PASS/FAIL report plus screenshots. It covers all 5 levels, movement, jumping, the stairs, camera, dialogue, phone calls, shops, checkout, endings, game over/retry, pause, save/load and the menus. **Last result: 82 passed, 0 failed, 0 runtime errors.**

---

## Controls

| Action | Keyboard / mouse | Gamepad |
|---|---|---|
| Move | W A S D / arrow keys | Left stick |
| Camera | Mouse (scroll wheel zooms) | Right stick |
| Run (uses stamina) | Shift | Left stick click |
| Jump | Space | A / South |
| Interact / talk / buy | E | X / West |
| Answer Mom's call | Q (or click رد) | Y / North |
| Advance dialogue | Space / E / Enter (or click the box) | A |
| Bag and list (inspect items) | Tab / I | Select |
| Pause | Esc / P | Start |

---

## Difficulty and challenge

Choose **سهل / عادي / صعب** on the main menu (or in Settings; it applies from the next level).

| | Easy | Normal | Hard |
|---|---|---|---|
| Level timers | ×1.35 | ×1.0 | ×0.8 |
| Traffic speed | ×0.85 | ×1.1 | ×1.35 |
| Drivers brake for you | a lot | some | barely |
| Time lost when hit | 3 s | 5 s | 8 s |
| Sprint stamina drain | low | medium | high |
| Bag weight slowdown | light | medium | heavy |
| Random events | rarer | normal | more often |
| Cashier short-change | 10 EGP | 10 EGP | 20 EGP |

Also on every difficulty:
- Sprinting drains stamina. When it runs out you have to walk until it recovers.
- The more you carry, the slower you walk (the bag shows "تقيلة!").
- Level 4 has two street dogs that can chase you more than once.
- Level 1 has a furniture barricade on floor 4 that you must jump over.


| # | Scene | What happens |
|---|---|---|
| 1 | **النزول من البيت** (`Level01_Home`) | A 6-storey building, with home on the 5th floor. Mom's list and the 300 EGP. Find the keys (the door is locked without them). The elevator breaks. Take the tiled switch-back stairs and jump the movers' barricade on floor 4. Mom calls about milk. Karim's football bounces at you on floor 2. Um Sayed blocks the stairs and talks: listen politely or be rude. Greet Am Abdo the bawab and leave. |
| 2 | **الحارة المصرية** (`Level02_Hara`) | A 240 m street crossed by a busy side street. Tuk-tuks, taxis, a microbus and a slow donkey cart (they honk and knock you back), kids running across, a prankster who points you the wrong way, a foul cart and a fruit cart on the pavement, wrong directions from Am Hassan and correct ones from Um Hani. Buy 5 *baladi* loaves, not *fino*, then reach the supermarket. |
| 3 | **السوبر ماركت** (`Level03_Supermarket`) | A bigger store: 6 aisles, 6 fridges, 6 shoppers. The wrong tea sits near the entrance and the right one at the back; the blue and red milk are at opposite ends. Take a basket. Mom calls to add butter and Al-Falaha tea (not Al-Nakhla). Look-alike products sit side by side: sugar/salt and blue/red milk caps. Butter is sold out, so Mom swaps it for ghee. A random price rise. Pay at the cashier, who short-changes you by 10 EGP the first time, so complain. |
| 4 | **مشوار مش هيخلص** (`Level04_Errand`) | A street grid: a 180 m main street and two 140 m side streets, from the supermarket at the north end to home at the south end. Deliver Haj Saeed's parcel to Auntie Nadia. Buy medicine (pharmacy), vegetables (cart), a phone card (kiosk) and pick up the ironed shirt. Random events: dog chase, power cut (shops close), 10-pound cards sold out (buy 2×5), Mom changes tomatoes to cucumbers, cousin Hamada drags you to the café, Am Hassan needs help with a gas cylinder. Timer: 5:30. |
| 5 | **المواجهة الأخيرة** (`Level05_Inspection`) | Back home. Tip the bawab (optional). The elevator works today. Mom inspects every item, comments on wrong brands and missing things, counts the change, gives your ending, then asks: "طب ما تنزل تجيبلي حاجة تانية؟" |

**Endings:** Perfect Son (no errors) · Almost Perfect (one error) · Disaster (two or more) · Legendary Failure (no bread).

**Score out of 100:** correct items 40, money and change 20, time 15, mistakes and missed calls 10, optional objectives 15.

---

## Implemented mechanics

- **Third-person controller:** `CharacterController`, camera-relative movement, run, jump with coyote time, ground detection, smooth turning, knockback, footsteps.
- **Camera:** mouse orbit with smoothing, scroll zoom, a sphere-cast so it doesn't clip through walls, and a close-up during dialogue. It's a custom camera rather than Cinemachine, because the Cinemachine package isn't installed in this project and a code-built rig keeps the generated scenes free of package dependencies.
- **Characters:** big-headed cartoon characters built from primitives, with procedural animation: idle breathing, walk and run cycles, jump pose, talking gestures, waving, blinking, facial expressions (happy, angry, surprised, sad) and carrying bags or the basket.
- **Mission system** (`QuestManager`): required and optional objectives, hidden objectives revealed during play, dynamic text such as "(3/4)".
- **Shopping list** (`ShoppingListManager`): quantities, alternatives (2×5 instead of 1×10), changes during play from calls, and done/not-done styling.
- **Inventory** (`InventoryManager`): quantities, an inspection panel, and tracking of wrong or missing items.
- **Money** (`MoneyManager`, `SupermarketBasket`): budget, insufficient-funds handling, payment in round notes and the short-change check.
- **Timer** (`TimerManager`): per-level countdown, low-time warning plus a nag call from Mom, ticking in the last seconds, game over at zero.
- **Phone calls** (`PhoneCallManager`): ringing, Q to answer, your reply choice, and list changes. A missed call counts against you, and its instructions arrive by SMS so the game stays completable.
- **Dialogue** (`DialogueManager`): typewriter text, choices that branch and fire events, expressions and placeholder voices.
- **NPCs** (`NPCController`): idle, wander, patrol and scripted moves; they look at you; a street dog chases you.
- **Random events** (`RandomEventManager`): weighted and guarded, so an event only fires when it can't block the main objectives.
- **Save system** (`SaveManager`): JSON save of unlocked levels, Continue run, achievements and best score; settings stored in PlayerPrefs.
- **Navigation HUD:** an on-screen objective waypoint with distance in metres (clamped to the screen edge when the target is off-screen), and a rotating circular minimap on the street levels (can be turned off in Settings).
- **UI polish:** buttons scale on hover, windows pop in, money changes float up as +/- popups, and the stamina bar fades in while you sprint.
- **UI** (`UIManager`): main menu, level select, achievements (10), settings (volumes, sensitivity, invert Y, fullscreen, quality, reset progress), HUD, pause, shop, inspection, checkout, inventory, level complete, game over, final score, and a loading screen with tips.
- **Arabic text** (`ArabicText`, `RtlText`): contextual letter shaping including lam-alef, right-to-left reordering that keeps numbers and Latin text left-to-right, rich-text colour support, and word wrapping measured against the font.
- **Audio** (`SoundSynth`, `AudioManager`): every sound is synthesised and exported as a replaceable WAV. Includes a maqam Hijaz menu and game loop with a maqsum darbuka beat, street, home and shop ambience, honks, phone ring, footsteps, barks, coins and "voices". Separate music and SFX volumes.
- **Visuals:** URP with screen-space ambient occlusion, 4 shadow cascades up to 90 m, bloom, neutral tonemapping, colour grading and vignette; warm sun, procedural sky and fog. Procedural textures for Egyptian floor tiles, granito, plaster, pavers, asphalt and a rug. Buildings have balconies with laundry, shutters, AC units, satellite dishes, water tanks, rooftop rebar, shop awnings and Arabic signs. Streets have Ramadan bunting and lanterns (fawanees), sagging power cables, black-and-white painted kerbs, plastic chairs, crates, trash bags, a sabeel water cooler and puddles. Also minarets, a donkey cart, tuk-tuks, a microbus, a black-and-white taxi, a café with shisha and backgammon, a kiosk and vendor carts.

## Project layout
```
Assets/MomSaidGoDown/
  Scripts/Core       input, events, Arabic text, save, scene loading, bootstrap, AutoPilot
  Scripts/Data       ScriptableObject definitions + GameContent (all dialogue, products, calls, levels, events)
  Scripts/Systems    GameManager, money/inventory/list, quests, timer, score, dialogue, phone, random events
  Scripts/Player     controller, camera, interaction, carry visuals
  Scripts/Characters character/prop/vehicle builders + rigs
  Scripts/NPC        NPC, traffic, dog, football, objective marker
  Scripts/Interaction interactables, shops, product shelves, trigger zones
  Scripts/Levels     LevelManager, directors (one per level), builders
  Scripts/UI         UIKit + UIManager (HUD, dialogue, phone, shop, menus)
  Editor/ProjectBuilder.cs   generates everything
  Resources/Content  products, dialogues, calls, levels, events (ScriptableObjects)
  Resources/Audio    generated WAVs (replaceable)
  Prefabs/           player, family/neighbour NPCs, vehicles
  Scenes/            MainMenu + Level01..Level05
  Generated/         materials, textures, post-processing profiles
```

## Known limitations and assets to replace

- **Font:** Arabic uses a dynamic OS font (Tahoma/Arial), which works on Windows. For other platforms or a more stylised look, add an Arabic TTF/OTF (for example Cairo or Noto Naskh Arabic, both OFL-licensed) at `Assets/MomSaidGoDown/Resources/Fonts/GameFont.ttf` and it is picked up automatically.
- **Voices:** Mom and the NPCs "speak" with synthesised gibberish. Real Egyptian voice lines can be added as AudioClips; the dialogue system currently plays one voice blip per line.
- **Art:** characters, vehicles and buildings are stylised primitives with procedural animation, not rigged models with Mecanim clips. Swapping in rigged models means replacing `CharacterBuilder` and `CharacterRig`.
- **Music and SFX** are procedural placeholders, kept short and replaceable.
- **Lighting is realtime, with no baked lightmaps.** Interiors are a bit flat compared with a baked setup.
- **The minimap** renders the city a second time, which costs some GPU time; turn it off in Settings on slow PCs.
- **Traffic** drives straight lanes. Vehicles don't steer around each other at the Level 4 crossroads.
- **Only Windows was built and tested.**
- The template's `Assets/Scenes/SampleScene` and `TutorialInfo` are left untouched and are not in the build.
