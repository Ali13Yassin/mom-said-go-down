# Game Design & Quest Bible: «هات عيش وتعالى بسرعة!»
*(Working Title — "Grab Bread & Come Right Back!")*

> [!NOTE]
> **Design Pillars Locked In**
> - **Core Vibe:** ***Scott Pilgrim vs. the World*** meets modern-day Cairo — snappy comic-book pop-ups (*«طاخ!»*, *«K.O.!»*, *«فكة +٢٠!»*), punchy visual storytelling, minimal reading, and fearless genre-hopping
> - **Genre:** 3D Arcade Errand Roguelite / Score-Attack with Stylized 2D & 3D Mode-Switch Mini-Games (Fighting Game, Subway Surfers Runner, Rhythm, Stealth)
> - **Tone:** Grounded modern-day Cairo start → Surreal, stylish arcade escalation (Zero Pharaoh tropes)
> - **Run Length:** 10–15 minutes per run | **Pure Arcade** (everything unlocked from Run 1; zero meta-grind)
> - **Failure Model:** **No Game Over** — You always make it home eventually; the thrill is chasing S-Rank speed, exact change, and maximum neighborhood chaos
> - **Controls:** Controller-first, **zero button-mashing** (directional parries, lane flicks, analog precision, rumble cues, rhythm)

---

## 1. The World: «شارع المحطة» (The One-Building, One-Block Sandbox)

A dense, vibrant middle-class Cairo street (Shubra / Dokki / Nasr City energy) packed with verticality, comic-book visual flair, shortcuts, and shuffling events every run.

```mermaid
flowchart TD
    Roof["السطح (The Roof) - Satellite dishes, pigeon coops, clothesline zipline"]
    Apt["شقة ماما - الدور السادس (6th Floor Apt) - Start & Finish Line"]
    Stairs["السلم والأسانسير (Stairs & Moody Elevator) - Neighbors & Bawab traps"]
    Street["الشارع الرئيسي (The Street) - Tok-Toks, wedding stages, Street Sayes"]
    Shops["المحلات (8 Shuffling Storefronts) - الفرن، البقال، العطار، المكوجي، الصيدلية، الكشري، القهوة، الكشك"]
    Alex["إسكندرية (Alexandria Corniche!) - Secret Subspace Portal inside the Koshk Fridge"]

    Roof --- Apt
    Apt --- Stairs
    Stairs --- Street
    Street --- Shops
    Apt -. "السبت (Balcony Basket Shortcut)" .- Street
    Shops -. "تلاجة الكشك (Subspace Shortcut)" .- Alex
```

