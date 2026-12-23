using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Builds the unified «شارع المحطة» (Sharea Al-Mahatta) Multi-Street Cairo Neighborhood:
    /// - 6-Floor Apartment Building + Walkable Roof (السطح) + Rooftop Clothesline Zipline + Balcony Basket (السبت)
    /// - Main Street (شارع المحطة, East-West): Grocery, Ahwa Café, Koshary, Corner Koshk (with normal red soda fridge!)
    /// - West Side Street (حارة الياسمين, South): Baladi Bakery & Dr. Mina's Pharmacy
    /// - East Side Street (حارة الورد, South): Hagg Shalaby's Attar & Osta Fawzy's Makwagi
    /// - Back Shortcut Alley (زقاق الشاورما) connecting the two side streets
    /// - Shuffling Roadblock hooks (Street Wedding Marquee, Floor 4 Movers, Payday 1 EGP Coins).
    /// </summary>
    public static class SandboxBuilder
    {
        public const float StreetHalfLen = 68f;
        public const float RoadZMin = -28f, RoadZMax = -20f;
        public const float NorthWalkZ = -14.4f, SouthWalkZ = -32f;
        public const float WestStreetX = -34f, EastStreetX = 34f;
        public const float SideStreetEndZ = -84f;
        public const float BackAlleyZ = -68f;

        public static void Build()
        {
            var root = new GameObject("ShareaAlMahatta").transform;
            var env = WorldKit.Group(root, "Environment");
            var dyn = WorldKit.Group(root, "Dynamic");
            LevelScaffold.Environment(root, LevelScaffold.Daylight, "Sandbox");

            // ---- 1. Continuous Ground Base Slab (prevents ever falling between buildings!)
            WorldKit.BoxMM(env, "NeighborhoodGround", new Vector3(-86f, -1.0f, -102f), new Vector3(86f, -0.02f, 12f),
                MaterialLibrary.Textured("sidewalk", Pal.H("#CFC4AE"), new Vector2(40, 28)));

            // ---- 1b. 6-Floor Family Building + Walkable Roof
            var refs = ApartmentBuilder.Build(env, false);

            var door = refs.aptDoor.gameObject.AddComponent<EventInteractable>();
            door.id = "apt_door"; door.prompt = "افتح باب الشقة"; door.radius = 2.4f;
            door.focusOffset = new Vector3(0.55f, 1.1f, 0); door.sound = "door";
            if (refs.keys != null) refs.keys.gameObject.SetActive(false);

            var elevTop = refs.elevatorTop.gameObject.AddComponent<EventInteractable>();
            elevTop.id = "elevator_top"; elevTop.prompt = "انزل بالأسانسير"; elevTop.radius = 2.4f;
            elevTop.focusOffset = Vector3.zero; elevTop.sound = "ding";

            var elevGround = refs.elevatorGround.gameObject.AddComponent<EventInteractable>();
            elevGround.id = "elevator_ground"; elevGround.prompt = "اطلع الشقة بالأسانسير"; elevGround.radius = 2.4f;
            elevGround.focusOffset = Vector3.zero; elevGround.sound = "ding";

            // Roof access door on 6th floor hallway + Return hatch on Roof
            var roofUp = WorldKit.Group(dyn, "RoofAccessUp");
            roofUp.position = new Vector3(-8.4f, ApartmentBuilder.TopY + 1.1f, -1.5f);
            WorldKit.Box(roofUp, "HatchSign", Vector3.zero, new Vector3(0.12f, 2.0f, 1.0f), MaterialLibrary.Get(Pal.H("#5D4037")), false);
            WorldKit.Sign(roofUp, "سلم السطح ↑", new Vector3(0.1f, 0.7f, 0), Quaternion.Euler(0, 90, 0), 1.2f, 0.35f, Pal.H("#1D4E89"), Color.white, 0.02f);
            var roofUpI = roofUp.gameObject.AddComponent<EventInteractable>();
            roofUpI.id = "go_roof"; roofUpI.prompt = "اطلع السطح (الزيبلاين)"; roofUpI.radius = 2.4f; roofUpI.sound = "door";

            float roofY = ApartmentBuilder.TopFloor * ApartmentBuilder.H + ApartmentBuilder.H + 0.35f;
            var roofDown = WorldKit.Group(dyn, "RoofAccessDown");
            roofDown.position = new Vector3(-7.8f, roofY + 0.5f, -1.5f);
            WorldKit.Box(roofDown, "HatchBox", Vector3.zero, new Vector3(1.2f, 1.0f, 1.2f), MaterialLibrary.Get(Pal.H("#6D4C41")), true);
            var roofDownI = roofDown.gameObject.AddComponent<EventInteractable>();
            roofDownI.id = "leave_roof"; roofDownI.prompt = "انزل للدور السادس"; roofDownI.radius = 2.4f; roofDownI.sound = "door";

            // Shortcut 1: Rooftop Clothesline Zipline (Roof -> West Side Street near Bakery!)
            var zipStart = WorldKit.Group(dyn, "ZiplineStart");
            zipStart.position = new Vector3(-6f, roofY + 1.1f, -15.6f);
            WorldKit.Cyl(zipStart, "Post", new Vector3(0, -0.5f, 0), 0.14f, 1.8f, MaterialLibrary.Get(Pal.H("#455A64")), true);
            WorldKit.Sign(zipStart, "حبل الغسيل (اختصار!)", new Vector3(0, 0.8f, 0), Quaternion.Euler(0, 180, 0), 1.8f, 0.4f, UIKit.Gold, UIKit.Dark, 0.03f);
            var zipI = zipStart.gameObject.AddComponent<EventInteractable>();
            zipI.id = "use_zipline"; zipI.prompt = "اتزحلق على حبل الغسيل!"; zipI.radius = 2.6f; zipI.sound = "whoosh";
            // Visual rope wire stretching diagonally toward West Side Street
            Vector3 zipA = zipStart.position + Vector3.up * 0.3f;
            Vector3 zipB = new Vector3(-28f, 2.5f, -31f);
            Vector3 zipMid = (zipA + zipB) * 0.5f;
            var wire = WorldKit.Box(env, "ZiplineWire", zipMid, new Vector3(0.06f, 0.06f, Vector3.Distance(zipA, zipB)), MaterialLibrary.Get(Pal.H("#ECEFF1")), false, Quaternion.LookRotation(zipB - zipA));
            wire.name = "ZiplineWire";

            // Shortcut 2: Balcony Basket Lift (السبت — Street directly up to 6th Floor Balcony!)
            var basketLift = WorldKit.Group(dyn, "BalconyBasketLift");
            basketLift.position = new Vector3(-5f, 0.45f, -16.2f);
            WorldKit.Cyl(basketLift, "Basket", Vector3.zero, 0.9f, 0.65f, MaterialLibrary.Get(Pal.H("#C89B54"), 0.25f), true);
            WorldKit.Cyl(basketLift, "Rope", new Vector3(0, ApartmentBuilder.TopY * 0.5f, 0), 0.05f, ApartmentBuilder.TopY, MaterialLibrary.Get(Pal.H("#D7CCC8")), false);
            var basketI = basketLift.gameObject.AddComponent<EventInteractable>();
            basketI.id = "use_balcony_basket"; basketI.prompt = "اطلع بالسبت للدور السادس!"; basketI.radius = 2.5f; basketI.sound = "whoosh";

            // ---- 2. Multi-Street Roads & Sidewalks
            // Main Street (East-West)
            StreetKit.RoadX(env, -StreetHalfLen, StreetHalfLen, RoadZMin, RoadZMax);
            StreetKit.Sidewalk(env, new Vector3(-StreetHalfLen, 0, RoadZMax), new Vector3(StreetHalfLen, 0, NorthWalkZ));
            // South Sidewalk of Main Street split into 3 segments by West & East side streets
            StreetKit.Sidewalk(env, new Vector3(-StreetHalfLen, 0, SouthWalkZ), new Vector3(WestStreetX - 4f, 0, RoadZMin));
            StreetKit.Sidewalk(env, new Vector3(WestStreetX + 4f, 0, SouthWalkZ), new Vector3(EastStreetX - 4f, 0, RoadZMin));
            StreetKit.Sidewalk(env, new Vector3(EastStreetX + 4f, 0, SouthWalkZ), new Vector3(StreetHalfLen, 0, RoadZMin));

            // West Side Street (حارة الياسمين, North-South at x = -34)
            StreetKit.RoadZ(env, WestStreetX - 4f, WestStreetX + 4f, SideStreetEndZ, RoadZMin);
            StreetKit.Sidewalk(env, new Vector3(WestStreetX - 8f, 0, SideStreetEndZ), new Vector3(WestStreetX - 4f, 0, SouthWalkZ));
            StreetKit.Sidewalk(env, new Vector3(WestStreetX + 4f, 0, SideStreetEndZ), new Vector3(WestStreetX + 8f, 0, BackAlleyZ - 3f));
            StreetKit.Sidewalk(env, new Vector3(WestStreetX + 4f, 0, BackAlleyZ + 3f), new Vector3(WestStreetX + 8f, 0, SouthWalkZ));

            // East Side Street (حارة الورد, North-South at x = +34)
            StreetKit.RoadZ(env, EastStreetX - 4f, EastStreetX + 4f, SideStreetEndZ, RoadZMin);
            StreetKit.Sidewalk(env, new Vector3(EastStreetX + 4f, 0, SideStreetEndZ), new Vector3(EastStreetX + 8f, 0, SouthWalkZ));
            StreetKit.Sidewalk(env, new Vector3(EastStreetX - 8f, 0, SideStreetEndZ), new Vector3(EastStreetX - 4f, 0, BackAlleyZ - 3f));
            StreetKit.Sidewalk(env, new Vector3(EastStreetX - 8f, 0, BackAlleyZ + 3f), new Vector3(EastStreetX - 4f, 0, SouthWalkZ));

            // Back Shortcut Alley (زقاق الشاورما — pedestrian shortcut connecting West & East side streets)
            StreetKit.Sidewalk(env, new Vector3(WestStreetX + 4f, 0, BackAlleyZ - 3f), new Vector3(EastStreetX - 4f, 0, BackAlleyZ + 3f));

            // Crosswalks
            StreetKit.Crosswalk(env, new Vector3(0, 0, -24f), false);
            StreetKit.Crosswalk(env, new Vector3(WestStreetX, 0, -30.5f), true);
            StreetKit.Crosswalk(env, new Vector3(EastStreetX, 0, -30.5f), true);

            // Perimeter Ends & Bounds
            BuildingKit.Building(env, "EndWest", new Vector3(-StreetHalfLen - 0.5f, 0, -24f), 90, 22, 5, 8, 901, null, false);
            BuildingKit.Building(env, "EndEast", new Vector3(StreetHalfLen + 0.5f, 0, -24f), -90, 22, 5, 8, 902, null, false);
            BuildingKit.Building(env, "EndSouthW", new Vector3(WestStreetX, 0, SideStreetEndZ - 0.5f), 0, 18, 4, 8, 903, null, false);
            BuildingKit.Building(env, "EndSouthE", new Vector3(EastStreetX, 0, SideStreetEndZ - 0.5f), 0, 18, 4, 8, 904, null, false);
            WorldKit.Blocker(env, "BoundW", new Vector3(-StreetHalfLen, 3, -24f), new Vector3(1, 6, 30));
            WorldKit.Blocker(env, "BoundE", new Vector3(StreetHalfLen, 3, -24f), new Vector3(1, 6, 30));
            WorldKit.Blocker(env, "BoundSW", new Vector3(WestStreetX, 3, SideStreetEndZ), new Vector3(18, 6, 1));
            WorldKit.Blocker(env, "BoundSE", new Vector3(EastStreetX, 3, SideStreetEndZ), new Vector3(18, 6, 1));
            BuildingKit.Minaret(env, new Vector3(-56, 0, -64), 34f);
            BuildingKit.Minaret(env, new Vector3(58, 0, -60), 30f);

            // ---- 3. Main Street Storefronts (North & South — edge-to-edge with ZERO gaps!)
            // North side (z = -14.4, Home Building spans x[-9.4 .. +9.4])
            BuildingKit.Building(env, "NorthW_End", new Vector3(-61f, 0, NorthWalkZ), 180, 14, 4, 10, 203, null);
            BuildingKit.Building(env, "NorthW2", new Vector3(-44f, 0, NorthWalkZ), 180, 20, 5, 10, 202,
                new BuildingKit.ShopSpec { sign = "شاورما الشام", signColor = Pal.H("#E65100"), awning = Pal.H("#FFCA28") });
            BuildingKit.Building(env, "NorthW_Gap", new Vector3(-31.5f, 0, NorthWalkZ), 180, 5, 4, 10, 207, null, false);
            BuildingKit.Building(env, "Shop_Koshary", new Vector3(-22f, 0, NorthWalkZ), 180, 14, 4, 10, 201,
                new BuildingKit.ShopSpec { sign = "كشري المعلم سيد", signColor = Pal.H("#D84315"), awning = Pal.H("#FFB300"), subSign = "دقة وشطة" });
            BuildingKit.Building(env, "NorthW_HomeFill", new Vector3(-12.2f, 0, NorthWalkZ), 180, 5.6f, 4, 10, 208, null, false);

            BuildingKit.Building(env, "NorthE_HomeFill", new Vector3(12.2f, 0, NorthWalkZ), 180, 5.6f, 4, 10, 209, null, false);
            BuildingKit.Building(env, "Shop_Ahwa", new Vector3(22f, 0, NorthWalkZ), 180, 14, 4, 10, 204,
                new BuildingKit.ShopSpec { sign = "قهوة السعادة البلدي", signColor = Pal.H("#4E342E"), awning = Pal.H("#2E7D32"), subSign = "ماتش اليوم" });
            StreetKit.Cafe(env, new Vector3(22f, 0.15f, -16.6f), 180);
            BuildingKit.Building(env, "NorthE_Gap", new Vector3(33f, 0, NorthWalkZ), 180, 8, 4, 10, 210, null, false);
            BuildingKit.Building(env, "NorthE2", new Vector3(46f, 0, NorthWalkZ), 180, 18, 4, 10, 205, null);
            StreetKit.Kiosk(env, new Vector3(46f, 0.15f, -16.4f), 180, "كشك عم مجدي");
            // Completely normal red Coca-Cola soda fridge beside the Koshk (zero spoilers — opens via cutscene!)
            var fridge = WorldKit.Group(dyn, "KoshkFridge");
            fridge.position = new Vector3(49.2f, 0.15f, -16.2f);
            WorldKit.Box(fridge, "Body", new Vector3(0, 1.0f, 0), new Vector3(1.05f, 2.0f, 0.85f), MaterialLibrary.Get(Pal.H("#C62828"), 0.65f), true);
            WorldKit.Box(fridge, "GlassDoor", new Vector3(0, 0.95f, -0.44f), new Vector3(0.86f, 1.45f, 0.04f), MaterialLibrary.Get(Pal.Glass, 0.9f), false);
            WorldKit.Box(fridge, "SodaBanner", new Vector3(0, 1.82f, -0.44f), new Vector3(0.95f, 0.28f, 0.04f), MaterialLibrary.Get(Pal.H("#FFFFFF"), 0.4f), false);
            WorldKit.Box(fridge, "Handle", new Vector3(0.36f, 1.0f, -0.49f), new Vector3(0.05f, 0.35f, 0.05f), MaterialLibrary.Get(Pal.H("#E0E0E0"), 0.8f), false);
            var fridgeI = fridge.gameObject.AddComponent<EventInteractable>();
            fridgeI.id = "ask_fridge_alex"; fridgeI.prompt = "تلاجة عم مجدي"; fridgeI.radius = 2.6f; fridgeI.focusOffset = new Vector3(0, 1.1f, 0); fridgeI.sound = "door";
            BuildingKit.Building(env, "NorthE_End", new Vector3(61.5f, 0, NorthWalkZ), 180, 13, 5, 10, 206, null);

            // South side of Main Street (z = -32, flush across center block x[-26..+26] and outer wings)
            BuildingKit.Building(env, "MainSouthW_Fill", new Vector3(-17.5f, 0, SouthWalkZ), 0, 17, 4, 10, 312, null);
            BuildingKit.Building(env, "Shop_Grocery", new Vector3(0f, 0, SouthWalkZ), 0, 18, 5, 10, 303,
                new BuildingKit.ShopSpec { sign = "سوبر ماركت الحاج مرزوق", signColor = Pal.H("#1565C0"), awning = Pal.H("#F9A825"), subSign = "بقالة" });
            BuildingKit.Building(env, "MainSouthE_Fill", new Vector3(17.5f, 0, SouthWalkZ), 0, 17, 4, 10, 313, null);
            BuildingKit.Building(env, "MainSouthW", new Vector3(-55f, 0, SouthWalkZ), 0, 26, 4, 10, 306, null);
            BuildingKit.Building(env, "MainSouthE", new Vector3(55f, 0, SouthWalkZ), 0, 26, 4, 10, 307, null);

            // ---- 4. West Side Street Storefronts (حارة الياسمين — flush edge-to-edge!)
            BuildingKit.Building(env, "WestFillN", new Vector3(WestStreetX - 8f, 0, -36f), 90, 8, 4, 10, 314, null, false);
            BuildingKit.Building(env, "Shop_Bakery", new Vector3(WestStreetX - 8f, 0, -48f), 90, 16, 4, 10, 302,
                new BuildingKit.ShopSpec { sign = "فرن العيش البلدي", signColor = Pal.H("#8D4A1E"), awning = Pal.H("#C62828"), subSign = "عيش سخن" });
            BuildingKit.Building(env, "WestFillS", new Vector3(WestStreetX - 8f, 0, -70f), 90, 28, 5, 10, 310, null);
            BuildingKit.Building(env, "WestInnerN", new Vector3(WestStreetX + 8f, 0, -38f), -90, 12, 4, 10, 315, null, false);
            BuildingKit.Building(env, "Shop_Pharmacy", new Vector3(WestStreetX + 8f, 0, -52f), -90, 16, 4, 10, 301,
                new BuildingKit.ShopSpec { sign = "صيدلية د. مينا", signColor = Pal.H("#2E7D32"), awning = Pal.H("#FFFFFF"), subSign = "24 ساعة" });
            BuildingKit.Building(env, "WestInnerS", new Vector3(WestStreetX + 8f, 0, -77.5f), -90, 13, 4, 10, 316, null, false);

            // ---- 5. East Side Street Storefronts (حارة الورد — flush edge-to-edge!)
            BuildingKit.Building(env, "EastFillN", new Vector3(EastStreetX + 8f, 0, -36f), -90, 8, 4, 10, 317, null, false);
            BuildingKit.Building(env, "Shop_Attar", new Vector3(EastStreetX + 8f, 0, -48f), -90, 16, 4, 10, 304,
                new BuildingKit.ShopSpec { sign = "عطارة الحاج شلبي", signColor = Pal.H("#6A1B9A"), awning = Pal.H("#FFB300"), subSign = "تحويجة الشاي" });
            BuildingKit.Building(env, "EastFillS", new Vector3(EastStreetX + 8f, 0, -70f), -90, 28, 5, 10, 311, null);
            BuildingKit.Building(env, "EastInnerN", new Vector3(EastStreetX - 8f, 0, -38f), 90, 12, 4, 10, 318, null, false);
            BuildingKit.Building(env, "Shop_Makwagi", new Vector3(EastStreetX - 8f, 0, -52f), 90, 16, 4, 10, 305,
                new BuildingKit.ShopSpec { sign = "مكوجي الأسطى فوزي", signColor = Pal.H("#00695C"), awning = Pal.H("#90CAF9"), subSign = "مكوة رجل" });
            BuildingKit.Building(env, "EastInnerS", new Vector3(EastStreetX - 8f, 0, -77.5f), 90, 13, 4, 10, 319, null, false);

            // Street signs
            WorldKit.Sign(env, "شارع المحطة", new Vector3(-11f, 3.4f, NorthWalkZ - 0.2f), Quaternion.Euler(0, 180, 0), 2.4f, 0.6f, Pal.H("#1D4E89"), Color.white, 0.05f);
            WorldKit.Sign(env, "حارة الياسمين ↓ (الفرن)", new Vector3(WestStreetX - 6f, 3.2f, SouthWalkZ + 0.3f), Quaternion.identity, 2.8f, 0.55f, Pal.H("#8D4A1E"), Color.white, 0.04f);
            WorldKit.Sign(env, "حارة الورد ↓ (العطار والمكوجي)", new Vector3(EastStreetX + 6f, 3.2f, SouthWalkZ + 0.3f), Quaternion.identity, 3.2f, 0.55f, Pal.H("#6A1B9A"), Color.white, 0.04f);
            WorldKit.Sign(env, "زقاق الاختصار →", new Vector3(WestStreetX + 6f, 2.6f, BackAlleyZ + 2.5f), Quaternion.Euler(0, -90, 0), 2.2f, 0.45f, UIKit.Gold, UIKit.Dark, 0.03f);
            StreetKit.VendorCart(env, new Vector3(-13f, 0.15f, -16.5f), 180, Pal.H("#F9A825"), "فول عم فرج", Pal.H("#8D6E3C"));

            // ---- 6. Dynamic Roadblocks (toggled per run by Day Modifiers / Shuffler!)
            // A) Street Wedding Marquee (فرح شعبي — blocks center of Main Street when rolled!)
            var wedding = WorldKit.Group(dyn, "Roadblock_Wedding");
            wedding.position = new Vector3(0f, 0f, -24f);
            var tentCol = MaterialLibrary.Get(Pal.H("#C62828"), 0.25f);
            var goldCol = MaterialLibrary.Emissive(Pal.H("#FFD54F"), 1.6f);
            WorldKit.Box(wedding, "Canopy", new Vector3(0, 3.8f, 0), new Vector3(14f, 0.25f, 7.6f), tentCol, false);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    WorldKit.Cyl(wedding, "Pole", new Vector3(sx * 6.5f, 1.9f, sz * 3.4f), 0.18f, 3.8f, goldCol, true);
            WorldKit.Box(wedding, "Stage", new Vector3(0, 0.6f, 0), new Vector3(11f, 1.2f, 6.4f), MaterialLibrary.Get(Pal.H("#4A148C")), true);
            WorldKit.Sign(wedding, "ألف مبروك — فرح شعبي!", new Vector3(0, 3.1f, 3.9f), Quaternion.identity, 5.5f, 0.9f, Pal.H("#E91E63"), Pal.H("#FFF59D"), 0.06f);
            WorldKit.Sign(wedding, "ألف مبروك — فرح شعبي!", new Vector3(0, 3.1f, -3.9f), Quaternion.Euler(0, 180, 0), 5.5f, 0.9f, Pal.H("#E91E63"), Pal.H("#FFF59D"), 0.06f);
            wedding.gameObject.SetActive(false);

            // B) Floor 4 Movers' Box Barricade (50% shuffle chance per run!)
            float fy4 = 4 * ApartmentBuilder.H;
            var movers = WorldKit.Group(dyn, "Roadblock_Movers");
            var carton = MaterialLibrary.Get(Pal.H("#B98A55"), 0.2f);
            for (int i = 0; i < 5; i++)
                WorldKit.Box(movers, "Carton" + i, new Vector3((i % 2) * 0.1f, fy4 + 0.35f, -2.2f + i * 0.9f), new Vector3(0.8f, 0.7f, 0.8f), carton, true);
            movers.gameObject.SetActive(false);

            // ---- 7. Interactive Shop Counters & NPCs
            var mom = LevelScaffold.NPC(dyn, "Mom", CharacterBuilder.MomStyle, "ماما", refs.momSpot.position, -90f, "mom", null,
                new[] { "يلا انزل هات العيش وتعالى بسرعة! معاك 200 جنيه!", "إنت لسه واقف هنا؟!" }, true);
            var bawab = LevelScaffold.NPC(dyn, "Bawab", CharacterBuilder.BawabStyle, "عم عبده البواب", refs.bawabSpot.position, 60f, "bawab", null,
                new[] { "صباح الفل يا نجم! الشارع النهارده مولع!", "لو الأسانسير فاصل، عندك السبت بره العمارة!" });

            // Bakery on West Side Street
            var baker = LevelScaffold.NPC(dyn, "Baker", () => new CharacterStyle { skin = Pal.Skins[0], shirt = Pal.H("#FFFFFF"), pants = Pal.H("#5D4037"), outfit = Outfit.Apron, hairStyle = HairStyle.Taqiyah, mustache = true, belly = 1.25f }, "الأسطى رجب", new Vector3(WestStreetX - 7.0f, 0.15f, -48f), 90, "baker", null, null, false, NPCMode.Idle, false);
            var bakery = MakeShop(dyn, "bakery", new Vector3(WestStreetX - 5.6f, 1.1f, -48f), "فرن العيش البلدي", "الأسطى رجب",
                new List<string> { "bread_baladi", "bread_fino" }, "العيش البلدي سخن! الرغيف بـ 2 جنيه.", baker, refuses200: true, chiclets: false);

            // Grocery on Main Street
            var grocer = LevelScaffold.NPC(dyn, "Cashier", CharacterBuilder.ShopkeeperStyle, "الحاج مرزوق", new Vector3(0f, 0.15f, -31.0f), 0, "grocer", null, null, false, NPCMode.Idle, false);
            var grocery = MakeShop(dyn, "grocery", new Vector3(0f, 1.1f, -29.8f), "سوبر ماركت الحاج مرزوق", "الحاج مرزوق",
                new List<string> { "cheese", "pasta", "sugar", "salt", "milk_blue", "milk_red", "tea_falaha" }, "اتفضل يا كابتن! معاك فكة ولا هاديك لبان؟", grocer, refuses200: false, chiclets: true);

            // Pharmacy on West Side Street
            var pharmNpc = LevelScaffold.NPC(dyn, "Pharmacist", () => new CharacterStyle { skin = Pal.Skins[3], shirt = Pal.H("#00897B"), outfit = Outfit.Coat, hairStyle = HairStyle.Short, glasses = true }, "د. مينا", new Vector3(WestStreetX + 7.0f, 0.15f, -52f), -90, "dr_mina", null, null, false, NPCMode.Idle, false);
            MakeShop(dyn, "pharmacy", new Vector3(WestStreetX + 5.6f, 1.1f, -52f), "صيدلية د. مينا", "د. مينا",
                new List<string> { "medicine" }, "ألف سلامة! خد بالك من الضغط، الدوا جاهز.", pharmNpc, refuses200: false, chiclets: true);

            // Attar on East Side Street
            var attarNpc = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#4A148C"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Taqiyah, beard = true }, "الحاج شلبي", new Vector3(EastStreetX + 7.0f, 0.15f, -48f), -90, "attar", null, null, false, NPCMode.Idle, false);
            MakeShop(dyn, "attar", new Vector3(EastStreetX + 5.6f, 1.1f, -48f), "عطارة الحاج شلبي", "الحاج شلبي",
                new List<string> { "ghee", "tea_falaha", "rice" }, "تحويجة الشاي السرية والسمنة البلدي هنا!", attarNpc, refuses200: false, chiclets: true);

            // Makwagi on East Side Street
            var makwagiNpc = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[1], shirt = Pal.H("#BDBDBD"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Short, mustache = true }, "الأسطى فوزي", new Vector3(EastStreetX - 7.0f, 0.15f, -52f), 90, "makwagi", null, null, false, NPCMode.Idle, false);
            MakeShop(dyn, "makwagi", new Vector3(EastStreetX - 5.6f, 1.1f, -52f), "مكوجي الأسطى فوزي", "الأسطى فوزي",
                new List<string> { "shirt" }, "قميص أبوك جاهز ومكوي بالبخار!", makwagiNpc, refuses200: false, chiclets: false);

            // Koshary on Main Street
            var kosharyNpc = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#D84315"), outfit = Outfit.Apron, hairStyle = HairStyle.Bald, mustache = true, belly = 1.25f }, "المعلم سيد كشري", new Vector3(-22f, 0.15f, -15.6f), 180, "koshary_man", null, null, false, NPCMode.Idle, false);
            MakeShop(dyn, "koshary", new Vector3(-22f, 1.1f, -17.2f), "كشري المعلم سيد", "المعلم سيد",
                new List<string> { "foul", "juice" }, "ارمي! عندي فكة للـ 200 جنيه عشانك يا نجم!", kosharyNpc, refuses200: false, chiclets: false);

            // Koshk on Main Street (3am Magdy)
            var koshkNpc = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[1], shirt = Pal.H("#455A64"), hairStyle = HairStyle.Bald, mustache = true, glasses = true }, "عم مجدي", new Vector3(46f, 0.15f, -15.6f), 180, "koshk_man", null, null, false, NPCMode.Idle, false);
            MakeShop(dyn, "koshk", new Vector3(46f, 1.1f, -17.4f), "كشك عم مجدي", "عم مجدي",
                new List<string> { "juice", "chips", "card_10", "card_5" }, "أي خدمة يا بطل؟ عصير ساقع من التلاجة اللي جنبي!", koshkNpc, refuses200: false, chiclets: false);

            // Ahwa Fakka helper
            var ahwaNpc = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[0], shirt = Pal.H("#3E2723"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Cap, mustache = true }, "صبي القهوة", new Vector3(20f, 0.15f, -17.2f), 180, "fakka_ahwa", null, null, false, NPCMode.Idle, false);
            var fakkaI = ahwaNpc.gameObject.AddComponent<EventInteractable>();
            fakkaI.id = "break_200_ahwa"; fakkaI.prompt = "فك الـ 200 جنيه في القهوة"; fakkaI.radius = 2.6f; fakkaI.focusOffset = new Vector3(0, 1.2f, 0); fakkaI.sound = "coin";

            // ---- 7b. Quest 12 Boss: Houda the Street Sayes (حودة السايس) guarding زقاق الاختصار
            var houdaNpc = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#CDDC39"), pants = Pal.H("#263238"), hairStyle = HairStyle.Cap, glasses = true, mustache = true }, "حودة السايس", new Vector3(WestStreetX + 5.6f, 0.15f, BackAlleyZ), -90, "houda_sayes", null, null, false, NPCMode.Idle, false);
            var houdaI = houdaNpc.gameObject.AddComponent<EventInteractable>();
            houdaI.id = "challenge_houda"; houdaI.prompt = "عدّي من حودة السايس!"; houdaI.radius = 2.8f; houdaI.focusOffset = new Vector3(0, 1.2f, 0);

            // ---- 7c. Out-of-Bounds 3D Setpiece: Alexandria Corniche (Quest 5 — zero scene load!)
            Vector3 alexOrigin = new Vector3(900f, 0f, 0f);
            var alexArena = WorldKit.Group(dyn, "Setpiece_Alexandria");
            var seaMat = MaterialLibrary.Get(Pal.H("#0288D1"), 0.8f);
            var sandMat = MaterialLibrary.Get(Pal.H("#F0E0B0"), 0.2f);
            var tramMat = MaterialLibrary.Get(Pal.H("#FBC02D"), 0.55f);
            WorldKit.BoxMM(alexArena, "CornicheTrack", alexOrigin + new Vector3(-6f, -0.3f, -20f), alexOrigin + new Vector3(6f, 0f, 760f), sandMat);
            WorldKit.BoxMM(alexArena, "MediterraneanSea", alexOrigin + new Vector3(-80f, -0.6f, -20f), alexOrigin + new Vector3(-6f, -0.1f, 760f), seaMat, false);
            WorldKit.BoxMM(alexArena, "TramRailL", alexOrigin + new Vector3(-3.6f, 0.01f, -20f), alexOrigin + new Vector3(-2.8f, 0.05f, 760f), MaterialLibrary.Get(Pal.H("#546E7A")), false);
            WorldKit.BoxMM(alexArena, "TramRailR", alexOrigin + new Vector3(2.8f, 0.01f, -20f), alexOrigin + new Vector3(3.6f, 0.05f, 760f), MaterialLibrary.Get(Pal.H("#546E7A")), false);
            for (int t = 0; t < 10; t++)
                WorldKit.Box(alexArena, "YellowTram_" + t, alexOrigin + new Vector3(9.5f, 1.8f, t * 72f), new Vector3(3.2f, 3.6f, 16f), tramMat, false);
            var alexRunner = alexArena.gameObject.AddComponent<AlexandriaRunner>();
            alexRunner.arenaRoot = alexArena.gameObject;
            alexArena.gameObject.SetActive(false);

            // ---- 8. Little Brother Mido (Rollerblades Chaser)
            var midoGo = CharacterBuilder.Build("Mido", CharacterBuilder.KidStyle());
            midoGo.transform.SetParent(dyn, false);
            midoGo.transform.position = new Vector3(0f, 0.15f, -16f);
            var mido = midoGo.AddComponent<MidoChaser>();
            mido.rig = midoGo.GetComponent<CharacterRig>();
            midoGo.SetActive(false);

            // ---- 9. Street Life & Traffic
            for (int i = 0; i < 12; i++)
            {
                float x = -54f + i * 10f;
                float z = i % 2 == 0 ? -17.5f : -30.0f;
                StreetKit.Pedestrian(dyn, new Vector3(x, 0.15f, z), 1200 + i, NPCMode.Wander, 4f);
            }
            for (int i = 0; i < 4; i++)
            {
                StreetKit.Pedestrian(dyn, new Vector3(WestStreetX - 5.8f, 0.15f, -38f - i * 10f), 1300 + i, NPCMode.Wander, 3f);
                StreetKit.Pedestrian(dyn, new Vector3(EastStreetX + 5.8f, 0.15f, -38f - i * 10f), 1400 + i, NPCMode.Wander, 3f);
            }
            StreetKit.Vehicle(dyn, 0, new Vector3(-StreetHalfLen + 2, 0, -25.8f), new Vector3(StreetHalfLen - 2, 0, -25.8f), 8.2f, 0.05f, 301);
            StreetKit.Vehicle(dyn, 2, new Vector3(-StreetHalfLen + 2, 0, -25.8f), new Vector3(StreetHalfLen - 2, 0, -25.8f), 7.4f, 0.52f, 302);
            StreetKit.Vehicle(dyn, 1, new Vector3(StreetHalfLen - 2, 0, -22.2f), new Vector3(-StreetHalfLen + 2, 0, -22.2f), 8.6f, 0.25f, 303);
            StreetKit.Vehicle(dyn, 4, new Vector3(StreetHalfLen - 2, 0, -22.2f), new Vector3(-StreetHalfLen + 2, 0, -22.2f), 6.8f, 0.78f, 304);

            // ---- 10. Triggers
            WorldKit.AddTrigger<TriggerZone>(dyn, "T_street", new Vector3(0, 1.5f, -17.5f), new Vector3(30f, 3f, 4f)).id = "reached_street";
            var aptRet = WorldKit.AddTrigger<TriggerZone>(dyn, "T_apt_finish", new Vector3(-3f, ApartmentBuilder.TopY + 1f, -8.5f), new Vector3(14f, 2.5f, 9f));
            aptRet.id = "return_apartment"; aptRet.oneShot = false;

            // ---- 11. Player, Camera, LevelManager + SandboxDirector
            Vector3 spawn = refs.spawnApartment;
            float yaw = 90f;
            var player = LevelScaffold.Player(dyn, spawn, yaw);
            LevelScaffold.CameraRig(root, player.transform);

            var lm = LevelScaffold.Manager<SandboxDirector>(root, 1, spawn, yaw, false, "amb_street");
            lm.gameObject.AddComponent<AmbientStreetBarks>();
            var dir = (SandboxDirector)lm.director;
            dir.mom = mom;
            dir.bawab = bawab;
            dir.mido = mido;
            dir.doorHinge = refs.aptDoor;
            dir.bakeryTarget = bakery.transform;
            dir.groceryTarget = grocery.transform;
            dir.homeTarget = basketLift;
            dir.weddingRoadblock = wedding.gameObject;
            dir.moversRoadblock = movers.gameObject;
            dir.ziplineStart = zipA;
            dir.ziplineEnd = zipB;
            dir.alexandriaRunner = alexRunner;
            dir.alexandriaOrigin = alexOrigin;
            dir.houdaNpc = houdaNpc.gameObject;
            dir.ahwaNpc = ahwaNpc;
            dir.koshkNpc = koshkNpc;
            dir.kosharyNpc = kosharyNpc;
            dir.grocerNpc = grocer;
            dir.bakerNpc = baker;
        }

        static ShopCounter MakeShop(Transform dyn, string id, Vector3 pos, string name, string seller, List<string> products, string greeting, NPCController npc, bool refuses200, bool chiclets)
        {
            var sc = WorldKit.AddTrigger<ShopCounter>(dyn, "Shop_" + id, pos, new Vector3(0.5f, 0.5f, 0.5f));
            Object.DestroyImmediate(sc.GetComponent<BoxCollider>());
            sc.id = id; sc.shopNameAr = name; sc.sellerName = seller; sc.products = products; sc.greeting = greeting; sc.seller = npc;
            sc.refusesUnbroken200 = refuses200; sc.givesChicletsOn200 = chiclets;
            sc.radius = 2.8f; sc.focusOffset = Vector3.zero;
            return sc;
        }
    }
}
