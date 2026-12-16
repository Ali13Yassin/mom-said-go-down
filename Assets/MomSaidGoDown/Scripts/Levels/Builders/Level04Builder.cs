using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Level 4 - مشوار مش هيخلص: a street grid (one 180 m main street + two 140 m side streets) with
    /// the supermarket at the north end, home at the south end and the errands spread in between.
    /// </summary>
    public static class Level04Builder
    {
        public const float L = 90f;     // main street half length (z)
        public const float S = 70f;     // side streets half length (x)
        public const float S1 = 40f;    // north side street (z)
        public const float S2 = -35f;   // south side street (z)
        public const float MarketZ = 70f, HomeZ = -82f, IroningZ = -62f, KioskZ = 5f, CafeZ = -20f;
        public const float PharmacyX = 40f, NadiaX = -45f, VegX = -45f, HassanX = 45f;

        static ShopCounter Counter(Transform dyn, string id, string name, string seller, Vector3 pos, List<string> products, string greeting, NPCController npc)
        {
            var sc = WorldKit.AddTrigger<ShopCounter>(dyn, "Shop_" + id, pos, new Vector3(0.5f, 0.5f, 0.5f));
            Object.DestroyImmediate(sc.GetComponent<BoxCollider>());
            sc.id = id; sc.shopNameAr = name; sc.sellerName = seller; sc.products = products; sc.greeting = greeting; sc.seller = npc; sc.radius = 2.6f; sc.focusOffset = Vector3.zero;
            return sc;
        }

        public static void Build()
        {
            var root = new GameObject("Level04").transform;
            var env = WorldKit.Group(root, "Environment");
            var dyn = WorldKit.Group(root, "Dynamic");
            var look = LevelScaffold.Daylight;
            look.sunEuler = new Vector3(35, 60, 0); look.sun = Pal.H("#FFD49A");
            LevelScaffold.Environment(root, look, "Errand");

            // ---- roads & sidewalks
            StreetKit.RoadZ(env, -4, 4, -L, L);
            float[] sides = { S1, S2 };
            foreach (float sz in sides)
            {
                StreetKit.RoadX(env, -S, -4, sz - 4, sz + 4);
                StreetKit.RoadX(env, 4, S, sz - 4, sz + 4);
                StreetKit.Sidewalk(env, new Vector3(8, 0, sz - 8), new Vector3(S, 0, sz - 4));
                StreetKit.Sidewalk(env, new Vector3(8, 0, sz + 4), new Vector3(S, 0, sz + 8));
                StreetKit.Sidewalk(env, new Vector3(-S, 0, sz - 8), new Vector3(-8, 0, sz - 4));
                StreetKit.Sidewalk(env, new Vector3(-S, 0, sz + 4), new Vector3(-8, 0, sz + 8));
                StreetKit.Crosswalk(env, new Vector3(0, 0, sz + 6.5f), true);
                StreetKit.Crosswalk(env, new Vector3(0, 0, sz - 6.5f), true);
                StreetKit.Crosswalk(env, new Vector3(10.5f, 0, sz), false);
                StreetKit.Crosswalk(env, new Vector3(-10.5f, 0, sz), false);
                StreetKit.DressStreet(env, new Vector3(-S, 0, sz), new Vector3(-8, 0, sz), 4f, 8f, 200 + (int)sz);
                StreetKit.DressStreet(env, new Vector3(8, 0, sz), new Vector3(S, 0, sz), 4f, 8f, 300 + (int)sz);
            }
            float[][] mainSegs = { new[] { -L, S2 - 4 }, new[] { S2 + 4, S1 - 4 }, new[] { S1 + 4, L } };
            foreach (var seg in mainSegs)
            {
                StreetKit.Sidewalk(env, new Vector3(4, 0, seg[0]), new Vector3(8, 0, seg[1]));
                StreetKit.Sidewalk(env, new Vector3(-8, 0, seg[0]), new Vector3(-4, 0, seg[1]));
                StreetKit.Furniture(env, new Vector3(4.6f, 0.15f, seg[0] + 2), new Vector3(4.6f, 0.15f, seg[1] - 2), 80 + (int)seg[0]);
                StreetKit.Furniture(env, new Vector3(-4.6f, 0.15f, seg[0] + 2), new Vector3(-4.6f, 0.15f, seg[1] - 2), 90 + (int)seg[0]);
            }
            StreetKit.Dressing(env, -L, L, 4f, 8f, 41);

            // ---- buildings along the main street (east faces -x, west faces +x)
            void MainRow(float x, float yaw, float z0, float z1, int seed)
            {
                if (z1 - z0 > 5f) StreetKit.Row(env, new Vector3(x, 0, z0), Vector3.forward, z1 - z0, yaw, seed, null, 0.5f, 3, 5);
            }
            BuildingKit.Building(env, "HomeBuilding", new Vector3(8, 0, HomeZ), -90, 12, 4, 10, 17, null, true);
            MainRow(8, -90, HomeZ + 6, S2 - 8, 401);
            MainRow(8, -90, S2 + 8, S1 - 8, 402);
            MainRow(8, -90, S1 + 8, MarketZ - 6, 403);
            BuildingKit.Building(env, "Supermarket", new Vector3(8, 0, MarketZ), -90, 12, 4, 10, 140, new BuildingKit.ShopSpec { sign = "سوبر ماركت الخير", signColor = Pal.H("#2E7D32"), awning = Pal.H("#F9A825") });
            MainRow(8, -90, MarketZ + 6, L, 404);
            BuildingKit.Building(env, "SouthFill", new Vector3(8, 0, HomeZ - 7f), -90, 2f, 4, 10, 405, null, false);
            MainRow(-8, 90, -L, IroningZ - 5, 411);
            BuildingKit.Building(env, "Ironing", new Vector3(-8, 0, IroningZ), 90, 10, 4, 10, 143, new BuildingKit.ShopSpec { sign = "مكوجي رِجل - عم سمير", signColor = Pal.H("#6A1B9A"), awning = Pal.H("#90CAF9") });
            MainRow(-8, 90, IroningZ + 5, S2 - 8, 412);
            MainRow(-8, 90, S2 + 8, S1 - 8, 413);
            MainRow(-8, 90, S1 + 8, L, 414);

            // ---- side streets (rows start 10 m from the corner so blocks never overlap)
            void SideRow(float x0, float x1, float z, float yaw, int seed)
            {
                if (x1 - x0 > 5f) StreetKit.Row(env, new Vector3(x0, 0, z), Vector3.right, x1 - x0, yaw, seed, null, 0.4f, 3, 5);
            }
            SideRow(18, PharmacyX - 5, S1 + 8, 180, 421);
            BuildingKit.Building(env, "Pharmacy", new Vector3(PharmacyX, 0, S1 + 8), 180, 10, 4, 10, 141, new BuildingKit.ShopSpec { sign = "صيدلية الشفاء", signColor = Pal.H("#2E7D32"), awning = Pal.H("#FFFFFF"), subSign = "24 ساعة" });
            SideRow(PharmacyX + 5, S, S1 + 8, 180, 422);
            SideRow(18, S, S1 - 8, 0, 423);
            SideRow(-S, -18, S1 + 8, 180, 424);
            SideRow(-S, -18, S1 - 8, 0, 425);
            SideRow(18, S, S2 + 8, 180, 426);
            SideRow(18, S, S2 - 8, 0, 427);
            SideRow(-S, -18, S2 + 8, 180, 428);
            SideRow(-S, -18, S2 - 8, 0, 429);
            BuildingKit.Building(env, "EndN", new Vector3(0, 0, L + 0.5f), 180, 16, 5, 8, 71, null, false);
            BuildingKit.Building(env, "EndS", new Vector3(0, 0, -L - 0.5f), 0, 16, 5, 8, 72, null, false);
            foreach (float sz in sides)
            {
                BuildingKit.Building(env, "EndE" + sz, new Vector3(S + 0.5f, 0, sz), -90, 16, 5, 8, 73 + (int)sz, null, false);
                BuildingKit.Building(env, "EndW" + sz, new Vector3(-S - 0.5f, 0, sz), 90, 16, 5, 8, 74 + (int)sz, null, false);
                WorldKit.Blocker(env, "BE" + sz, new Vector3(S, 3, sz), new Vector3(1, 6, 20));
                WorldKit.Blocker(env, "BW" + sz, new Vector3(-S, 3, sz), new Vector3(1, 6, 20));
            }
            WorldKit.Blocker(env, "BN", new Vector3(0, 3, L), new Vector3(20, 6, 1));
            WorldKit.Blocker(env, "BS", new Vector3(0, 3, -L), new Vector3(20, 6, 1));
            BuildingKit.Minaret(env, new Vector3(30, 0, 5), 34f);
            BuildingKit.Minaret(env, new Vector3(-40, 0, -70), 28f);

            WorldKit.Sign(env, "شارع السعادة", new Vector3(4.6f, 3f, S1 + 8.6f), Quaternion.Euler(0, 180, 0), 1.8f, 0.45f, Pal.H("#1D4E89"), Color.white, 0.04f);
            WorldKit.Sign(env, "حارة الورد", new Vector3(8.6f, 3f, S1 - 4.6f), Quaternion.Euler(0, -90, 0), 1.6f, 0.45f, Pal.H("#1D4E89"), Color.white, 0.04f);
            WorldKit.Sign(env, "حارة الياسمين", new Vector3(8.6f, 3f, S2 - 4.6f), Quaternion.Euler(0, -90, 0), 1.6f, 0.45f, Pal.H("#1D4E89"), Color.white, 0.04f);
            int[] parked = { 60, 25, 12, -10, -50, -70 };
            for (int i = 0; i < parked.Length; i++) StreetKit.Parked(env, new Vector3(i % 2 == 0 ? 3.4f : -3.4f, 0.05f, parked[i]), i % 2 == 0 ? 0 : 180, i + 10);

            // ---- shops
            WorldKit.Box(env, "PharmacyCounter", new Vector3(PharmacyX, 0.6f, S1 + 7.4f), new Vector3(3f, 0.9f, 0.6f), MaterialLibrary.Get(Pal.White, 0.5f), true);
            var pharmacist = LevelScaffold.NPC(dyn, "Pharmacist", () => new CharacterStyle { skin = Pal.Skins[3], shirt = Pal.H("#00897B"), outfit = Outfit.Coat, hairStyle = HairStyle.Hijab, hair = Pal.H("#004D40"), glasses = true }, "د. منى", new Vector3(PharmacyX, 0.15f, S1 + 7.9f), 180, "pharmacist", null, null, false, NPCMode.Idle, false);
            var pharmacy = Counter(dyn, "pharmacy", "صيدلية الشفاء", "د. منى", new Vector3(PharmacyX, 1.1f, S1 + 6.6f), new List<string> { "medicine" }, "أهلاً يا حبيبي، دوا الضغط بتاع بابا؟ موجود.", pharmacist);
            StreetKit.Kiosk(env, new Vector3(-6.4f, 0.15f, KioskZ), 90, "كشك عم رمضان");
            var kioskMan = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[1], shirt = Pal.H("#455A64"), hairStyle = HairStyle.Bald, mustache = true, glasses = true }, "عم رمضان", new Vector3(-7.2f, 0.15f, KioskZ), 90, "kiosk_man", null, null, false, NPCMode.Idle, false);
            var kiosk = Counter(dyn, "kiosk", "كشك عم رمضان", "عم رمضان", new Vector3(-5.6f, 1f, KioskZ), new List<string> { "card_10", "card_5", "chips", "juice" }, "أهلاً يا كابتن! كروت شحن؟ موجود.", kioskMan);
            StreetKit.VendorCart(env, new Vector3(VegX, 0.15f, S2 - 6f), 0, Pal.H("#C62828"), "خضار عم صابر", Pal.H("#E53935"));
            var vegMan = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#5D4037"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Taqiyah, mustache = true, belly = 1.2f }, "عم صابر", new Vector3(VegX - 1.6f, 0.15f, S2 - 6.3f), 90, "veg_man", null, null, false, NPCMode.Idle, false);
            var veg = Counter(dyn, "veg", "خضار عم صابر", "عم صابر", new Vector3(VegX, 1f, S2 - 5.1f), new List<string> { "tomatoes", "cucumbers", "onions" }, "الطماطم حمرا زي الورد! والخيار بلدي!", vegMan);
            WorldKit.Box(env, "IroningTable", new Vector3(-7.2f, 0.6f, IroningZ), new Vector3(0.7f, 0.9f, 2.4f), MaterialLibrary.Textured("wood", Pal.H("#795548"), Vector2.one), true);
            WorldKit.Box(env, "BigIron", new Vector3(-7.2f, 1.15f, IroningZ - 0.4f), new Vector3(0.3f, 0.2f, 0.5f), MaterialLibrary.Get(Pal.H("#424242"), 0.7f, 0.7f), false);
            WorldKit.Box(env, "FoldedShirts", new Vector3(-7.2f, 1.1f, IroningZ + 0.6f), new Vector3(0.4f, 0.15f, 0.5f), MaterialLibrary.Get(Pal.H("#90CAF9")), false);
            var ironMan = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[1], shirt = Pal.H("#BDBDBD"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Short, mustache = true }, "عم سمير", new Vector3(-7.7f, 0.15f, IroningZ - 1.2f), 90, "iron_man", null, null, false, NPCMode.Idle, false);
            var ironing = Counter(dyn, "ironing", "مكوجي عم سمير", "عم سمير", new Vector3(-6.4f, 1.1f, IroningZ), new List<string> { "shirt" }, "قميص أبوك جاهز ومكوي، 15 جنيه بس.", ironMan);
            StreetKit.Cafe(env, new Vector3(-6f, 0.15f, CafeZ), 90);

            // ---- people
            var owner = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[0], shirt = Pal.H("#FFFFFF"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Taqiyah, beard = true, belly = 1.3f }, "الحاج سعيد", new Vector3(6.9f, 0.15f, MarketZ - 3.4f), -40, "owner", null, new[] { "ربنا يسهلك يا ابني!" });
            var nadia = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[3], shirt = Pal.H("#F06292"), outfit = Outfit.Dress, hairStyle = HairStyle.Hijab, hair = Pal.H("#880E4F"), belly = 1.2f }, "طنط نادية", new Vector3(NadiaX, 0.15f, S1 + 6.9f), 180, "nadia", "nadia_nobag");
            var hassan = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#8D6E63"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Bald, mustache = true, glasses = true, belly = 1.15f }, "عم حسن", new Vector3(HassanX, 0.15f, S2 + 6.4f), 180, "hassan", null, new[] { "آه يا ضهري..." });
            var gas = PropBuilder.GasCylinder(dyn, new Vector3(HassanX + 0.9f, 0.15f, S2 + 6.2f));
            var gasI = gas.AddComponent<EventInteractable>(); gasI.id = "gas"; gasI.prompt = "شيل الأنبوبة"; gasI.radius = 2f; gasI.focusOffset = new Vector3(0, 0.5f, 0); gasI.interactable = false;
            var hassanDoor = WorldKit.Group(dyn, "HassanDoor"); hassanDoor.position = new Vector3(HassanX + 12f, 1.2f, S2 + 7.6f);
            var hdI = hassanDoor.gameObject.AddComponent<EventInteractable>(); hdI.id = "hassan_door"; hdI.prompt = "حط الأنبوبة عند باب عم حسن"; hdI.radius = 2.6f; hdI.focusOffset = Vector3.zero; hdI.interactable = false;
            var cousin = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[4], shirt = Pal.H("#FF7043"), pants = Pal.H("#1A237E"), hairStyle = HairStyle.Curly, scale = 1.02f }, "حمادة", new Vector3(-5.8f, 0.15f, CafeZ - 0.5f), 90, "cousin", null, new[] { "تعالى نقعد شوية!" });
            var dog = PropBuilder.Dog("StreetDog");
            dog.transform.SetParent(dyn, false); dog.transform.position = new Vector3(NadiaX + 12f, 0.15f, S1 + 6.2f); dog.transform.rotation = Quaternion.Euler(0, 90, 0);
            var dogC = dog.AddComponent<DogChaser>(); dogC.rig = dog.GetComponent<DogRig>();
            var dog2 = PropBuilder.Dog("StreetDog2", Pal.H("#3E2723"));
            dog2.transform.SetParent(dyn, false); dog2.transform.position = new Vector3(5.6f, 0.15f, -55f); dog2.transform.rotation = Quaternion.Euler(0, -90, 0);
            var dogC2 = dog2.AddComponent<DogChaser>(); dogC2.rig = dog2.GetComponent<DogRig>();

            var r = new System.Random(4);
            for (int i = 0; i < 22; i++)
            {
                Vector3 p;
                if (i < 12) p = new Vector3(i % 2 == 0 ? 6f : -6f, 0.15f, -80f + i * 14f);
                else { float sz = i % 2 == 0 ? S1 : S2; p = new Vector3(-60f + (i - 12) * 13f, 0.15f, sz + (r.NextDouble() < 0.5 ? 6f : -6f)); }
                if ((Mathf.Abs(p.z - S1) < 5f || Mathf.Abs(p.z - S2) < 5f) && Mathf.Abs(p.x) < 9f) p.z += 10f;
                StreetKit.Pedestrian(dyn, p, 1000 + i, NPCMode.Wander, 3f);
            }
            StreetKit.Crosser(dyn, new Vector3(-6f, 0.15f, S1 + 6.5f), new Vector3(6f, 0.15f, S1 + 6.5f), 1101);
            StreetKit.Crosser(dyn, new Vector3(9.5f, 0.15f, S2 - 6f), new Vector3(9.5f, 0.15f, S2 + 6f), 1102);
            StreetKit.Crosser(dyn, new Vector3(6f, 0.15f, -5f), new Vector3(-6f, 0.15f, -4f), 1103).walkSpeed = 3.4f;

            // ---- traffic
            StreetKit.Vehicle(dyn, 0, new Vector3(1.6f, 0, -L + 1), new Vector3(1.6f, 0, L - 1), 7f, 0.1f, 11);
            StreetKit.Vehicle(dyn, 3, new Vector3(1.6f, 0, -L + 1), new Vector3(1.6f, 0, L - 1), 6f, 0.45f, 12);
            StreetKit.Vehicle(dyn, 2, new Vector3(1.6f, 0, -L + 1), new Vector3(1.6f, 0, L - 1), 7.5f, 0.8f, 17);
            StreetKit.Vehicle(dyn, 4, new Vector3(-1.6f, 0, L - 1), new Vector3(-1.6f, 0, -L + 1), 6f, 0.3f, 13);
            StreetKit.Vehicle(dyn, 2, new Vector3(-1.6f, 0, L - 1), new Vector3(-1.6f, 0, -L + 1), 7.5f, 0.65f, 14);
            StreetKit.Vehicle(dyn, 1, new Vector3(-1.6f, 0, L - 1), new Vector3(-1.6f, 0, -L + 1), 8f, 0.95f, 18);
            int vs = 20;
            foreach (float sz in sides)
            {
                StreetKit.Vehicle(dyn, 1, new Vector3(-S + 1, 0, sz - 1.6f), new Vector3(S - 1, 0, sz - 1.6f), 6.5f, 0.25f, vs++);
                StreetKit.Vehicle(dyn, 0, new Vector3(S - 1, 0, sz + 1.6f), new Vector3(-S + 1, 0, sz + 1.6f), 6.5f, 0.7f, vs++);
            }
            StreetKit.DonkeyCart(dyn, new Vector3(-1.6f, 0, L - 1), new Vector3(-1.6f, 0, -L + 1), 2.2f, 0.5f);

            // ---- triggers
            var home = WorldKit.AddTrigger<TriggerZone>(dyn, "T_home", new Vector3(6.8f, 1f, HomeZ), new Vector3(2.6f, 3f, 4f));
            home.id = "home"; home.oneShot = false;
            var homeMark = WorldKit.Group(dyn, "HomeMarker"); homeMark.position = new Vector3(7.5f, 0, HomeZ);

            var spawn = new Vector3(6.0f, 0.2f, MarketZ - 1.5f);
            var player = LevelScaffold.Player(dyn, spawn, 180);
            LevelScaffold.CameraRig(root, player.transform);
            var lm = LevelScaffold.Manager<Level04Director>(root, 4, spawn, 180, false, "amb_street");
            var d = (Level04Director)lm.director;
            d.owner = owner; d.nadia = nadia; d.hassan = hassan; d.cousin = cousin; d.dog = dogC; d.dog2 = dogC2;
            d.gas = gasI; d.hassanDoor = hdI; d.pharmacy = pharmacy; d.kiosk = kiosk; d.veg = veg; d.ironing = ironing; d.home = homeMark;
        }
    }
}
