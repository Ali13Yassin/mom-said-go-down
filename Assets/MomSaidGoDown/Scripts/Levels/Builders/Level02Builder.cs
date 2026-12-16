using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Level 2 - الحارة: a 240 m main street crossed by a busy side street. The bakery is across the
    /// road half-way down, the supermarket is past the crossroads near the far end.
    /// </summary>
    public static class Level02Builder
    {
        public const float ZMin = -12f, ZMax = 232f, CrossZ = 140f, CrossHalf = 48f;
        public const float BakeryZ = 96f, MarketZ = 212f;

        public static void Build()
        {
            var root = new GameObject("Level02").transform;
            var env = WorldKit.Group(root, "Environment");
            var dyn = WorldKit.Group(root, "Dynamic");
            LevelScaffold.Environment(root, LevelScaffold.Daylight, "Hara");

            float c0 = CrossZ - 4f, c1 = CrossZ + 4f;
            // roads
            StreetKit.RoadZ(env, -4, 4, ZMin, ZMax);
            StreetKit.RoadX(env, -CrossHalf, -4, c0, c1);
            StreetKit.RoadX(env, 4, CrossHalf, c0, c1);
            // main sidewalks (split by the cross street)
            StreetKit.Sidewalk(env, new Vector3(4, 0, ZMin), new Vector3(8, 0, c0));
            StreetKit.Sidewalk(env, new Vector3(4, 0, c1), new Vector3(8, 0, ZMax));
            StreetKit.Sidewalk(env, new Vector3(-8, 0, ZMin), new Vector3(-4, 0, c0));
            StreetKit.Sidewalk(env, new Vector3(-8, 0, c1), new Vector3(-4, 0, ZMax));
            // cross-street sidewalks
            StreetKit.Sidewalk(env, new Vector3(8, 0, c0 - 4), new Vector3(CrossHalf, 0, c0));
            StreetKit.Sidewalk(env, new Vector3(8, 0, c1), new Vector3(CrossHalf, 0, c1 + 4));
            StreetKit.Sidewalk(env, new Vector3(-CrossHalf, 0, c0 - 4), new Vector3(-8, 0, c0));
            StreetKit.Sidewalk(env, new Vector3(-CrossHalf, 0, c1), new Vector3(-8, 0, c1 + 4));
            StreetKit.Crosswalk(env, new Vector3(0, 0, 58), true);
            StreetKit.Crosswalk(env, new Vector3(0, 0, c0 - 2.5f), true);
            StreetKit.Crosswalk(env, new Vector3(0, 0, c1 + 2.5f), true);
            StreetKit.Crosswalk(env, new Vector3(0, 0, 200), true);
            StreetKit.Crosswalk(env, new Vector3(10.5f, 0, CrossZ), false);
            StreetKit.Crosswalk(env, new Vector3(-10.5f, 0, CrossZ), false);

            // ---- buildings: right side (facing -x)
            BuildingKit.Building(env, "HomeBuilding", new Vector3(8, 0, 0), -90, 12, 4, 10, 17, null, true);
            StreetKit.Row(env, new Vector3(8, 0, 6), Vector3.forward, c0 - 4 - 6, -90, 21);
            StreetKit.Row(env, new Vector3(8, 0, c1 + 4), Vector3.forward, MarketZ - 6 - (c1 + 4), -90, 23);
            BuildingKit.Building(env, "Supermarket", new Vector3(8, 0, MarketZ), -90, 12, 5, 10, 140,
                new BuildingKit.ShopSpec { sign = "سوبر ماركت الخير", signColor = Pal.H("#2E7D32"), awning = Pal.H("#F9A825"), subSign = "مفتوح" });
            StreetKit.Row(env, new Vector3(8, 0, MarketZ + 6), Vector3.forward, ZMax - MarketZ - 6, -90, 24);
            // left side (facing +x)
            StreetKit.Row(env, new Vector3(-8, 0, ZMin + 6), Vector3.forward, BakeryZ - 5 - (ZMin + 6), 90, 22);
            BuildingKit.Building(env, "Bakery", new Vector3(-8, 0, BakeryZ), 90, 10, 4, 10, 141,
                new BuildingKit.ShopSpec { sign = "فرن العيش البلدي", signColor = Pal.H("#8D4A1E"), awning = Pal.H("#C62828"), subSign = "عيش سخن" });
            StreetKit.Row(env, new Vector3(-8, 0, BakeryZ + 5), Vector3.forward, c0 - 4 - (BakeryZ + 5), 90, 25);
            StreetKit.Row(env, new Vector3(-8, 0, c1 + 4), Vector3.forward, ZMax - (c1 + 4), 90, 26);
            // cross street rows (start 10 m away from the corners so blocks never overlap)
            StreetKit.Row(env, new Vector3(18, 0, c0 - 4), Vector3.right, CrossHalf - 18, 0, 27);
            StreetKit.Row(env, new Vector3(18, 0, c1 + 4), Vector3.right, CrossHalf - 18, 180, 28);
            StreetKit.Row(env, new Vector3(-CrossHalf, 0, c0 - 4), Vector3.right, CrossHalf - 18, 0, 29);
            StreetKit.Row(env, new Vector3(-CrossHalf, 0, c1 + 4), Vector3.right, CrossHalf - 18, 180, 30);
            // ends
            BuildingKit.Building(env, "EndNorth", new Vector3(0, 0, ZMax + 0.5f), 180, 16, 5, 8, 99, null, false);
            BuildingKit.Building(env, "EndSouth", new Vector3(0, 0, ZMin - 0.5f), 0, 16, 5, 8, 98, null, false);
            BuildingKit.Building(env, "EndEast", new Vector3(CrossHalf + 0.5f, 0, CrossZ), -90, 16, 5, 8, 97, null, false);
            BuildingKit.Building(env, "EndWest", new Vector3(-CrossHalf - 0.5f, 0, CrossZ), 90, 16, 5, 8, 96, null, false);
            BuildingKit.Minaret(env, new Vector3(-26, 0, 70), 30f);
            BuildingKit.Minaret(env, new Vector3(30, 0, 180), 26f);
            WorldKit.Blocker(env, "BoundN", new Vector3(0, 3, ZMax), new Vector3(20, 6, 1));
            WorldKit.Blocker(env, "BoundS", new Vector3(0, 3, ZMin), new Vector3(20, 6, 1));
            WorldKit.Blocker(env, "BoundE", new Vector3(CrossHalf, 3, CrossZ), new Vector3(1, 6, 20));
            WorldKit.Blocker(env, "BoundW", new Vector3(-CrossHalf, 3, CrossZ), new Vector3(1, 6, 20));

            StreetKit.Furniture(env, new Vector3(4.6f, 0.15f, ZMin + 4), new Vector3(4.6f, 0.15f, c0 - 2), 5);
            StreetKit.Furniture(env, new Vector3(4.6f, 0.15f, c1 + 2), new Vector3(4.6f, 0.15f, ZMax - 4), 7);
            StreetKit.Furniture(env, new Vector3(-4.6f, 0.15f, ZMin + 4), new Vector3(-4.6f, 0.15f, c0 - 2), 6);
            StreetKit.Furniture(env, new Vector3(-4.6f, 0.15f, c1 + 2), new Vector3(-4.6f, 0.15f, ZMax - 4), 8);
            StreetKit.Dressing(env, ZMin, ZMax, 4f, 8f, 31);
            WorldKit.Sign(env, "الفرن ←", new Vector3(5.5f, 2.6f, 50f), Quaternion.Euler(0, 180, 0), 1.6f, 0.5f, Pal.H("#8D4A1E"), Color.white, 0.04f);
            WorldKit.Cyl(env, "SignPole", new Vector3(5.5f, 1.3f, 50.05f), 0.08f, 2.6f, Pal.H("#555555"), true);
            WorldKit.Sign(env, "شارع السعادة", new Vector3(-5f, 3f, 3f), Quaternion.Euler(0, 90, 0), 1.8f, 0.45f, Pal.H("#1D4E89"), Color.white, 0.04f);
            WorldKit.Sign(env, "سوبر ماركت ↑", new Vector3(5.5f, 2.6f, c1 + 6), Quaternion.Euler(0, 180, 0), 1.8f, 0.5f, Pal.H("#2E7D32"), Color.white, 0.04f);
            WorldKit.Cyl(env, "SignPole2", new Vector3(5.5f, 1.3f, c1 + 6.05f), 0.08f, 2.6f, Pal.H("#555555"), true);

            int[] parkedZ = { 14, 52, 66, 88, 120, 160, 178, 196, 224 };
            for (int i = 0; i < parkedZ.Length; i++) StreetKit.Parked(env, new Vector3(i % 2 == 0 ? 3.4f : -3.4f, 0.05f, parkedZ[i]), i % 2 == 0 ? 0 : 180, i);

            // ---- vendors and shops
            StreetKit.VendorCart(env, new Vector3(6f, 0.15f, 20f), -90, Pal.H("#F9A825"), "فول عم فرج", Pal.H("#8D6E3C"));
            var foulVendor = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#ECEFF1"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Taqiyah, mustache = true, belly = 1.3f }, "عم فرج", new Vector3(6.6f, 0.15f, 21.4f), -90, "foul_vendor", null, null, false, NPCMode.Idle, false);
            var foul = Shop(dyn, "foul", new Vector3(5.5f, 1f, 20f), "عربية فول عم فرج", "عم فرج", new List<string> { "foul" }, "فول يا جميل! سندوتش فول بالزيت الحار بتمانية جنيه، يجيبك من الآخر!", foulVendor);

            StreetKit.VendorCart(env, new Vector3(-6f, 0.15f, 70f), 90, Pal.H("#43A047"), "فاكهة الموسم", Pal.H("#FB8C00"));
            StreetKit.VendorCart(env, new Vector3(-6f, 0.15f, 182f), 90, Pal.H("#8BC34A"), "عصير قصب", Pal.H("#7CB342"));
            StreetKit.VendorCart(env, new Vector3(6f, 0.15f, 166f), -90, Pal.H("#E91E63"), "حلاوة وسمسمية", Pal.H("#FFCA28"));
            StreetKit.Kiosk(env, new Vector3(6.4f, 0.15f, 118f), -90, "كشك عم رمضان");
            var kioskMan = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[1], shirt = Pal.H("#455A64"), hairStyle = HairStyle.Bald, mustache = true, glasses = true }, "عم رمضان", new Vector3(7.2f, 0.15f, 118f), -90, "kiosk_man", null, null, false, NPCMode.Idle, false);
            Shop(dyn, "kiosk", new Vector3(5.6f, 1f, 118f), "كشك عم رمضان", "عم رمضان", new List<string> { "chips", "juice" }, "أي خدمة يا كابتن؟ شيبس؟ عصير ساقع؟", kioskMan);

            WorldKit.Box(env, "BakeryCounter", new Vector3(-7.3f, 0.6f, BakeryZ), new Vector3(0.7f, 0.9f, 3f), MaterialLibrary.Textured("wood", Pal.H("#8D5A2B"), new Vector2(2, 1)), true);
            for (int i = 0; i < 10; i++)
                WorldKit.Cyl(env, "BreadPile", new Vector3(-7.3f + (i % 2) * 0.1f, 1.08f + (i / 5) * 0.05f, BakeryZ - 1.2f + (i % 5) * 0.5f), 0.35f, 0.05f, MaterialLibrary.Get(Pal.H("#C98A4B"), 0.2f), false);
            var baker = LevelScaffold.NPC(dyn, "Baker", () => new CharacterStyle { skin = Pal.Skins[0], shirt = Pal.H("#FFFFFF"), pants = Pal.H("#5D4037"), outfit = Outfit.Apron, hairStyle = HairStyle.Taqiyah, mustache = true, belly = 1.25f }, "عم مجدي الفرّان", new Vector3(-7.85f, 0.15f, BakeryZ + 0.5f), 90, "baker", null, null, false, NPCMode.Idle, false);
            var bakery = Shop(dyn, "bakery", new Vector3(-6.6f, 1.1f, BakeryZ), "فرن العيش البلدي", "عم مجدي", new List<string> { "bread_baladi", "bread_fino" }, "العيش لسه طالع من الفرن! الرغيف البلدي بجنيهين، والفينو بتلاتة.", baker);
            for (int i = 0; i < 4; i++)
            {
                var q = StreetKit.Pedestrian(dyn, new Vector3(-5.2f, 0.15f, BakeryZ - 3.5f - i * 1.0f), 700 + i, NPCMode.Idle);
                q.transform.rotation = Quaternion.identity;
                q.lookAtPlayer = false;
            }

            // ---- people
            LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#795548"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Bald, mustache = true, glasses = true, belly = 1.2f }, "عم حسن", new Vector3(5.8f, 0.15f, 11f), -60, "wrong_dir", "wrong_dir");
            LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[0], shirt = Pal.H("#6A1B9A"), hair = Pal.H("#00695C"), outfit = Outfit.Dress, hairStyle = HairStyle.Hijab, belly = 1.15f }, "أم هاني", new Vector3(5.6f, 0.15f, 60f), -90, "right_dir", "right_dir");
            LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[1], shirt = Pal.H("#00838F"), hairStyle = HairStyle.Cap, accent = Pal.H("#C62828") }, "واد بيهزر", new Vector3(5.8f, 0.15f, c1 + 9f), -90, "prankster", null,
                new[] { "السوبر ماركت؟ ده في الشارع اللي على اليمين... ولا الشمال؟ هههه", "ارجع ورا يا كابتن، السوبر ماركت قفل! ... بهزر يا عم." });
            for (int i = 0; i < 16; i++)
            {
                float z = 8 + i * 14f;
                if (Mathf.Abs(z - CrossZ) < 8f) z += 12f;
                StreetKit.Pedestrian(dyn, new Vector3(i % 2 == 0 ? 6f : -6f, 0.15f, z), 500 + i, NPCMode.Wander, 3.5f);
            }
            for (int i = 0; i < 4; i++)
                StreetKit.Pedestrian(dyn, new Vector3(i < 2 ? 20f + i * 14f : -20f - (i - 2) * 14f, 0.15f, i % 2 == 0 ? c0 - 2 : c1 + 2), 560 + i, NPCMode.Wander, 3f);
            StreetKit.Crosser(dyn, new Vector3(-6f, 0.15f, 58f), new Vector3(6f, 0.15f, 58.5f), 801);
            StreetKit.Crosser(dyn, new Vector3(6f, 0.15f, 110f), new Vector3(-6f, 0.15f, 111f), 802);
            StreetKit.Crosser(dyn, new Vector3(-6f, 0.15f, 200f), new Vector3(6f, 0.15f, 200.5f), 803);
            var runner = StreetKit.Crosser(dyn, new Vector3(6f, 0.15f, 152f), new Vector3(-6f, 0.15f, 154f), 804);
            runner.walkSpeed = 3.6f; runner.waitAtPoint = 2f; // kids running across without looking

            // ---- traffic (drive on the right)
            StreetKit.Vehicle(dyn, 0, new Vector3(1.6f, 0, ZMin + 1), new Vector3(1.6f, 0, ZMax - 1), 7.5f, 0.0f, 1);
            StreetKit.Vehicle(dyn, 2, new Vector3(1.6f, 0, ZMin + 1), new Vector3(1.6f, 0, ZMax - 1), 6.5f, 0.35f, 2);
            StreetKit.Vehicle(dyn, 3, new Vector3(1.6f, 0, ZMin + 1), new Vector3(1.6f, 0, ZMax - 1), 7.0f, 0.7f, 6);
            StreetKit.Vehicle(dyn, 4, new Vector3(-1.6f, 0, ZMax - 1), new Vector3(-1.6f, 0, ZMin + 1), 6.0f, 0.1f, 3);
            StreetKit.Vehicle(dyn, 1, new Vector3(-1.6f, 0, ZMax - 1), new Vector3(-1.6f, 0, ZMin + 1), 8.0f, 0.4f, 4);
            StreetKit.Vehicle(dyn, 3, new Vector3(-1.6f, 0, ZMax - 1), new Vector3(-1.6f, 0, ZMin + 1), 7.0f, 0.65f, 5);
            StreetKit.Vehicle(dyn, 0, new Vector3(-1.6f, 0, ZMax - 1), new Vector3(-1.6f, 0, ZMin + 1), 7.5f, 0.88f, 7);
            StreetKit.Vehicle(dyn, 1, new Vector3(-CrossHalf + 1, 0, CrossZ - 1.6f), new Vector3(CrossHalf - 1, 0, CrossZ - 1.6f), 7f, 0.2f, 8);
            StreetKit.Vehicle(dyn, 2, new Vector3(CrossHalf - 1, 0, CrossZ + 1.6f), new Vector3(-CrossHalf + 1, 0, CrossZ + 1.6f), 6.5f, 0.6f, 9);
            StreetKit.DonkeyCart(dyn, new Vector3(1.6f, 0, ZMin + 1), new Vector3(1.6f, 0, ZMax - 1), 2.4f, 0.3f);

            // ---- triggers
            var bz = WorldKit.AddTrigger<TriggerZone>(dyn, "T_bakery", new Vector3(-6f, 1f, BakeryZ), new Vector3(4.5f, 3f, 12f)); bz.id = "bakery_zone";
            var md = WorldKit.AddTrigger<TriggerZone>(dyn, "T_market", new Vector3(7.1f, 1f, MarketZ), new Vector3(2.2f, 3f, 5f)); md.id = "market_door"; md.oneShot = false;

            var spawn = new Vector3(6.4f, 0.2f, 0f);
            var player = LevelScaffold.Player(dyn, spawn, 0);
            LevelScaffold.CameraRig(root, player.transform);
            var lm = LevelScaffold.Manager<Level02Director>(root, 2, spawn, 0, false, "amb_street");
            var dir = (Level02Director)lm.director;
            dir.bakery = bakery; dir.marketDoor = md.transform;
        }

        static ShopCounter Shop(Transform dyn, string id, Vector3 pos, string name, string seller, List<string> products, string greeting, NPCController npc)
        {
            var sc = WorldKit.AddTrigger<ShopCounter>(dyn, "Shop_" + id, pos, new Vector3(0.5f, 0.5f, 0.5f));
            Object.DestroyImmediate(sc.GetComponent<BoxCollider>());
            sc.id = id; sc.shopNameAr = name; sc.sellerName = seller; sc.products = products; sc.greeting = greeting; sc.seller = npc;
            sc.radius = 2.6f; sc.focusOffset = Vector3.zero;
            return sc;
        }
    }
}
