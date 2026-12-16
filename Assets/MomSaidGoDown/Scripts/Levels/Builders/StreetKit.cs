using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>Roads, sidewalks, building rows, traffic, pedestrians and street furniture.</summary>
    public static class StreetKit
    {
        public static readonly string[] ShopNames =
        {
            "عصير قصب الشفا", "كشري الهنا", "حلاق الأناقة", "محل موبايلات", "عطارة الحاج محمود", "مكتبة النور",
            "ورشة كاوتش", "ملابس أطفال", "أدوات منزلية", "فول وطعمية", "جزارة الأمانة", "مخبز الحلويات", "ستوديو تصوير", "خردوات"
        };
        static readonly Color[] SignColors = { Pal.H("#C62828"), Pal.H("#1565C0"), Pal.H("#2E7D32"), Pal.H("#6A1B9A"), Pal.H("#EF6C00"), Pal.H("#00838F"), Pal.H("#4E342E") };

        public static void RoadZ(Transform p, float x0, float x1, float z0, float z1, bool markings = true)
        {
            WorldKit.BoxMM(p, "Road", new Vector3(x0, -0.3f, z0), new Vector3(x1, 0f, z1), MaterialLibrary.Textured("asphalt", Color.white, new Vector2((x1 - x0) / 4f, (z1 - z0) / 4f)));
            if (!markings) return;
            float cx = (x0 + x1) * 0.5f;
            for (float z = z0 + 2; z < z1 - 2; z += 6)
                WorldKit.Box(p, "Dash", new Vector3(cx, 0.005f, z), new Vector3(0.15f, 0.01f, 2.5f), MaterialLibrary.Get(Pal.H("#E8DFC8"), 0.2f), false);
        }

        public static void RoadX(Transform p, float x0, float x1, float z0, float z1)
        {
            WorldKit.BoxMM(p, "RoadX", new Vector3(x0, -0.3f, z0), new Vector3(x1, 0.001f, z1), MaterialLibrary.Textured("asphalt", Color.white, new Vector2((x1 - x0) / 4f, (z1 - z0) / 4f)));
            float cz = (z0 + z1) * 0.5f;
            for (float x = x0 + 2; x < x1 - 2; x += 6)
                WorldKit.Box(p, "Dash", new Vector3(x, 0.006f, cz), new Vector3(2.5f, 0.01f, 0.15f), MaterialLibrary.Get(Pal.H("#E8DFC8"), 0.2f), false);
        }

        public static void Sidewalk(Transform p, Vector3 min, Vector3 max)
        {
            var size = max - min;
            WorldKit.BoxMM(p, "Sidewalk", new Vector3(min.x, -0.3f, min.z), new Vector3(max.x, 0.15f, max.z), MaterialLibrary.Textured("sidewalk", Color.white, new Vector2(Mathf.Max(1, size.x / 2f), Mathf.Max(1, size.z / 2f))));
        }

        public static void Crosswalk(Transform p, Vector3 center, bool alongZ, float width = 8f)
        {
            var m = MaterialLibrary.Get(Pal.H("#ECE6D6"), 0.2f);
            for (int i = 0; i < 7; i++)
            {
                float o = -width * 0.5f + 0.6f + i * (width - 1.2f) / 6f;
                if (alongZ) WorldKit.Box(p, "Zebra", center + new Vector3(o, 0.006f, 0), new Vector3(0.5f, 0.01f, 3f), m, false);
                else WorldKit.Box(p, "Zebra", center + new Vector3(0, 0.006f, o), new Vector3(3f, 0.01f, 0.5f), m, false);
            }
        }

        /// <summary>
        /// A row of buildings along a line. dir = direction the row extends (world), yaw = building facing.
        /// Returns the list of building centres.
        /// </summary>
        public static List<Vector3> Row(Transform p, Vector3 start, Vector3 dir, float length, float yaw, int seed, Dictionary<float, BuildingKit.ShopSpec> specials = null, float shopChance = 0.5f, int minFloors = 3, int maxFloors = 6)
        {
            var r = new System.Random(seed);
            var centers = new List<Vector3>();
            float t = 0f;
            int i = 0;
            float[] widths = { 9f, 10f, 11f, 12f };
            while (t < length - 4f)
            {
                float w = Mathf.Min(widths[r.Next(widths.Length)], length - t);
                Vector3 c = start + dir * (t + w * 0.5f);
                BuildingKit.ShopSpec spec = null;
                if (specials != null)
                    foreach (var kv in specials)
                        if (kv.Key >= t && kv.Key < t + w) { spec = kv.Value; break; }
                if (spec == null && r.NextDouble() < shopChance)
                    spec = new BuildingKit.ShopSpec { sign = ShopNames[r.Next(ShopNames.Length)], signColor = SignColors[r.Next(SignColors.Length)], awning = WorldKit.Pick(Pal.Clothes, r), open = r.NextDouble() < 0.75 };
                BuildingKit.Building(p, "Building_" + seed + "_" + i, c, yaw, w, r.Next(minFloors, maxFloors + 1), 10f, seed * 100 + i, spec);
                centers.Add(c);
                t += w; i++;
            }
            return centers;
        }

        public static TrafficMover Vehicle(Transform p, int kind, Vector3 from, Vector3 to, float speed, float offset, int seed)
        {
            GameObject v;
            switch (kind)
            {
                case 0: v = LevelScaffold.Spawn("TukTuk_Red", () => PropBuilder.TukTuk("TukTuk_Red", Pal.H("#C62828"))); break;
                case 1: v = LevelScaffold.Spawn("TukTuk_Blue", () => PropBuilder.TukTuk("TukTuk_Blue", Pal.H("#1565C0"))); break;
                case 2: v = LevelScaffold.Spawn("Car_Taxi", () => PropBuilder.Car("Car_Taxi", Pal.H("#F2F2EE"), true)); break;
                case 3: v = LevelScaffold.Spawn("Car_Old", () => PropBuilder.Car("Car_Old", Pal.H("#5D7FA8"), false)); break;
                default: v = LevelScaffold.Spawn("Microbus", () => PropBuilder.Microbus("Microbus")); break;
            }
            v.name = "Vehicle_" + kind + "_" + seed;
            v.transform.SetParent(p, false);
            v.transform.position = from;
            v.transform.rotation = Quaternion.LookRotation((to - from).normalized);
            var rb = v.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            var tm = v.AddComponent<TrafficMover>();
            tm.from = from; tm.to = to; tm.speed = speed; tm.startOffset = offset;
            tm.horn = kind <= 1 ? "honk" : "carhorn";
            tm.length = kind <= 1 ? 1.6f : kind == 4 ? 2.6f : 2.2f;
            tm.hitRadius = kind == 4 ? 1.9f : 1.6f;
            return tm;
        }

        public static void Parked(Transform p, Vector3 pos, float yaw, int seed)
        {
            var colors = new[] { Pal.H("#8D2B2B"), Pal.H("#2F4F6F"), Pal.H("#D8D2C4"), Pal.H("#3F5F3F"), Pal.H("#C9A227") };
            var c = PropBuilder.Car("ParkedCar", colors[seed % colors.Length], seed % 4 == 0);
            c.transform.SetParent(p, false);
            c.transform.position = pos;
            c.transform.rotation = Quaternion.Euler(0, yaw, 0);
        }

        static readonly string[] PedBarks =
        {
            "يا أسطى وسع شوية!", "إنت رايح فين يا ابني؟", "الجو حر النهارده يا ساتر!", "عارف الفرن فين؟ ... لا أنا كمان مش عارف.",
            "سلّم على مامتك!", "الأسعار ولعت يا ناس!", "مش شايف قدامك يا كابتن؟", "صباح الفل!"
        };

        public static NPCController Pedestrian(Transform p, Vector3 pos, int seed, NPCMode mode = NPCMode.Wander, float radius = 3f)
        {
            var r = new System.Random(seed);
            bool female = r.NextDouble() < 0.45;
            var npc = LevelScaffold.NPC(p, null, () => CharacterStyle.Random(r, female), female ? "ست معدّية" : "واحد معدّي", pos, (float)r.NextDouble() * 360f,
                "ped_" + seed, null, new[] { PedBarks[r.Next(PedBarks.Length)], PedBarks[r.Next(PedBarks.Length)] }, false, mode);
            npc.wanderRadius = radius;
            npc.walkSpeed = 1.1f + (float)r.NextDouble() * 0.6f;
            return npc;
        }

        public static NPCController Crosser(Transform p, Vector3 a, Vector3 b, int seed)
        {
            var npc = Pedestrian(p, a, seed, NPCMode.Patrol);
            npc.waypoints = new List<Vector3> { a, b };
            npc.waitAtPoint = 3f + seed % 4;
            npc.pauseNearPlayer = false;
            return npc;
        }

        public static void VendorCart(Transform p, Vector3 pos, float yaw, Color canopy, string sign, Color goods)
        {
            var g = WorldKit.Group(p, "Cart_" + WorldKit.Sanitize(sign));
            g.localPosition = pos; g.localRotation = Quaternion.Euler(0, yaw, 0);
            WorldKit.Box(g, "Bed", new Vector3(0, 0.85f, 0), new Vector3(1.8f, 0.15f, 1.0f), MaterialLibrary.Textured("wood", Pal.H("#9A6A3A"), Vector2.one), true);
            WorldKit.Box(g, "Body", new Vector3(0, 0.55f, 0), new Vector3(1.7f, 0.5f, 0.9f), MaterialLibrary.Get(Pal.H("#2E7D32"), 0.3f), true);
            for (int i = 0; i < 2; i++) WorldKit.Cyl(g, "Wheel", new Vector3(i == 0 ? -0.95f : 0.95f, 0.35f, 0), 0.7f, 0.08f, MaterialLibrary.Get(Pal.H("#3A2A1A")), false, Quaternion.Euler(0, 0, 90));
            for (int i = 0; i < 4; i++) WorldKit.Cyl(g, "Pole", new Vector3(i % 2 == 0 ? -0.8f : 0.8f, 1.6f, i < 2 ? -0.42f : 0.42f), 0.05f, 1.5f, MaterialLibrary.Get(Pal.H("#555555")), false);
            WorldKit.Box(g, "Canopy", new Vector3(0, 2.38f, 0), new Vector3(2.1f, 0.08f, 1.3f), MaterialLibrary.Get(canopy, 0.2f), false);
            for (int i = 0; i < 8; i++)
                WorldKit.Sphere(g, "Goods", new Vector3(-0.7f + (i % 4) * 0.45f, 1.02f, -0.2f + (i / 4) * 0.4f), Vector3.one * 0.3f, MaterialLibrary.Get(goods * (0.9f + (i % 3) * 0.06f), 0.3f));
            WorldKit.Sign(g, sign, new Vector3(0, 2.0f, 0.66f), Quaternion.identity, 1.6f, 0.4f, Pal.Gold, Pal.DarkBrown, 0.03f);
        }

        public static void Kiosk(Transform p, Vector3 pos, float yaw, string sign)
        {
            var g = WorldKit.Group(p, "Kiosk");
            g.localPosition = pos; g.localRotation = Quaternion.Euler(0, yaw, 0);
            WorldKit.Box(g, "Body", new Vector3(0, 1.2f, -0.6f), new Vector3(2.4f, 2.4f, 1.6f), MaterialLibrary.Get(Pal.H("#1565C0"), 0.4f), true);
            WorldKit.Box(g, "Window", new Vector3(0, 1.4f, 0.21f), new Vector3(1.8f, 1.0f, 0.04f), MaterialLibrary.Get(Pal.H("#2A1D15")), false);
            WorldKit.Box(g, "Counter", new Vector3(0, 0.95f, 0.35f), new Vector3(2.0f, 0.08f, 0.4f), MaterialLibrary.Get(Pal.Wood), false);
            WorldKit.Box(g, "Roof", new Vector3(0, 2.45f, -0.4f), new Vector3(2.8f, 0.1f, 2.2f), MaterialLibrary.Get(Pal.H("#C62828"), 0.3f), false);
            var r = new System.Random(sign.Length);
            for (int i = 0; i < 18; i++)
                WorldKit.Box(g, "Snack", new Vector3(-0.8f + (i % 6) * 0.32f, 1.05f + (i / 6) * 0.3f, 0.18f), new Vector3(0.22f, 0.25f, 0.05f), MaterialLibrary.Get(WorldKit.Pick(Pal.Clothes, r), 0.4f), false);
            WorldKit.Box(g, "Fridge", new Vector3(1.6f, 0.75f, 0.1f), new Vector3(0.7f, 1.5f, 0.6f), MaterialLibrary.Get(Pal.H("#D32F2F"), 0.5f), true);
            WorldKit.Box(g, "FridgeGlass", new Vector3(1.6f, 0.85f, 0.41f), new Vector3(0.55f, 1.1f, 0.02f), MaterialLibrary.Emissive(Pal.H("#BFE9FF"), 0.7f), false);
            WorldKit.Sign(g, sign, new Vector3(0, 2.75f, 0.4f), Quaternion.identity, 2.6f, 0.5f, Pal.H("#C62828"), Color.white);
        }

        /// <summary>Donkey cart (عربية كارو) crawling along a lane — a slow moving obstacle.</summary>
        public static TrafficMover DonkeyCart(Transform p, Vector3 from, Vector3 to, float speed, float offset)
        {
            var root = new GameObject("DonkeyCart");
            root.transform.SetParent(p, false);
            root.transform.position = from;
            var donkey = PropBuilder.Dog("Donkey", Pal.H("#8E8A86"));
            donkey.transform.SetParent(root.transform, false);
            donkey.transform.localPosition = new Vector3(0, 0, 1.6f);
            donkey.transform.localScale = new Vector3(1.6f, 1.9f, 1.9f);
            var head = donkey.GetComponent<DogRig>().head;
            WorldKit.Box(head, "LongEarL", new Vector3(-0.07f, 0.24f, -0.02f), new Vector3(0.05f, 0.2f, 0.04f), MaterialLibrary.Get(Pal.H("#6D6A66")), false, Quaternion.Euler(0, 0, 12));
            WorldKit.Box(head, "LongEarR", new Vector3(0.07f, 0.24f, -0.02f), new Vector3(0.05f, 0.2f, 0.04f), MaterialLibrary.Get(Pal.H("#6D6A66")), false, Quaternion.Euler(0, 0, -12));
            var wood = MaterialLibrary.Textured("wood", Pal.H("#9A6A3A"), Vector2.one);
            WorldKit.Box(root.transform, "CartBed", new Vector3(0, 0.75f, -0.6f), new Vector3(1.5f, 0.12f, 2.2f), wood, false);
            WorldKit.Box(root.transform, "CartSideL", new Vector3(-0.72f, 0.95f, -0.6f), new Vector3(0.06f, 0.35f, 2.2f), wood, false);
            WorldKit.Box(root.transform, "CartSideR", new Vector3(0.72f, 0.95f, -0.6f), new Vector3(0.06f, 0.35f, 2.2f), wood, false);
            WorldKit.Box(root.transform, "ShaftL", new Vector3(-0.35f, 0.75f, 0.9f), new Vector3(0.06f, 0.06f, 1.6f), wood, false);
            WorldKit.Box(root.transform, "ShaftR", new Vector3(0.35f, 0.75f, 0.9f), new Vector3(0.06f, 0.06f, 1.6f), wood, false);
            for (int i = 0; i < 2; i++) WorldKit.Cyl(root.transform, "Wheel", new Vector3(i == 0 ? -0.85f : 0.85f, 0.45f, -0.7f), 0.9f, 0.08f, MaterialLibrary.Get(Pal.H("#4E342E")), false, Quaternion.Euler(0, 0, 90));
            var r = new System.Random(77);
            for (int i = 0; i < 9; i++) WorldKit.Sphere(root.transform, "Watermelon", new Vector3(-0.45f + (i % 3) * 0.45f, 1.05f + (i / 3) * 0.05f, -1.3f + (i / 3) * 0.6f), new Vector3(0.42f, 0.36f, 0.5f), MaterialLibrary.Get(Pal.H("#2E7D32"), 0.4f));
            var driver = CharacterBuilder.Build("CartDriver", new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#6D4C41"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Taqiyah, mustache = true });
            driver.transform.SetParent(root.transform, false);
            driver.transform.localPosition = new Vector3(0, 0.2f, 0.1f);
            driver.transform.localScale *= 0.9f;
            var rb = root.AddComponent<Rigidbody>(); rb.isKinematic = true;
            var col = root.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1f, 0.2f); col.size = new Vector3(1.6f, 2f, 4.2f);
            var tm = root.AddComponent<TrafficMover>();
            tm.from = from; tm.to = to; tm.speed = speed; tm.startOffset = offset; tm.horn = "npcvoice"; tm.length = 2.4f; tm.hitRadius = 1.3f;
            return tm;
        }

        /// <summary>
        /// Street dressing along a straight street a-&gt;b: Ramadan bunting + lanterns strung between the
        /// facades, sagging overhead cables, painted kerbs, and pavement clutter.
        /// </summary>
        public static void DressStreet(Transform p, Vector3 a, Vector3 b, float halfRoad, float facade, int seed)
        {
            var g = WorldKit.Group(p, "Dressing_" + seed);
            var r = new System.Random(seed);
            Vector3 d = (b - a); float len = d.magnitude; d /= len;
            Vector3 side = Vector3.Cross(Vector3.up, d);
            var rot = Quaternion.LookRotation(side);
            Color[] flags = { Pal.H("#E53935"), Pal.H("#FDD835"), Pal.H("#1E88E5"), Pal.H("#43A047"), Pal.H("#FB8C00"), Pal.H("#8E24AA") };
            var kerbDark = MaterialLibrary.Get(Pal.H("#2B2B2B"), 0.3f);
            var kerbLight = MaterialLibrary.Get(Pal.H("#E8E4DA"), 0.3f);
            // painted kerbs (black/white blocks)
            for (float t = 1f; t < len - 1f; t += 1.6f)
            {
                var m = ((int)(t / 1.6f)) % 2 == 0 ? kerbDark : kerbLight;
                foreach (float s in new[] { -halfRoad, halfRoad })
                    WorldKit.Box(g, "Kerb", a + d * t + side * s + Vector3.up * 0.08f, new Vector3(0.18f, 0.17f, 1.58f), m, false, Quaternion.LookRotation(d));
            }
            // bunting + lanterns every ~22 m
            for (float t = 10f; t < len - 6f; t += 20f + (float)r.NextDouble() * 6f)
            {
                Vector3 c = a + d * t;
                float h = 6.2f + (float)r.NextDouble() * 1.2f;
                Vector3 l = c - side * facade + Vector3.up * h, rr = c + side * facade + Vector3.up * h;
                Vector3 mid = (l + rr) * 0.5f + Vector3.down * 0.7f;
                foreach (var seg in new[] { (l, mid), (mid, rr) })
                {
                    Vector3 sd = seg.Item2 - seg.Item1;
                    WorldKit.Box(g, "BuntingLine", (seg.Item1 + seg.Item2) * 0.5f, new Vector3(0.02f, 0.02f, sd.magnitude), MaterialLibrary.Get(Pal.H("#EEEEEE")), false, Quaternion.LookRotation(sd));
                    int n = Mathf.FloorToInt(sd.magnitude / 0.55f);
                    for (int i = 1; i < n; i++)
                    {
                        Vector3 fp = seg.Item1 + sd * (i / (float)n) + Vector3.down * 0.16f;
                        WorldKit.Box(g, "Flag", fp, new Vector3(0.3f, 0.3f, 0.01f), MaterialLibrary.Get(flags[r.Next(flags.Length)], 0.1f), false, rot * Quaternion.Euler(0, 90, 45));
                    }
                }
                // fanous (Ramadan lantern)
                WorldKit.Box(g, "LanternWire", mid + Vector3.down * 0.25f, new Vector3(0.02f, 0.5f, 0.02f), MaterialLibrary.Get(Pal.H("#333333")), false);
                WorldKit.Cyl(g, "LanternBody", mid + Vector3.down * 0.7f, 0.42f, 0.55f, MaterialLibrary.Emissive(Pal.H("#FFB300"), 1.6f), false);
                WorldKit.Cyl(g, "LanternCap", mid + Vector3.down * 0.4f, 0.5f, 0.08f, MaterialLibrary.Get(Pal.H("#5D4037"), 0.6f, 0.6f), false);
                WorldKit.Sphere(g, "LanternTop", mid + Vector3.down * 0.33f, new Vector3(0.3f, 0.2f, 0.3f), MaterialLibrary.Get(Pal.H("#5D4037"), 0.6f, 0.6f));
                // a sagging power cable nearby
                Vector3 ca = c + d * 6f - side * facade + Vector3.up * (7.5f + (float)r.NextDouble());
                Vector3 cb = c + d * (9f + (float)r.NextDouble() * 6f) + side * facade + Vector3.up * (7f + (float)r.NextDouble());
                Vector3 cm = (ca + cb) * 0.5f + Vector3.down * 1.1f;
                foreach (var seg in new[] { (ca, cm), (cm, cb) })
                {
                    Vector3 sd = seg.Item2 - seg.Item1;
                    WorldKit.Box(g, "Cable", (seg.Item1 + seg.Item2) * 0.5f, new Vector3(0.03f, 0.03f, sd.magnitude), MaterialLibrary.Get(Pal.H("#1A1A1A")), false, Quaternion.LookRotation(sd));
                }
            }
            // pavement clutter
            for (float t = 4f; t < len - 4f; t += 7f + (float)r.NextDouble() * 9f)
            {
                float sgn = r.NextDouble() < 0.5 ? -1f : 1f;
                Vector3 pos = a + d * t + side * sgn * (facade - 0.9f) + Vector3.up * 0.15f;
                switch (r.Next(5))
                {
                    case 0: // plastic chairs
                        for (int i = 0; i < 2; i++)
                        {
                            var cp = pos + d * (i * 0.7f);
                            var cm2 = MaterialLibrary.Get(i == 0 ? Pal.H("#E53935") : Pal.H("#1E88E5"), 0.5f);
                            WorldKit.Box(g, "ChairSeat", cp + Vector3.up * 0.42f, new Vector3(0.42f, 0.05f, 0.42f), cm2, true);
                            WorldKit.Box(g, "ChairBack", cp + Vector3.up * 0.7f - side * sgn * 0.2f, new Vector3(0.42f, 0.55f, 0.05f), cm2, false, rot);
                        }
                        break;
                    case 1: // stacked crates
                        for (int i = 0; i < 3; i++)
                            WorldKit.Box(g, "Crate", pos + Vector3.up * (0.18f + i * 0.34f), new Vector3(0.6f, 0.33f, 0.45f), MaterialLibrary.Get(i % 2 == 0 ? Pal.H("#F9A825") : Pal.H("#43A047"), 0.3f), true);
                        break;
                    case 2: // trash bags
                        for (int i = 0; i < 3; i++)
                            WorldKit.Sphere(g, "TrashBag", pos + d * (i * 0.35f) + Vector3.up * 0.22f, new Vector3(0.5f, 0.45f, 0.5f), MaterialLibrary.Get(Pal.H("#1C1C1C"), 0.7f));
                        break;
                    case 3: // sabeel water cooler
                        WorldKit.Box(g, "Sabeel", pos + Vector3.up * 0.6f, new Vector3(0.6f, 1.2f, 0.5f), MaterialLibrary.Get(Pal.H("#B0BEC5"), 0.7f, 0.6f), true);
                        WorldKit.Cyl(g, "Cup", pos + Vector3.up * 1.25f + d * 0.15f, 0.08f, 0.1f, MaterialLibrary.Get(Pal.H("#E0E0E0"), 0.8f, 0.8f), false);
                        break;
                    default: // puddle on the road
                        WorldKit.Cyl(g, "Puddle", a + d * t + side * sgn * (halfRoad - 1.2f) + Vector3.up * 0.004f, 1.6f, 0.005f, MaterialLibrary.Get(Pal.H("#3B4A55"), 0.95f), false);
                        break;
                }
            }
        }

        public static void Dressing(Transform p, float zMin, float zMax, float halfRoad, float facade, int seed)
            => DressStreet(p, new Vector3(0, 0, zMin), new Vector3(0, 0, zMax), halfRoad, facade, seed);

        public static void Cafe(Transform p, Vector3 pos, float yaw)
        {
            var g = WorldKit.Group(p, "Ahwa");
            g.localPosition = pos; g.localRotation = Quaternion.Euler(0, yaw, 0);
            var r = new System.Random(7);
            for (int t = 0; t < 3; t++)
            {
                var tp = new Vector3(-2f + t * 2f, 0, 0);
                WorldKit.Cyl(g, "Table", tp + new Vector3(0, 0.6f, 0), 0.7f, 0.05f, MaterialLibrary.Get(Pal.H("#D7CCC8"), 0.5f), false);
                WorldKit.Cyl(g, "TableLeg", tp + new Vector3(0, 0.3f, 0), 0.08f, 0.6f, MaterialLibrary.Get(Pal.H("#5D4037")), true);
                WorldKit.Box(g, "Tawla", tp + new Vector3(0, 0.65f, 0), new Vector3(0.4f, 0.04f, 0.3f), MaterialLibrary.Textured("wood", Pal.H("#8D6E63"), Vector2.one), false);
                for (int c = 0; c < 2; c++)
                    WorldKit.Box(g, "Chair", tp + new Vector3(c == 0 ? -0.6f : 0.6f, 0.25f, 0), new Vector3(0.4f, 0.5f, 0.4f), MaterialLibrary.Get(Pal.H("#7B5E3B")), true);
                WorldKit.Cyl(g, "Shisha", tp + new Vector3(0.3f, 0.35f, 0.4f), 0.18f, 0.7f, MaterialLibrary.Get(Pal.H("#4DB6AC"), 0.8f), false);
                WorldKit.Sphere(g, "ShishaTop", tp + new Vector3(0.3f, 0.78f, 0.4f), Vector3.one * 0.15f, MaterialLibrary.Get(Pal.Gold, 0.7f));
            }
            WorldKit.Sign(g, "قهوة المعلم", new Vector3(0, 2.6f, -1.2f), Quaternion.identity, 2.6f, 0.55f, Pal.H("#004D40"), Pal.Gold);
        }

        public static void Furniture(Transform p, Vector3 from, Vector3 to, int seed, bool trees = true)
        {
            var r = new System.Random(seed);
            Vector3 d = to - from; float len = d.magnitude; d /= len;
            for (float t = 6f; t < len - 4f; t += 14f + (float)r.NextDouble() * 6f)
            {
                var pos = from + d * t;
                if (trees && r.NextDouble() < 0.5) BuildingKit.Tree(p, pos, r);
                else BuildingKit.Lamp(p, pos, Mathf.Atan2(-pos.x, 0) * Mathf.Rad2Deg);
            }
        }
    }
}
