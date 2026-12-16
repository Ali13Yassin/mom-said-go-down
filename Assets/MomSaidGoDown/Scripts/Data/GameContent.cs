using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Authoring source for all game content (products, Egyptian-Arabic dialogue, phone calls,
    /// level configs, random events). The editor ProjectBuilder saves these as ScriptableObject
    /// assets under Resources/Content; at runtime ContentDatabase loads those assets (and falls
    /// back to building them in memory if they are missing).
    /// </summary>
    public static class GameContent
    {
        public const string Me = "إنت";
        public const string Mom = "ماما";
        public const string UmSayed = "أم سيد";
        public const string Bawab = "عم عبده البواب";

        public class ContentSet
        {
            public List<ProductDefinition> products = new List<ProductDefinition>();
            public List<DialogueDefinition> dialogues = new List<DialogueDefinition>();
            public List<PhoneCallDefinition> calls = new List<PhoneCallDefinition>();
            public List<LevelConfig> levels = new List<LevelConfig>();
            public List<RandomEventDefinition> events = new List<RandomEventDefinition>();
        }

        public static ContentSet CreateAll()
        {
            var s = new ContentSet();
            CreateProducts(s.products);
            CreateDialogues(s.dialogues);
            CreateCalls(s.calls);
            CreateLevels(s.levels);
            CreateEvents(s.events);
            return s;
        }

        // ------------------------------------------------------------------ products
        static ProductDefinition P(string id, string ar, string en, int price, ProductShape shape, Color c, Color a, Vector3 size, string desc)
        {
            var p = ScriptableObject.CreateInstance<ProductDefinition>();
            p.name = "Product_" + id; p.id = id; p.nameAr = ar; p.nameEn = en; p.price = price; p.shape = shape;
            p.color = c; p.accent = a; p.size = size; p.descriptionAr = desc;
            return p;
        }

        static Color H(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }

        static void CreateProducts(List<ProductDefinition> l)
        {
            l.Add(P("bread_baladi", "عيش بلدي", "Baladi bread", 2, ProductShape.Loaf, H("#C98A4B"), H("#8A5A2B"), new Vector3(0.3f, 0.05f, 0.3f), "رغيف عيش بلدي سخن، الرغيف بجنيهين. ماما عايزة خمسة."));
            l.Add(P("bread_fino", "عيش فينو", "Fino bread", 3, ProductShape.Loaf, H("#E8C28A"), H("#B88A4A"), new Vector3(0.35f, 0.08f, 0.12f), "عيش فينو طويل. حلو بس مش هو اللي ماما طلبته."));
            l.Add(P("sugar", "سكر الضحى - كيلو", "Al-Doha sugar 1kg", 38, ProductShape.Bag, H("#FFFFFF"), H("#1E6FD9"), new Vector3(0.22f, 0.3f, 0.12f), "كيس سكر أبيض كيلو، شريط أزرق. اوعى تتلخبط مع الملح!"));
            l.Add(P("salt", "ملح النيل - كيلو", "Nile salt 1kg", 10, ProductShape.Bag, H("#F4F4F4"), H("#2F86D6"), new Vector3(0.2f, 0.28f, 0.11f), "كيس ملح أبيض بشريط أزرق... شبه السكر جداً."));
            l.Add(P("milk_blue", "لبن المزرعة - غطا أزرق", "Farm milk (blue cap)", 42, ProductShape.Carton, H("#F2F7FF"), H("#1D5FD1"), new Vector3(0.12f, 0.28f, 0.12f), "لبن لتر بالغطا الأزرق. ده اللي ماما بتشربه."));
            l.Add(P("milk_red", "لبن المزرعة كامل الدسم - غطا أحمر", "Farm milk full cream (red cap)", 45, ProductShape.Carton, H("#FFF4F2"), H("#D12A1D"), new Vector3(0.12f, 0.28f, 0.12f), "نفس اللبن بس بالغطا الأحمر. ماما قالت الأزرق!"));
            l.Add(P("tea_falaha", "شاي الفلاحة", "Al-Falaha tea", 30, ProductShape.Box, H("#C8372D"), H("#F2C14E"), new Vector3(0.18f, 0.12f, 0.08f), "علبة شاي حمرا. ده الشاي اللي بابا بيحبه."));
            l.Add(P("tea_nakhla", "شاي النخلة", "Al-Nakhla tea", 25, ProductShape.Box, H("#B8332A"), H("#3B9A4A"), new Vector3(0.18f, 0.12f, 0.08f), "علبة شاي حمرا برضه... بس بابا مابيحبهوش."));
            l.Add(P("butter", "زبدة البقرة السعيدة", "Happy Cow butter", 60, ProductShape.Box, H("#F7D774"), H("#3C8DDE"), new Vector3(0.14f, 0.06f, 0.08f), "زبدة... لو لقيتها."));
            l.Add(P("ghee", "سمنة الريف", "Al-Reef ghee", 55, ProductShape.Jar, H("#F3C64B"), H("#2E7D32"), new Vector3(0.16f, 0.18f, 0.16f), "برطمان سمنة بلدي."));
            l.Add(P("rice", "رز المحروسة - كيلو", "Al-Mahrousa rice", 35, ProductShape.Bag, H("#F7F1DF"), H("#D9822B"), new Vector3(0.2f, 0.28f, 0.1f), "رز مصري كيلو."));
            l.Add(P("pasta", "مكرونة الهرم", "Pyramid pasta", 15, ProductShape.Bag, H("#F2D16B"), H("#C8372D"), new Vector3(0.18f, 0.24f, 0.06f), "مكرونة قلم."));
            l.Add(P("oil", "زيت عباد الشمس", "Sunflower oil", 70, ProductShape.Bottle, H("#F6D743"), H("#2E8B57"), new Vector3(0.1f, 0.32f, 0.1f), "إزازة زيت لتر."));
            l.Add(P("cheese", "جبنة بيضا", "White cheese", 40, ProductShape.Box, H("#FAFAF5"), H("#4AA3DF"), new Vector3(0.16f, 0.08f, 0.12f), "علبة جبنة بيضا."));
            l.Add(P("chips", "شيبس بالشطة", "Chili chips", 10, ProductShape.Bag, H("#E53935"), H("#FFC107"), new Vector3(0.18f, 0.24f, 0.06f), "مش في القائمة... بس شكله حلو."));
            l.Add(P("juice", "عصير مانجا", "Mango juice", 12, ProductShape.Carton, H("#FFA726"), H("#43A047"), new Vector3(0.08f, 0.16f, 0.05f), "عصير مانجا ساقع."));
            l.Add(P("soap", "صابون بالليمون", "Lemon soap", 18, ProductShape.Box, H("#F9E54E"), H("#5DBB63"), new Vector3(0.1f, 0.05f, 0.07f), "صابونة."));
            l.Add(P("foul", "سندوتش فول", "Foul sandwich", 8, ProductShape.Loaf, H("#D9A15B"), H("#6D4C2F"), new Vector3(0.2f, 0.08f, 0.12f), "سندوتش فول بالزيت الحار. فطار ولا مش فطار؟"));
            l.Add(P("medicine", "دوا الضغط بتاع بابا", "Dad's blood-pressure pills", 45, ProductShape.Box, H("#FFFFFF"), H("#26A69A"), new Vector3(0.12f, 0.06f, 0.06f), "علبة برشام، بابا بياخدها كل يوم."));
            l.Add(P("tomatoes", "طماطم - كيلو", "Tomatoes 1kg", 20, ProductShape.Produce, H("#E53935"), H("#2E7D32"), new Vector3(0.22f, 0.14f, 0.22f), "كيلو طماطم حمرا."));
            l.Add(P("cucumbers", "خيار - كيلو", "Cucumbers 1kg", 20, ProductShape.Produce, H("#4CAF50"), H("#1B5E20"), new Vector3(0.22f, 0.12f, 0.22f), "كيلو خيار بلدي."));
            l.Add(P("onions", "بصل - كيلو", "Onions 1kg", 15, ProductShape.Produce, H("#C68B59"), H("#7B4B2A"), new Vector3(0.22f, 0.14f, 0.22f), "كيلو بصل."));
            l.Add(P("card_10", "كارت شحن 10", "10 EGP phone card", 12, ProductShape.Card, H("#FF9800"), H("#FFFFFF"), new Vector3(0.1f, 0.06f, 0.005f), "كارت شحن بعشرة لموبايل ماما."));
            l.Add(P("card_5", "كارت شحن 5", "5 EGP phone card", 6, ProductShape.Card, H("#8E24AA"), H("#FFFFFF"), new Vector3(0.1f, 0.06f, 0.005f), "كارت شحن بخمسة. اتنين منهم = واحد بعشرة."));
            l.Add(P("shirt", "قميص بابا المكوي", "Dad's ironed shirt", 15, ProductShape.Cloth, H("#90CAF9"), H("#FFFFFF"), new Vector3(0.35f, 0.05f, 0.25f), "قميص بابا الأزرق، مكوي ومتطبق."));
            l.Add(P("nadia_bag", "أمانة طنط نادية", "Parcel for Auntie Nadia", 0, ProductShape.Bag, H("#F48FB1"), H("#AD1457"), new Vector3(0.22f, 0.25f, 0.12f), "كيس من عند الحاج سعيد لطنط نادية. متفتحوش!"));
        }

        // ------------------------------------------------------------------ dialogue
        static DialogueDefinition D(string id, params DialogueLine[] lines)
        {
            var d = ScriptableObject.CreateInstance<DialogueDefinition>();
            d.name = "Dialogue_" + id; d.id = id; d.lines = new List<DialogueLine>(lines);
            return d;
        }

        public static DialogueLine L(string speaker, string text, string evt = null, string expr = null)
            => new DialogueLine { speaker = speaker, text = text, eventOnShow = evt, expression = expr };

        static DialogueLine C(this DialogueLine l, string text, int next = -2, string evt = null)
        {
            l.choices.Add(new DialogueChoice { text = text, next = next, eventId = evt });
            return l;
        }

        static void CreateDialogues(List<DialogueDefinition> l)
        {
            l.Add(D("mom_wake",
                L(Mom, "يا ابني! انزل هات عيش من تحت، ومتتأخرش!", null, "angry"),
                L(Me, "حاضر يا ماما... ثانية واحدة بس."),
                L(Mom, "ثانية إيه؟! تعالى المطبخ حالاً!", null, "angry")));

            l.Add(D("mom_list",
                L(Mom, "بص يا حبيبي، هات خمس أرغفة عيش بلدي.", "l1_add_bread", "happy"),
                L(Mom, "وهات معاك كيس سكر.", "l1_add_sugar"),
                L(Me, "حاجة تانية يا ماما؟ عشان أنا..."),
                L(Mom, "خد التلتمية جنيه دول. وخلي بالك من الفلوس!", "l1_money"),
                L(Mom, "ومتنساش تجيب الباقي! الباقي يا ولد!", null, "angry")
                    .C("حاضر يا ماما، الباقي في جيبي.")
                    .C("هو أنا بنسى حاجة؟", -2, "l1_sassy"),
                L(Mom, "ومتقفش ترغي مع أم سيد على السلم! فاهم؟"),
                L(Mom, "آه... والمفاتيح! مش عارفة رميتها فين. دوّر عليها في الصالة.", "l1_find_keys")));

            l.Add(D("mom_hurry",
                L(Mom, "إنت لسه هنا؟! هو إنت لسه منزلتش؟ يلا انزل!", null, "angry")));

            l.Add(D("elevator_broken",
                L(Me, "يا ساتر! الأسانسير عطلان تاني...", null, "surprised"),
                L(Me, "خلاص، هنزل على السلم. هي أربع أدوار بس... إن شاء الله.")));

            l.Add(D("kid_l1",
                L("كريم", "عمو! عمو! باصي الكورة!", null, "happy"),
                L("كريم", "أنا هبقى زي صلاح لما أكبر! إنت بتعرف تشوط؟")
                    .C("أكيد يا بطل! هات الكورة.", -1, "kid_ok")
                    .C("مش فاضي يا كابتن، ماما مستنياني.", -1)));

            l.Add(D("neighbor_l1",
                L(UmSayed, "إيه ده؟! إنت رايح فين يا ابني؟", null, "surprised"),
                L(Me, "صباح الخير يا طنط، نازل أجيب عيش لماما."),
                L(UmSayed, "عيش؟! ده أنا لسه جاية من الفرن، زحمة موت! وقول لمامتك إن الغسيل بتاعها بينقط على البلكونة بتاعتي.")
                    .C("(تسمعها للآخر بأدب)", 3, "neighbor_listen")
                    .C("معلش يا طنط، أنا مستعجل!", 8, "neighbor_rude"),
                L(UmSayed, "وبنت خالتي اتخطبت، والعريس شغال في الخليج... بس أمه، يا ساتر يا رب!", null, "happy"),
                L(UmSayed, "وسيد ابني جاب مجموع حلو، بس عايز يدخل تجارة. تجارة إيه يا ابني؟ هو أنا فاتحة بنك؟"),
                L(Me, "ربنا يوفقه يا طنط... هو أنا ممكن أعدّي...؟"),
                L(UmSayed, "استنى! ده الطماطم بقت بعشرين جنيه! عشرين! ... ماشي يا حبيبي روح، وسلملي على مامتك."),
                L(UmSayed, "ابن حلال والله. خد بالك من نفسك وإنت بتعدّي الشارع!", null, "happy")
                    .C("مع السلامة يا طنط!", -1, "neighbor_done"),
                L(UmSayed, "مستعجل؟! هو حد بقى بيقف مع حد اليومين دول؟", null, "angry"),
                L(UmSayed, "روح روح... بس أنا هقول لمامتك!", null, "angry")
                    .C("(تعدّي بسرعة)", -1, "neighbor_done")));

            l.Add(D("bawab_l1",
                L(Bawab, "صباح الفل يا باشا! على فين العزم؟", null, "happy"),
                L(Me, "رايح الفرن يا عم عبده."),
                L(Bawab, "الفرن عدّي الشارع وهتلاقيه على الشمال. وخد بالك من التكاتك، ماشيين زي الصواريخ!", "greet_bawab")));

            l.Add(D("wrong_dir",
                L("عم حسن", "الفرن؟! ده آخر الشارع على اليمين، جنب الجامع...", null, "happy"),
                L("عم حسن", "ولا هو على الشمال؟ ... لا لا، يمين. يمين أكيد. أنا ساكن هنا من أربعين سنة!", "l2_wrong_dir")));

            l.Add(D("right_dir",
                L("أم هاني", "الفرن قدامك أهو يا حبيبي، على الشمال بعد الكشك بشوية.", null, "happy"),
                L("أم هاني", "بس عدّي الشارع على مهلك، وبص يمين وشمال! التوك توك مابيرحمش.", "l2_right_dir")));

            l.Add(D("market_no_bread",
                L(Me, "استنى... هو أنا جبت العيش؟!", null, "surprised")
                    .C("أرجع أجيب العيش (أحسن)", -1, "l2_go_back")
                    .C("مش مهم... أكمّل كده", -1, "l2_skip_bread")));

            l.Add(D("market_hold",
                L("المعلم سيد", "استنى يا باشا، لسه الحساب!", null, "angry"),
                L("المعلم سيد", "الحاجات اللي في السلة دي تتحاسب عليها الأول عند الكاشير.")));

            l.Add(D("leave_missing",
                L(Me, "لسه في حاجات ناقصة في قائمة ماما...", null, "surprised")
                    .C("أرجع أكمّل الحاجات", -1, "leave_cancel")
                    .C("خلاص، كده كفاية", -1, "leave_confirm")));

            l.Add(D("butter_out",
                L("ممدوح", "الزبدة خلصت يا باشا! هتيجي بكرة إن شاء الله.", null, "sad"),
                L(Me, "يا نهار أبيض... ماما هتقول إيه؟", "butter_out")));

            l.Add(D("l4_bag",
                L("الحاج سعيد", "يا ابني! خد الكيس ده أمانة لطنط نادية، بيتها في الشارع اللي على الشمال.", null, "happy"),
                L("الحاج سعيد", "قول لها من عند الحاج سعيد. وماتفتحوش!", "l4_got_bag")));

            l.Add(D("nadia",
                L("طنط نادية", "يا أهلاً يا حبيبي! من عند الحاج سعيد؟ تسلم إيدك!", "l4_delivered", "happy"),
                L("طنط نادية", "قول لمامتك إني هعدّي عليها بالليل. وخد بالك من الكلب اللي على الناصية!")));

            l.Add(D("nadia_nobag",
                L("طنط نادية", "أهلاً يا حبيبي، إزي ماما؟ ... كنت مستنية أمانة من عند الحاج سعيد.")));

            l.Add(D("cousin",
                L("حمادة ابن خالتك", "يا ابني إنت فين من زمان؟! وحشتني يا جدع!", null, "happy"),
                L("حمادة ابن خالتك", "تعالى نقعد على القهوة شوية، الماتش هيبدأ!")
                    .C("مش فاضي يا حمادة، ماما مستنياني!", -1, "cousin_refuse")
                    .C("خمس دقايق بس...", 2, "cousin_waste"),
                L("حمادة ابن خالتك", "شوفت الجون ده؟! ... إيه ده، إنت رايح فين؟ طب سلام!", "cousin_done")));

            l.Add(D("help_ask",
                L("عم حسن", "يا ابني، ممكن تساعدني أشيل الأنبوبة دي لحد باب العمارة بتاعتي؟ ضهري مش مساعدني.", null, "sad")
                    .C("طبعاً يا عم حسن، هاتها!", -1, "help_accept")
                    .C("معلش يا عم حسن، مستعجل.", -1, "help_decline")));

            l.Add(D("help_done",
                L("عم حسن", "ربنا يكرمك ويسترها معاك يا ابني! مامتك ربّت راجل.", "help_done", "happy")));

            l.Add(D("bawab_l5",
                L(Bawab, "حمد الله ع السلامة يا باشا! على فكرة الأسانسير اتصلح... النهارده بس.", null, "happy"),
                L(Bawab, "الشاي النهارده كان خفيف أوي... مفيش حق شاي؟")
                    .C("خد يا عم عبده خمسة جنيه للشاي", -1, "tip_bawab")
                    .C("ربنا يسهّل يا عم عبده", -1)));

            l.Add(D("neighbor_l5",
                L(UmSayed, "جبت الحاجات؟ وريني... العيش ده سخن؟", null, "surprised"),
                L(UmSayed, "طب ما تنزل تجيبلي رغيفين أنا كمان؟ ... بهزر يا حبيبي، اطلع لمامتك.")));

            l.Add(D("shopper",
                L("زبونة", "الأسعار دي نار يا ناس! كيلو الرز بقى بكام؟", null, "angry")));

            l.Add(D("pedestrian",
                L("واحد معدّي", "إنت رايح فين يا ابني؟ الشارع ده زحمة على طول.")));
        }

        // ------------------------------------------------------------------ calls
        static PhoneCallDefinition Call(string id, string[] lines, string[] responses, string sms)
        {
            var c = ScriptableObject.CreateInstance<PhoneCallDefinition>();
            c.name = "Call_" + id; c.id = id; c.lines = new List<string>(lines);
            c.responses = new List<string>(responses); c.smsIfMissed = sms;
            return c;
        }

        static ListEntry E(string id, int qty = 1) => new ListEntry { id = id, qty = qty };

        static void CreateCalls(List<PhoneCallDefinition> l)
        {
            var c = Call("l1_milk",
                new[] { "ألو! إنت فين؟", "ولو لقيت لبن هات. اللبن أبو غطا أزرق، مش الأحمر!", "ومتتأخرش!" },
                new[] { "حاضر يا ماما", "يا ماما أنا لسه على السلم!" },
                "ماما: هات لبن أبو غطا أزرق. ورد على التليفون يا ولد!");
            c.addItems.Add(E("milk_blue"));
            l.Add(c);

            l.Add(Call("l2_bakery",
                new[] { "إنت عند الفرن؟ العيش يكون سخن!", "وبص كويس... بلدي مش فينو، فاهم؟" },
                new[] { "فاهم يا ماما", "هو في فرق؟" },
                "ماما: العيش بلدي مش فينو!!"));

            c = Call("l3_enter",
                new[] { "إنت في السوبر ماركت؟ طب هات زبدة كمان.", "وعلبة شاي الفلاحة... مش النخلة! أبوك مابيحبهوش." },
                new[] { "حاضر يا ماما", "حاجة تانية؟ ... لا خلاص متقوليش!" },
                "ماما: هات زبدة وشاي الفلاحة (مش النخلة).");
            c.addItems.Add(E("butter")); c.addItems.Add(E("tea_falaha"));
            l.Add(c);

            c = Call("l3_butter_out",
                new[] { "الزبدة خلصت؟! يا خبر...", "خلاص هات سمنة الريف بدالها. السمنة البلدي أحسن أصلاً." },
                new[] { "حاضر يا ماما", "يعني أجيب ولا ماجيبش؟" },
                "ماما: مفيش زبدة؟ هات سمنة الريف.");
            c.removeItems.Add("butter"); c.addItems.Add(E("ghee"));
            l.Add(c);

            c = Call("l4_start",
                new[] { "اسمع، وإنت راجع هات دوا الضغط بتاع بابا من الصيدلية.", "وكيلو طماطم من عند عم صابر الخضري.", "وكارت شحن بعشرة من الكشك.", "وعدّي على المكوجي هات قميص بابا... يا نهار أبيض، الساعة بقت كام؟ يلا بسرعة!" },
                new[] { "حاضر يا ماما... كل ده؟!", "ماما إنتي بتقطعي" },
                "ماما: دوا بابا + كيلو طماطم + كارت شحن 10 + قميص بابا من المكوجي. بسرعة!");
            c.addItems.Add(E("medicine")); c.addItems.Add(E("tomatoes"));
            c.addItems.Add(new ListEntry { id = "card_10", qty = 1, altId = "card_5", altQty = 2 });
            c.addItems.Add(E("shirt"));
            l.Add(c);

            c = Call("l4_cucumber",
                new[] { "بقولك إيه، بلاش طماطم...", "هات خيار بدالها. خالتك جاية وهتعمل سلطة." },
                new[] { "حاضر يا ماما", "هي الطماطم مالها؟!" },
                "ماما: بلاش طماطم، هات خيار.");
            c.removeItems.Add("tomatoes"); c.addItems.Add(E("cucumbers"));
            l.Add(c);

            l.Add(Call("nag",
                new[] { "إنت فين يا ولد؟! الأكل برد!", "لو مارجعتش بسرعة هقفل الباب بالترباس!" },
                new[] { "جاي يا ماما، جاي!", "قربت خلاص!" },
                "ماما: إنت فين؟؟؟ رد على التليفون!"));

            l.Add(Call("l5_balcony",
                new[] { "إنت طالع ولا لأ؟ أنا شايفاك من البلكونة!", "وماتنساش الباقي!" },
                new[] { "طالع يا ماما!", "الباقي؟ ... آه طبعاً" },
                "ماما: اطلع بقى!"));
        }

        // ------------------------------------------------------------------ levels
        static ObjectiveDef O(string id, string text, bool optional = false, bool hidden = false)
            => new ObjectiveDef { id = id, text = text, optional = optional, hidden = hidden };

        static LevelConfig Lv(int index, string scene, string ar, string en, string intro, float time, float par)
        {
            var c = ScriptableObject.CreateInstance<LevelConfig>();
            c.name = "Level0" + index; c.index = index; c.sceneName = scene; c.titleAr = ar; c.titleEn = en;
            c.introAr = intro; c.timeLimit = time; c.parTime = par;
            return c;
        }

        public static readonly string[] SceneNames = { "MainMenu", "Level01_Home", "Level02_Hara", "Level03_Supermarket", "Level04_Errand", "Level05_Inspection" };

        static void CreateLevels(List<LevelConfig> l)
        {
            var a = Lv(1, SceneNames[1], "النزول من البيت", "Leaving Home", "ماما بتنادي... والمشوار لسه بيبدأ.", 300, 120);
            a.objectives.Add(O("talk_mom", "كلّم ماما في المطبخ"));
            a.objectives.Add(O("find_keys", "دوّر على مفاتيح الشقة", false, true));
            a.objectives.Add(O("leave_apt", "اطلع من الشقة", false, true));
            a.objectives.Add(O("call_elevator", "جرّب الأسانسير", false, true));
            a.objectives.Add(O("pass_neighbor", "عدّي من أم سيد على السلم", false, true));
            a.objectives.Add(O("go_down", "انزل على السلم للدور الأرضي", false, true));
            a.objectives.Add(O("exit_building", "اطلع من باب العمارة", false, true));
            a.objectives.Add(O("opt_ball", "رجّع الكورة لكريم", true));
            a.objectives.Add(O("opt_listen", "اسمع أم سيد للآخر", true));
            a.objectives.Add(O("opt_bawab", "سلّم على عم عبده البواب", true));
            l.Add(a);

            a = Lv(2, SceneNames[2], "الحارة المصرية", "The Egyptian Neighborhood", "الشارع زحمة، والفرن في حتة ما... ربنا يستر.", 300, 150);
            a.objectives.Add(O("find_bakery", "دوّر على الفرن"));
            a.objectives.Add(O("buy_bread", "اشتري 5 أرغفة عيش بلدي"));
            a.objectives.Add(O("reach_market", "روح السوبر ماركت", false, true));
            a.objectives.Add(O("opt_directions", "اسأل حد يدلّك صح", true));
            a.objectives.Add(O("opt_nohit", "متتخبطش من ولا عربية", true));
            l.Add(a);

            a = Lv(3, SceneNames[3], "السوبر ماركت", "The Supermarket", "الرفوف كتير والأسعار بتتغير... وماما بتتصل.", 360, 180);
            a.objectives.Add(O("take_basket", "خد سلة"));
            a.objectives.Add(O("find_items", "لم حاجات القائمة في السلة", false, true));
            a.objectives.Add(O("pay", "ادفع عند الكاشير", false, true));
            a.objectives.Add(O("leave_market", "اطلع من السوبر ماركت", false, true));
            a.objectives.Add(O("opt_change", "اتأكد من الباقي", true));
            a.randomEvents.Add("ev_price_up");
            l.Add(a);

            a = Lv(4, SceneNames[4], "مشوار مش هيخلص", "The Endless Errand", "كل ما تخلص حاجة، ماما تفتكر حاجة.", 330, 210);
            a.objectives.Add(O("deliver", "وصّل الأمانة لطنط نادية"));
            a.objectives.Add(O("buy_medicine", "هات دوا بابا من الصيدلية", false, true));
            a.objectives.Add(O("buy_veg", "هات الخضار من عم صابر", false, true));
            a.objectives.Add(O("buy_card", "هات كارت الشحن من الكشك", false, true));
            a.objectives.Add(O("get_shirt", "استلم قميص بابا من المكوجي", false, true));
            a.objectives.Add(O("return_home", "ارجع البيت قبل الوقت ما يخلص"));
            a.objectives.Add(O("opt_help", "ساعد عم حسن في الأنبوبة", true));
            a.objectives.Add(O("opt_cousin", "اعتذر لحمادة ومتقعدش على القهوة", true));
            a.randomEvents.Add("ev_power"); a.randomEvents.Add("ev_dog"); a.randomEvents.Add("ev_neighbor_help");
            a.randomEvents.Add("ev_card_out"); a.randomEvents.Add("ev_list_change"); a.randomEvents.Add("ev_cousin");
            l.Add(a);

            a = Lv(5, SceneNames[5], "المواجهة الأخيرة", "The Final Inspection", "ماما مستنية... ومعاها القائمة.", 200, 90);
            a.objectives.Add(O("go_up", "اطلع البيت (الأسانسير اشتغل!)"));
            a.objectives.Add(O("enter_home", "ادخل الشقة", false, true));
            a.objectives.Add(O("present", "سلّم الحاجات لماما في المطبخ", false, true));
            a.objectives.Add(O("opt_tip", "إدي عم عبده حق الشاي", true));
            a.randomEvents.Add("ev_power");
            l.Add(a);
        }

        public static int TotalOptionalObjectives(IEnumerable<LevelConfig> levels)
        {
            int n = 0;
            foreach (var lv in levels) foreach (var o in lv.objectives) if (o.optional) n++;
            return n;
        }

        // ------------------------------------------------------------------ events
        static RandomEventDefinition Ev(string id, RandomEventType t, string title, string desc, float w, string param = null)
        {
            var e = ScriptableObject.CreateInstance<RandomEventDefinition>();
            e.name = "Event_" + id; e.id = id; e.type = t; e.titleAr = title; e.descriptionAr = desc; e.weight = w; e.param = param;
            return e;
        }

        static void CreateEvents(List<RandomEventDefinition> l)
        {
            l.Add(Ev("ev_power", RandomEventType.PowerOutage, "النور قطع!", "استنى شوية لحد ما الكهربا ترجع...", 1f));
            l.Add(Ev("ev_dog", RandomEventType.DogChase, "كلب الشارع!", "في كلب بيجري وراك... اجري!", 1.2f));
            l.Add(Ev("ev_neighbor_help", RandomEventType.NeighborHelp, "عم حسن محتاج مساعدة", "عم حسن مش قادر يشيل الأنبوبة.", 1f));
            l.Add(Ev("ev_card_out", RandomEventType.ProductUnavailable, "كارت العشرة خلص!", "الكشك مفيهوش كروت بعشرة... هات اتنين بخمسة.", 1f, "card_10"));
            l.Add(Ev("ev_list_change", RandomEventType.ListChange, "ماما غيّرت رأيها", "تغيير مفاجئ في القائمة!", 1f, "l4_cucumber"));
            l.Add(Ev("ev_price_up", RandomEventType.PriceIncrease, "الأسعار زادت!", "سعر حاجة زاد 5 جنيه... عادي يعني.", 1f));
            l.Add(Ev("ev_elevator", RandomEventType.BrokenElevator, "الأسانسير عطلان!", "زي كل يوم.", 0f));
            l.Add(Ev("ev_cousin", RandomEventType.CousinEncounter, "حمادة ابن خالتك!", "قابلت حمادة... ربنا يستر.", 1f));
            l.Find(e => e.id == "ev_dog").oneShot = false; // the street dogs can strike more than once
        }

        // ------------------------------------------------------------------ default run states
        /// <summary>Run state used when a level is started from Level Select with no ongoing run.</summary>
        public static RunState DefaultRunForLevel(int level)
        {
            var r = new RunState { money = 300, startMoney = 300, levelReached = level };
            if (level <= 1) { r.money = 0; return r; }
            r.shoppingList.Add(E("bread_baladi", 5));
            r.shoppingList.Add(E("sugar"));
            r.shoppingList.Add(E("milk_blue"));
            r.SetFlag("has_keys");
            if (level >= 3) { Add(r, "bread_baladi", 5); r.money -= 10; }
            if (level >= 4)
            {
                r.shoppingList.Add(E("tea_falaha")); r.shoppingList.Add(E("ghee"));
                Add(r, "sugar", 1); Add(r, "milk_blue", 1); Add(r, "tea_falaha", 1); Add(r, "ghee", 1);
                r.money -= 38 + 42 + 30 + 55;
            }
            if (level >= 5)
            {
                r.shoppingList.Add(E("medicine")); r.shoppingList.Add(E("tomatoes"));
                r.shoppingList.Add(new ListEntry { id = "card_10", qty = 1, altId = "card_5", altQty = 2 });
                r.shoppingList.Add(E("shirt"));
                Add(r, "medicine", 1); Add(r, "tomatoes", 1); Add(r, "card_10", 1); Add(r, "shirt", 1);
                r.money -= 45 + 20 + 12 + 15;
                r.totalTime = 520f;
            }
            return r;
        }

        static void Add(RunState r, string id, int q) => r.inventory.Add(new ItemStack { id = id, qty = q });
    }
}