### Playable Geography & Shortcuts
- **العمارة (The 6-Floor Building):** Your apartment is on the 6th floor. The elevator randomly breaks or gets hogged by movers. Unlock rooftop jumps or **السبت** (the rope balcony basket) to zip straight past floors.
- **الشارع (The Street Block):** Packed with iconic storefronts: **الفرن البلدي** (Bakery), **سوبر ماركت الحاج** (Grocery), **العطار** (Spice Shop), **المكوجي** (Ironer), **محل الكشري** (Koshary), **القهوة البلدي** (Café), **الكشك** (Corner Kiosk with a suspiciously glowing fridge), and **الصيدلية** (Pharmacy).
- **Run-to-Run Randomization:** Every run shuffles *which* NPCs are outside, *which* roadblocks appear (e.g., a *Farah Sha'bi* tent, a territorial Street *Sayes*, or a massive bakery line), and *which* wacky side quests spawn.

---

## 2. Core Arcade Loop & The Score-Attack Economy

Every run starts the same way: Mama hands you a crisp **200 EGP note** and a visual icon list of 2–3 starter items (e.g., *🥖 عيش بلدي + 🧀 جبنة دومتي + 🍝 مكرونة*).

### The 3 Interlocking Pressures (Fast, Visual, Zero Tedium)
1. **أزمة الفكة (The Change Crisis):** Nobody wants to break a 200 EGP note. Shopkeepers will either refuse to sell to you until you do them a favor, or try to give you **لبان شيكليتس (Chiclets gum)** as change—which pops up as a glowing `-200 PTS` penalty during Mama's final inspection.
2. **مؤشر عصبية ماما (Mama's Patience Meter):** Doesn't cause a Game Over and **never spams you with annoying calls or walls of text**. Instead, it escalates the street into pure arcade energy:
   - *Yellow:* Quick, non-intrusive **GTA-style HUD notifications** pop in the corner with clear icons and 2–3 punchy words (*«+ بيبسي ٢ لتر 🥤»*)—no phone menu, no stopping gameplay.
   - *Orange:* She sends your annoying little brother (**ميدو**) down on rollerblades to chase you around the block as an active street hazard.
   - *Red:* She leans over the 6th-floor balcony with a glowing comic-book aura—triggering **«وضع الطوارئ»** (high-energy *Scott Pilgrim*-style rock/sha'bi soundtrack kicks in, street hazards speed up, and every side quest earns a **2x Chaos Multiplier**!).
3. **الجدعنة والاختصارات (Street Cred & Tools):** Side quests aren't filler—they either **solve roadblocks** (breaking your 200 EGP, defeating the *Sayes* blocking the shortcut) OR hand you **run-breaking tools** (rooftop zipline, balcony-basket express pass, Koshary hyper-speed) plus massive Score Multipliers.

### The End Screen: «تفتيش ماما» (Mama's Bag Inspection)
When you walk back through the apartment door, the run ends with a fast, *Scott Pilgrim*-style tally screen—items pop out of the bag with comic sound effects, exact coins clink onto the table, and Mama drops your final grade:

| Rank | Egyptian Title | Mama's Verdict (Ammiya) |
| :--- | :--- | :--- |
| **S+** | **ابن ناس بجد (الأسطورة)** | «الله أكبر عليك يا حبيبي! كله تمام والباقي بالجنيه؟ خد الـ ٥ جنيه دي هاتلك حاجة ساقعة!» |
| **A** | **راجل البيت** | «شاطر يا واد، بس اتأخرت شوية… كنت فين؟» |
| **B** | **ماشي حالك** | «الجبنة دي مش اللي قلتلك عليها! بس يلا، أحسن من مفيش.» |
| **C** | **هات الشبشب** | «إنت جايبلي باقي الفلوس لبان يا فالح؟!» |
| **F** | **ممنوع من النزول لأسبوع** | «نزلتك تجيب عيش رجعتلي بكبدة إسكندراني وقطة ومفيش عيش؟! استنى أبوك!» |

---

## 3. Day Modifiers (Run-to-Run Replayability)

Each run rolls **1 Main Modifier** at the front door with a bold comic splash screen:

1. **«قبل صلاة الجمعة» (Pre-Friday Prayer Rush):** Shops start rolling down shutters after minute 8; everyone on the street moves 1.5x faster.
2. **«ماتش الأهلي والزمالك» (Derby Night):** The street is eerily quiet *except* around the *Ahwa* (which becomes a high-voltage crowd hazard). Whenever a goal happens, everyone freezes to celebrate—letting you zip right past queues!
3. **«قطع النور – خطة تخفيف الأحمال» (Summer Power Cut):** The building elevator is dead (6 floors of stairs!), shops run on humming generators, and neon comic outlines light up the dark stairwell.
4. **«ضيوف على غفلة» (Surprise Relatives!):** Mama sends quick **GTA-style HUD toast notifications** in the corner upgrading your icon list mid-run (*«+ بيبسي ٢ لتر 🥤»*, *«+ علبة بسبوسة 🍰»*)—no reading, instant visual objectives, huge bonus points!
5. **«فرح شعبي في الشارع» (Street Wedding):** A massive glowing marquee blocks the main road. Loud *Mahraganat* bass pulses the screen, and timing dashes to the beat gives a huge speed boost.
6. **«أول الشهر» (Payday Chaos):** Everyone has 200 EGP notes, making *fakka* (small change) ten times rarer—turning 1 EGP coins into glowing arcade pickups.

---

## 4. Controller-First Design (Zero Button Mashing)

| Mechanic | Controller Input | Feel & Purpose |
| :--- | :--- | :--- |
| **2D Fighting Combat** | `LS` Directional Guard/Parry + `X`/`Y` Light/Heavy + `RB` Special | Tactical timing and counter-hits (inspired by *Street Fighter* / *Scott Pilgrim*)—mashing gets you countered! |
| **Subway Surfers Lane-Dash** | Crisp `LS` Flicks (Left / Right / Jump / Slide) + `RT` Boost | High-speed 3-lane arcade running across tram roofs, microbuses, and awnings. |
| **Haggling / Convincing** | Analog Dial (`Left Stick` + Rumble) | Find the exact "sweet spot" on a circular tension meter using haptic vibration—push too hard and the shopkeeper gets offended (*«يا عم روح!»*). |
| **Balcony Basket (`السبت`)** | Pendulum Swing (`Left Stick`) + Release (`RB`) | Time the swing of the dangling rope basket to dodge AC units and catch tossed items. |
| **Slipping Through Crowds** | Dual-Stick Shoulder Turn (`LS` move + `RS` twist torso) | Physically rotate your kid's shoulders to weave sideways through packed bakery lines without bumping Aunties. |

---

## 5. Mama's Updates & Visual Interrupts (Zero Text-Spam!)

To keep the pace snappy like *Scott Pilgrim* and *GTA*, Mama communicates in two lightweight ways:
- **90% of the time — GTA-Style HUD Notifications:** A slick WhatsApp bubble slides into the bottom-left corner with an **item icon + 2–4 punchy Ammiya words** (e.g., *«ماما: هات كيس ملح 🧂»* or *«ماما: إنت فين؟ 👀»*). You never have to stop moving or open a phone menu.
- **10% of the time (1–2 Peak Comedy Moments per Run) — Quick Visual Skill Checks:**
  1. **«فيديو كول على غفلة!» (Surprise 5-Second Video Call):** Mama triggers a WhatsApp video call right in the middle of something ridiculous (like when you're in Alexandria!). Tilt the selfie camera (`Right Stick`) for 5 seconds to block the background with a loaf of bread so she thinks you're still in Cairo.
  2. **«اكتم الدوشة!» (Mute the Street Noise):** A visual equalizer bar spikes with wedding drums or tram bells. Hold `LT`/`RT` to match the two frequency sliders and mask the noise while your kid yells *«آلو؟ الشبكة بتقطع!»*.

---

## 6. The Neighborhood Cast & 12 Wacky Side Quests (3D → 2D/3D Escalation)

Each side quest starts grounded in a classic Egyptian interaction and escalates via a **Stylized *Scott Pilgrim* Mode-Switch Transition** into a wild 2D or 3D arcade sequence.

---

### Quest 1: «إشارة الدش والغية» (The Roof Dish & The Pigeon Mafia)
- **NPC:** **عم محسن** (Uncle Mohsen, 4th-floor neighbor in a striped *galabeya*, holding a remote wrapped in plastic).
- **The Ask (1, 2, 3):**
  1. Go to the roof (*السطح*) and rotate his rusty satellite dish because Nilesat froze right before kickoff.
  2. Follow his yelling up the stairwell (*«يمين سنة! لأ شمال! بسسس!»*) using controller rumble to lock the signal.
  3. A rival teen's **trained pigeon squad** swoops in to steal the shiny foil off the receiver.
- **Mode-Switch Climax (2D Retro CRT Arcade):** Smash-cut into a **2D neon signal-deflection puzzle** inside the receiver—angle tin-foil mirrors (`RS`) to bounce the beam while swatting away pixelated pigeons (`LB`/`RB`).
- **Dialogue:** **عم محسن:** «الماتش هيبدأ والدش فاصل! اظبط الطبق ولك ٢٠ جنيه فكة ومفتاح السطح!»
- **Reward:** Breaks your 200 EGP note + unlocks the **Rooftop Clothesline Zipline**.

---

### Quest 2: «دريفت التوك توك والمراية» (Tok-Tok Drift Dimension)
- **NPC:** **الكابتن سيكا** (14-year-old Tok-Tok driver with neon LEDs, blasting bass-boosted *Mahraganat*).
- **The Ask (1, 2, 3):**
  1. Sika offers you a turbo ride across the blocked street—*if* you hold a giant bathroom mirror in the back seat.
  2. A rival Tok-Tok scrapes his bumper, triggering a wild alley chase straight through a street wedding stage.
  3. Mid-air slow-motion kicks in as wedding lasers fire everywhere.
- **Mode-Switch Climax (2D Rhythm-Parry Comic Cut):** **2D comic-book rhythm sequence** synced to the DJ's *tabla* drop—flick the Right Stick to angle the mirror and deflect stage lasers back at the rival Tok-Tok!
- **Dialogue:** **سيكا:** «اركب يا نجم، امسك المراية دي بعمرك… اربط الحزام—آه صح مفيش حزام!»
- **Reward:** Instant drop-off at any shop + **3x Chaos Score Multiplier** for 60 seconds.

---

### Quest 3: «طابور الفرن البلدي» (Tactical Bakery Infiltration)
- **NPC:** **الحاجة كوثر** (Legendary queue veteran) & **الأسطى رجب** (The baker with a 3-meter wooden paddle).
- **The Ask (1, 2, 3):**
  1. The bakery line is 30 people deep and frozen.
  2. Help **بتاع الروبابيكيا** (scrap collector) tune his megaphone outside to lure half the aunties out of line to sell old blenders.
  3. Slip past the remaining crowd without triggering public shaming (*«اقف في الدور يا واد!»*).
- **Mode-Switch Climax (2D Top-Down Stealth → 3D Paddle Catch):** A snappy **2D stealth grid** dodging aunties' judgmental vision cones behind a guy carrying a gas cylinder (*أنبوبة*), then snap to 3D to catch flying pitas right off the baker's paddle!
- **Dialogue:** **الحاجة كوثر:** «رايح فين يا حبيبي؟ أنا واقفة من ٦ الصبح!»
- **Reward:** Instant Bakery Completion + **«عيش سخن +٥٠٠»** comic speed bonus.

---

### Quest 4: «شاي عم عبده السري» (The Bawab's Psychedelic Spice Quest)
- **NPC:** **عم عبده البواب** (Building doorman drinking tea that is 90% sugar) & **الحاج شلبي العطار** (Cryptic spice-shop owner).
- **The Ask (1, 2, 3):**
  1. You stepped on 3am Abdo's freshly mopped marble stairs. He blocks the entrance until you grab his "secret mint blend" from the *Attar*.
  2. Weigh exact spices on the *Attar's* brass scale using gentle `LT`/`RT` trigger pressure.
  3. You accidentally sneeze into glowing dried mint and *shatta*.
- **Mode-Switch Climax (2D Psychedelic Tea-Steam Platformer):** The screen melts into a **2D hand-drawn platformer** inside a giant glass of Egyptian *shai*—leap across floating sugar cubes and mint leaves to grab the Golden Mint Sprig!
- **Dialogue:** **عم عبده:** «لسه ماسح المدخل بفينيك! هاتلي التحويجة من عند الحاج شلبي الأول!»
- **Reward:** 3am Abdo becomes your **Alibi Ally**—freezing Mama's Patience Meter for 90 seconds.

---

### Quest 5: «مشوار إسكندرية في ٦٠ ثانية» (The Subspace Fridge to Alexandria! — *Subway Surfers* Mini-Game)
- **NPC:** **عم مجدي بتاع الكشك** (Corner kiosk owner) & **عم فلاح بتاع الكبدة** (Legendary Alexandrian liver-sandwich vendor).
- **The Ask (1, 2, 3):**
  1. A neighbor (or a surprise Mama craving!) refuses Cairo knockoffs and demands **real Alexandrian *Kibda* & *Freska***—for a massive reward and exact *fakka*.
  2. 3am Magdy winks, opens the glowing **Coca-Cola fridge** at the back of his Cairo *Koshk*, and shoves you through a *Scott Pilgrim*-style **Subspace Shortcut**…
  3. **BOOM!** You burst out of a beach-side fridge directly onto the **Alexandria Corniche**—with 45 seconds before the fridge portal closes!
- **Mode-Switch Climax (3D *Subway Surfers* Lane-Runner — «ترام إسكندرية السريع»):**
  - You sprint down the sun-drenched Corniche and leap onto the roofs of moving **yellow Alexandria Trams** across 3 high-speed lanes!
  - Use crisp `LS` flicks (Left/Right/Jump/Slide) and `RT` dash to dodge dive-bombing seagulls, beach umbrellas, hanging tram wires, and tourists taking selfies, while grabbing glowing **سندوتشات كبدة** and **فريسكا** pickups before diving back through a *Freska* vendor's umbrella straight into your Cairo *Koshk*!
- **Dialogue:** **عم مجدي:** «عايز كبدة إسكندراني بجد؟ خش من التلاجة اللي ورا، تاني يمين هتلاقي البحر… ومتتأخرش عشان بقفلها!»
- **Reward:** **«إنجاز إسكندرية!» (+3,000 PTS)** + breaks your 200 EGP into crisp change + unlocks a permanent speed aura for the rest of the run.

---

### Quest 6: «عملية السبت المستحيلة» (Mission Impossible: Balcony Basket)
- **NPC:** **طنط سوسن** (Grumpy 5th-floor neighbor lowering a frayed rope basket).
- **The Ask (1, 2, 3):**
  1. Tante Sawsan's rope snaps, leaving her basket of *molokhia* swinging on the 3rd-floor AC unit.
  2. Grab the loose rope from the street and swing it back up floor by floor.
  3. Dodge dripping AC pipes and laundry lines on the way up.
- **Mode-Switch Climax (2D Physics Pendulum Game):** Camera locks into a **2D vertical building cross-section**. Use `LS` momentum and `RB` grapple-tugs to fling the *sabat* up to the 5th floor.
- **Dialogue:** **طنط سوسن:** «يا بني! اربطلي السبت ده في الحبل الله يكرمك!»
- **Reward:** Unlocks the **Express Basket Lift**—winch yourself or your bags straight up to the 6th floor!

---

### Quest 7: «زعيم قطط الشارع» (The Shawarma Alley Cat Cartel)
- **NPC:** **عنتر** (A massive one-eyed orange tabby cat guarding the shortcut alley behind the Shawarma shop).
- **The Ask (1, 2, 3):**
  1. Antar and his 6-cat street gang block the alley shortcut demanding a snack tribute.
  2. Snag leftover chicken scraps from the Shawarma guy's counter.
  3. Face Antar in a dramatic stare-down duel for safe passage.
- **Mode-Switch Climax (2D Western Standoff / Rhythm Parry):** Ennio Morricone-meets-oud music kicks in. Watch Antar's ear twitch and flick `RS` to toss chicken slices at the exact millisecond each cat pounces!
- **Dialogue:** *(Comic bubble over loud meow)* **عنتر:** «ميااااو… (عدّي الشاورما يا كابتن وعدّي بالسلامة)»
- **Reward:** **Cat Escort**—Antar's gang runs ahead of you, clearing street hazards and scaring off little brother Mido!

---

### Quest 8: «دكتور الصيدلية» (The Pharmacist Who Diagnoses Everything)
- **NPC:** **دكتور مينا** (The local pharmacist who treats a paper cut like open-heart surgery).
- **The Ask (1, 2, 3):**
  1. Mama's HUD toast adds **💊 بنادول**, but the pharmacy is packed with dramatic neighbors.
  2. Dr. Mina begs you to decode 3 hilariously illegible doctor prescriptions (*روشتات*) on the counter.
  3. Match the squiggly lines to the right boxes before the line riots.
- **Mode-Switch Climax (2D Visual Pattern-Matching Puzzle):** Zero heavy reading—pure visual comedy! Rotate and match absurd EKG-style doctor scribbles to neon-outlined medicine boxes using analog tuning (`LS`/`RS`).
- **Dialogue:** **دكتور مينا:** «بص على الروشتة دي، خطه عامل زي رسم القلب… هات العلبة اللي شبه الشخبطة دي!»
- **Reward:** Free Panadol + **Exact Coin Change** + massive Tip Score.

---

### Quest 9: «إعصار المكوجي» (The Steam Iron Showdown)
- **NPC:** **الأسطى فوزي المكوجي** (Master ironer wielding a terrifyingly heavy cast-iron press).
- **The Ask (1, 2, 3):**
  1. Your dad's wedding suit is at the *Makwagi* and 3am Fawzy's iron is overheating like a locomotive.
  2. Help press 3 shirts in rhythm before the steam explodes.
  3. A gust of wind launches the freshly ironed shirt into the street—dive-catch it!
- **Mode-Switch Climax (3D Rhythm-Glide Mini-Game):** Glide the iron across wrinkled fabric using `LS` and `RT` steam bursts to the beat, finishing with a slow-mo comic dive-catch in the street.
- **Dialogue:** **الأسطى فوزي:** «لو القميص ده اتحرق أبوك هيقلب الشارع! بخة مية وامشي معايا!»
- **Reward:** Bring Dad's suit home as a **Secret Bonus Item** (+2,500 S-Rank Bonus!).

---

### Quest 10: «شوطة الكشري السريعة» (The Koshary Counter Symphony)
- **NPC:** **المعلم سيد كشري** (Fastest metal-spoon clanger in Cairo).
- **The Ask (1, 2, 3):**
  1. A hungry crowd floods the Koshary shop right when you need change.
  2. Sayed's wrist cramps mid-rush—he puts you on the *da'aa* (garlic vinegar) and *shatta* (hot sauce) station.
  3. Visual icon bubbles pop above customers' heads (*🍚 + 🍝 + 🌶️!*).
- **Mode-Switch Climax (2D Rhythm Cooking-Beat Game):** Every clang of Sayed's ladle sets a funky Egyptian street beat. Flick `LS` and `RS` on rhythm to blast toppings into bowls sliding down the stainless-steel counter.
- **Dialogue:** **المعلم سيد:** «ارمي! واحد سوبر بالشطة المولعة! اسمع رنة المعلقة واشتغل!»
- **Reward:** Free **«علبة كشري سوبر»** (eat for 30-second hyper-speed dash!) + full change for your 200 EGP.

---

### Quest 11: «البقال وحرب اللبان» (The Chiclets Change Showdown)
- **NPC:** **الحاج مرزوق البقال** (The grocer who *always* tries to pay change in Chiclets gum).
- **The Ask (1, 2, 3):**
  1. Your change is 13 EGP, and Marzouk slides over a 10 EGP note plus **six packs of Chiclets**.
  2. You spot a glowing secret jar of 1 EGP coins behind his counter.
  3. Call his bluff using pure comic-book timing!
- **Mode-Switch Climax (2D Visual Counter-Reaction Duel):** Fast, snappy *Scott Pilgrim* / *WarioWare* stare-down across the counter—watch for visual tells (a coin glinting in his pocket, his hand twitching toward the Chiclets jar) and tap `RB` (*«لأ يا حاج!»*) at the exact flash to knock the gum away and force real coins onto the counter!
- **Dialogue:** **الحاج مرزوق:** «خد تلاتة لبان مفيش فكة!» — **الولد:** «لأ يا حاج، سمعت رنة الجنيهات!»
- **Reward:** **Exact Change Guaranteed** + **«كارت الفكة»** (no shop tries to give you gum for the rest of the run).

---

### Quest 12: «حودة السايس – راوند ١» (Street Fighter: The Final Boss of Cairo Parking! — *2D Fighting Game*)
- **NPC:** **حودة السايس** (The territory-obsessed neighborhood valet wearing a neon reflective vest, aviator sunglasses, and wielding a brass whistle + plastic street cone).
- **The Ask (1, 2, 3):**
  1. You try to cut through the fastest shortcut alley—which Houda has declared *his* official parking zone—and he demands **20 EGP "walking-through-my-street tax"**.
  2. You refuse. The sky turns neon purple, health bars slam onto the top of the screen, and an announcer screams: **«راوند ١ — فاييييت!!»**
  3. Beat Houda in a stylish, tactical **2D 1v1 Arcade Fighting Game**!
- **Mode-Switch Climax (2D 1v1 Fighting Game — *Scott Pilgrim* / *Street Fighter* Style):**
  - **Anti-Button-Mash Combat:** Houda has telegraphed Egyptian boss attacks you must read, block, and counter:
    - *«الصفارة الخارقة» (Sonic Whistle Wave):* Jump over or directional-parry (`Forward + LB`) to bounce the sound wave back!
    - *«قمع المرور الطائر» (Flying Traffic Cone):* Duck (`Down`) and punish with a counter-kick (`Y`).
    - *«إشارات ارجع ورا!» (The Reversing Microbus Summon):* Houda waves his hands yelling *«تعالى! تعالى! بسسس!»* as a giant microbus backs into the arena—leap off its bumper to land a **SUPER KO** (*«ضربة الشبشب القاضية!»*) with explosive comic-book sparks!
- **Dialogue:** **حودة السايس:** «رايح فين يا كابتن؟ الشارع ده تبعي… هات ٢٠ جنيه يا إما مش هتعدي!»
- **Reward:** Houda salutes you as **«الباشا الصغير»**—clearing every traffic jam on the street for the rest of the run + **+2,500 Boss K.O. Score**!

---

## 7. Example Pacing of a 12-Minute S-Rank Run

1. **Min 0:00 – 1:30 (The Grounded Start):** Mama hands you 200 EGP + visual list (*🥖 Bread, 🧀 Cheese, 🍝 Pasta*). Comic splash screen rolls Day Modifier: **«ضيوف على غفلة»**.
2. **Min 1:30 – 4:00 (The First Escalation):** You infiltrate the Bakery (**Quest 3**) using the *Robabekya* megaphone. A slick **GTA-style HUD toast** pops in the corner: *«ماما: + كبدة إسكندراني؟ 😋»*.
3. **Min 4:00 – 7:30 (The *Scott Pilgrim* Madness):** You dive through **3am Magdy's Koshk Fridge (Quest 5)** into **Alexandria**, crush the **Subway Surfers Yellow Tram Runner** dodging seagulls, and pop back into Cairo with crisp change and *Kibda*! On the way back, Mama hits a quick **5-second Surprise Video Call**—you hide the Alexandria seagull behind a loaf of bread just in time.
4. **Min 7:30 – 10:30 (Boss Fight & Shortcut):** Mama's Patience hits Red (**«وضع الطوارئ» — 2x Chaos Multiplier!**) as little brother Mido chases you on rollerblades. You K.O. **Houda the Street Sayes (Quest 12)** in a **2D Fighting Game** to open the shortcut alley, then beat **Hagg Marzouk (Quest 11)** to stop him from giving you Chiclets.
5. **Min 10:30 – 12:00 (The Finish Line):** Zip straight to the 6th floor via **Tante Sawsan's Balcony Basket (Quest 6)**, burst through the front door, and watch **«تفتيش ماما»** award you **S+ «ابن ناس بجد»**!
