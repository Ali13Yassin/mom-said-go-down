using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// Modular Egyptian residential blocks: plastered facades, wooden shutters, balconies with
    /// solid parapets and laundry, AC units, satellite dishes, water tanks, exposed rebar on the
    /// roof, and ground-floor shops with Arabic signboards.
    /// </summary>
    public static class BuildingKit
    {
        static Material M(Color c, float s = 0.15f) => MaterialLibrary.Get(c, s);

        public class ShopSpec
        {
            public string sign;
            public Color signColor = Pal.Red;
            public Color awning = Pal.H("#2E7D32");
            public bool open = true;
            public string subSign;
        }

        /// <summary>Facade faces local +Z. Origin = ground centre of the facade line.</summary>
        public static Transform Building(Transform parent, string name, Vector3 pos, float yaw, float width, int floors, float depth, int seed, ShopSpec shop = null, bool door = true)
        {
            var r = new System.Random(seed);
            var root = WorldKit.Group(parent, name);
            root.localPosition = pos;
            root.localRotation = Quaternion.Euler(0, yaw, 0);
            Color wall = WorldKit.Vary(WorldKit.Pick(Pal.Facades, r), r, 0.05f);
            Color trim = Color.Lerp(wall, Color.white, 0.35f);
            float groundH = 3.6f, floorH = 3.0f;
            float height = groundH + floors * floorH;
            var wallM = MaterialLibrary.Textured("plaster", wall, new Vector2(width / 3f, height / 3f));
            WorldKit.Box(root, "Block", new Vector3(0, height * 0.5f, -depth * 0.5f), new Vector3(width, height, depth), wallM, true);
            // ground floor band (darker, stone-like)
            WorldKit.Box(root, "Base", new Vector3(0, groundH * 0.5f, 0.03f), new Vector3(width + 0.02f, groundH, 0.08f), M(Color.Lerp(wall, Pal.Brown, 0.25f)), false);
            // cornices
            for (int f = 0; f <= floors; f++)
            {
                float y = groundH + f * floorH;
                WorldKit.Box(root, "Cornice", new Vector3(0, y, 0.08f), new Vector3(width + 0.2f, 0.16f, 0.2f), M(trim), false);
            }
            // parapet
            WorldKit.Box(root, "Parapet", new Vector3(0, height + 0.45f, -0.08f), new Vector3(width, 0.9f, 0.16f), wallM, false);

            int cols = Mathf.Max(1, Mathf.FloorToInt(width / 2.7f));
            float spacing = width / cols;
            Color shutter = WorldKit.Pick(new[] { Pal.H("#2E6B4F"), Pal.H("#7A4A2A"), Pal.H("#3C6E8F"), Pal.H("#5A3A22") }, r);
            for (int f = 0; f < floors; f++)
            {
                float baseY = groundH + f * floorH;
                for (int c = 0; c < cols; c++)
                {
                    float x = -width * 0.5f + spacing * (c + 0.5f);
                    bool balcony = r.NextDouble() < 0.35;
                    Window(root, new Vector3(x, baseY + 0.9f, 0), shutter, trim, r, balcony);
                    if (balcony) Balcony(root, new Vector3(x, baseY, 0), Mathf.Min(spacing - 0.3f, 2.2f), wall, r);
                    else if (r.NextDouble() < 0.3) ACUnit(root, new Vector3(x + 0.5f, baseY + 0.55f, 0.2f));
                }
            }
            Roof(root, width, depth, height, r);

            if (shop != null) ShopFront(root, width, groundH, shop, r);
            else if (door) Entrance(root, groundH, r, seed);
            return root;
        }

        static void Window(Transform root, Vector3 p, Color shutter, Color trim, System.Random r, bool tall)
        {
            float h = tall ? 2.1f : 1.4f;
            float y = tall ? p.y - 0.35f + h * 0.5f - 0.35f : p.y + h * 0.5f;
            WorldKit.Box(root, "Glass", new Vector3(p.x, y, 0.03f), new Vector3(1.0f, h, 0.06f), M(Pal.Glass, 0.85f), false);
            WorldKit.Box(root, "Sill", new Vector3(p.x, y - h * 0.5f - 0.05f, 0.12f), new Vector3(1.3f, 0.1f, 0.22f), M(trim), false);
            WorldKit.Box(root, "Lintel", new Vector3(p.x, y + h * 0.5f + 0.06f, 0.08f), new Vector3(1.3f, 0.12f, 0.14f), M(trim), false);
            double s = r.NextDouble();
            if (s < 0.45)
            {   // shutters open
                WorldKit.Box(root, "ShutterL", new Vector3(p.x - 0.78f, y, 0.06f), new Vector3(0.52f, h, 0.05f), M(shutter, 0.3f), false);
                WorldKit.Box(root, "ShutterR", new Vector3(p.x + 0.78f, y, 0.06f), new Vector3(0.52f, h, 0.05f), M(shutter, 0.3f), false);
            }
            else if (s < 0.75)
            {   // shutters closed (slatted)
                WorldKit.Box(root, "Shutters", new Vector3(p.x, y, 0.07f), new Vector3(1.0f, h, 0.05f), M(shutter, 0.3f), false);
                for (int i = 1; i < 6; i++)
                    WorldKit.Box(root, "Slat", new Vector3(p.x, y - h * 0.5f + h * i / 6f, 0.1f), new Vector3(0.98f, 0.03f, 0.02f), M(shutter * 0.8f, 0.3f), false);
            }
            else if (s < 0.85)
            {   // a curtain inside
                WorldKit.Box(root, "Curtain", new Vector3(p.x - 0.25f, y, 0.065f), new Vector3(0.45f, h * 0.95f, 0.02f), M(WorldKit.Pick(Pal.Clothes, r)), false);
            }
        }

        static void Balcony(Transform root, Vector3 p, float w, Color wall, System.Random r)
        {
            float d = 0.95f;
            WorldKit.Box(root, "BalconySlab", new Vector3(p.x, p.y + 0.05f, d * 0.5f), new Vector3(w, 0.16f, d), M(Pal.Concrete), false);
            var pw = M(Color.Lerp(wall, Color.white, 0.15f));
            WorldKit.Box(root, "BalconyFront", new Vector3(p.x, p.y + 0.55f, d - 0.05f), new Vector3(w, 0.9f, 0.1f), pw, false);
            WorldKit.Box(root, "BalconySideL", new Vector3(p.x - w * 0.5f + 0.05f, p.y + 0.55f, d * 0.5f), new Vector3(0.1f, 0.9f, d), pw, false);
            WorldKit.Box(root, "BalconySideR", new Vector3(p.x + w * 0.5f - 0.05f, p.y + 0.55f, d * 0.5f), new Vector3(0.1f, 0.9f, d), pw, false);
            WorldKit.Box(root, "Rail", new Vector3(p.x, p.y + 1.05f, d - 0.05f), new Vector3(w, 0.06f, 0.12f), M(Pal.H("#3A3A3A"), 0.5f), false);
            if (r.NextDouble() < 0.6)
            {   // laundry line
                WorldKit.Box(root, "Line", new Vector3(p.x, p.y + 1.35f, d - 0.02f), new Vector3(w, 0.015f, 0.015f), M(Pal.H("#DDDDDD")), false);
                int n = r.Next(2, 5);
                for (int i = 0; i < n; i++)
                {
                    float x = p.x - w * 0.4f + (w * 0.8f) * (i + 0.5f) / n;
                    WorldKit.Box(root, "Cloth", new Vector3(x, p.y + 1.05f, d + 0.02f), new Vector3(0.35f + (float)r.NextDouble() * 0.2f, 0.55f, 0.02f), M(WorldKit.Pick(Pal.Clothes, r), 0.1f), false);
                }
            }
            if (r.NextDouble() < 0.5)
            {
                WorldKit.Cyl(root, "Pot", new Vector3(p.x + w * 0.3f, p.y + 1.18f, d - 0.05f), 0.25f, 0.22f, M(Pal.Terracotta), false);
                WorldKit.Sphere(root, "Plant", new Vector3(p.x + w * 0.3f, p.y + 1.42f, d - 0.05f), new Vector3(0.38f, 0.32f, 0.38f), M(Pal.Green));
            }
        }

        static void ACUnit(Transform root, Vector3 p)
        {
            WorldKit.Box(root, "AC", p, new Vector3(0.75f, 0.5f, 0.42f), M(Pal.H("#E8E8E4"), 0.4f), false);
            WorldKit.Cyl(root, "ACFan", p + new Vector3(0.12f, 0, 0.215f), 0.34f, 0.02f, M(Pal.H("#9E9E9E")), false, Quaternion.Euler(90, 0, 0));
        }

        static void Roof(Transform root, float width, float depth, float height, System.Random r)
        {
            int tanks = r.Next(1, 4);
            for (int i = 0; i < tanks; i++)
            {
                float x = -width * 0.35f + (float)r.NextDouble() * width * 0.7f;
                float z = -depth * (0.3f + (float)r.NextDouble() * 0.4f);
                bool black = r.NextDouble() < 0.6;
                WorldKit.Cyl(root, "WaterTank", new Vector3(x, height + 0.9f, z), 1.0f, 1.2f, M(black ? Pal.H("#1F1F1F") : Pal.H("#3F7FBF"), 0.3f), false);
                WorldKit.Cyl(root, "TankLid", new Vector3(x, height + 1.53f, z), 0.4f, 0.08f, M(Pal.H("#2A2A2A")), false);
                WorldKit.Box(root, "TankStand", new Vector3(x, height + 0.15f, z), new Vector3(1.1f, 0.3f, 1.1f), M(Pal.Concrete), false);
            }
            int dishes = r.Next(1, 4);
            for (int i = 0; i < dishes; i++)
            {
                float x = -width * 0.4f + (float)r.NextDouble() * width * 0.8f;
                float z = -0.6f - (float)r.NextDouble() * 1.2f;
                WorldKit.Cyl(root, "DishPole", new Vector3(x, height + 0.5f, z), 0.06f, 1.0f, M(Pal.H("#777777")), false);
                var dish = WorldKit.Sphere(root, "Dish", new Vector3(x, height + 1.05f, z + 0.1f), new Vector3(0.9f, 0.9f, 0.2f), M(Pal.H("#EDEDED"), 0.5f));
                dish.transform.localRotation = Quaternion.Euler(-25, (float)r.NextDouble() * 60f - 30f, 0);
                WorldKit.Box(root, "LNB", new Vector3(x, height + 1.0f, z + 0.5f), new Vector3(0.06f, 0.06f, 0.5f), M(Pal.H("#555555")), false, Quaternion.Euler(-25, 0, 0));
            }
            if (r.NextDouble() < 0.55)
            {   // unfinished columns with rebar - the classic Egyptian "next floor someday"
                var rebar = M(Pal.H("#6B3A26"), 0.3f);
                for (int c = 0; c < 3; c++)
                {
                    float x = -width * 0.45f + c * width * 0.45f;
                    WorldKit.Box(root, "ColumnStub", new Vector3(x, height + 0.35f, -0.4f), new Vector3(0.4f, 0.7f, 0.4f), M(Pal.Concrete), false);
                    for (int k = 0; k < 4; k++)
                        WorldKit.Cyl(root, "Rebar", new Vector3(x + (k % 2 == 0 ? -0.12f : 0.12f), height + 1.2f, -0.4f + (k < 2 ? -0.12f : 0.12f)), 0.035f, 1.1f, rebar, false);
                }
            }
        }

        static void ShopFront(Transform root, float width, float groundH, ShopSpec shop, System.Random r)
        {
            float w = Mathf.Min(width - 1.2f, 7f);
            WorldKit.Box(root, "ShopOpening", new Vector3(0, 1.4f, 0.04f), new Vector3(w, 2.8f, 0.04f), M(Pal.H("#2A1D15"), 0.1f), false);
            if (shop.open)
            {
                // warm interior glow + shutter rolled up
                WorldKit.Box(root, "ShopGlow", new Vector3(0, 1.4f, 0.05f), new Vector3(w - 0.3f, 2.5f, 0.02f), MaterialLibrary.Emissive(Pal.H("#5A3A1E"), 0.6f), false);
                WorldKit.Box(root, "ShutterRoll", new Vector3(0, 2.95f, 0.18f), new Vector3(w, 0.3f, 0.3f), M(Pal.H("#8C8C8C"), 0.5f, 0.4f), false);
                for (int i = 0; i < 4; i++)
                    WorldKit.Box(root, "Shelf", new Vector3(0, 0.5f + i * 0.55f, 0.07f), new Vector3(w - 0.4f, 0.06f, 0.04f), M(Pal.Wood), false);
                for (int i = 0; i < 14; i++)
                    WorldKit.Box(root, "Goods", new Vector3(-w * 0.45f + (float)r.NextDouble() * w * 0.9f, 0.68f + r.Next(0, 4) * 0.55f, 0.09f), new Vector3(0.2f, 0.25f, 0.05f), M(WorldKit.Pick(Pal.Clothes, r), 0.3f), false);
            }
            else
            {
                WorldKit.Box(root, "Shutter", new Vector3(0, 1.4f, 0.1f), new Vector3(w, 2.8f, 0.05f), M(Pal.H("#8C8C8C"), 0.5f, 0.4f), false);
                for (int i = 0; i < 12; i++)
                    WorldKit.Box(root, "Rib", new Vector3(0, 0.15f + i * 0.23f, 0.13f), new Vector3(w, 0.03f, 0.02f), M(Pal.H("#6E6E6E"), 0.5f, 0.4f), false);
            }
            // awning
            var awn = WorldKit.Box(root, "Awning", new Vector3(0, 3.1f, 0.65f), new Vector3(w + 0.4f, 0.08f, 1.3f), M(shop.awning, 0.2f), false);
            awn.transform.localRotation = Quaternion.Euler(-14, 0, 0);
            for (int i = 0; i < Mathf.FloorToInt(w / 0.6f); i++)
                WorldKit.Box(root, "AwningStripe", new Vector3(-w * 0.5f + 0.3f + i * 0.6f, 3.11f, 0.65f), new Vector3(0.28f, 0.085f, 1.3f), M(Pal.White, 0.2f), false, Quaternion.Euler(-14, 0, 0));
            // sign
            WorldKit.Sign(root, shop.sign, new Vector3(0, groundH - 0.05f + 0.55f, 0.18f), Quaternion.identity, Mathf.Min(w, 6.5f), 0.9f, shop.signColor, Color.white);
            if (!string.IsNullOrEmpty(shop.subSign))
                WorldKit.Sign(root, shop.subSign, new Vector3(w * 0.5f + 0.2f, 1.9f, 0.12f), Quaternion.Euler(0, 0, 0), 1.0f, 0.6f, Pal.Gold, Pal.DarkBrown, 0.05f);
        }

        static void Entrance(Transform root, float groundH, System.Random r, int seed)
        {
            WorldKit.Box(root, "DoorFrame", new Vector3(0, 1.3f, 0.05f), new Vector3(1.9f, 2.6f, 0.08f), M(Pal.H("#C9B48F")), false);
            WorldKit.Box(root, "Door", new Vector3(0, 1.2f, 0.09f), new Vector3(1.5f, 2.4f, 0.06f), MaterialLibrary.Textured("wood", Pal.H("#B07A4A"), new Vector2(1, 2)), false);
            WorldKit.Box(root, "DoorGrill", new Vector3(0, 1.75f, 0.13f), new Vector3(1.1f, 0.7f, 0.03f), M(Pal.H("#2B2B2B"), 0.6f, 0.5f), false);
            WorldKit.Sign(root, "عمارة " + (seed % 40 + 3), new Vector3(0, 2.85f, 0.12f), Quaternion.identity, 1.2f, 0.4f, Pal.H("#1D4E89"), Color.white, 0.04f);
            WorldKit.Box(root, "Step", new Vector3(0, 0.08f, 0.5f), new Vector3(2.2f, 0.16f, 0.8f), M(Pal.Concrete), true);
        }

        static Material M(Color c, float s, float metal) => MaterialLibrary.Get(c, s, metal);

        /// <summary>Mosque minaret for the skyline.</summary>
        public static void Minaret(Transform parent, Vector3 pos, float height)
        {
            var g = WorldKit.Group(parent, "Minaret");
            g.localPosition = pos;
            var stone = M(Pal.H("#E4D2B0"));
            WorldKit.Box(g, "Base", new Vector3(0, height * 0.2f, 0), new Vector3(3, height * 0.4f, 3), stone, false);
            WorldKit.Cyl(g, "Shaft", new Vector3(0, height * 0.6f, 0), 2.0f, height * 0.45f, stone, false);
            WorldKit.Cyl(g, "Balcony", new Vector3(0, height * 0.8f, 0), 2.8f, 0.3f, M(Pal.H("#C9B48F")), false);
            WorldKit.Cyl(g, "Upper", new Vector3(0, height * 0.9f, 0), 1.4f, height * 0.18f, stone, false);
            WorldKit.Sphere(g, "Dome", new Vector3(0, height, 0), new Vector3(1.5f, 2f, 1.5f), M(Pal.H("#3E8E6E"), 0.4f));
            WorldKit.Cyl(g, "Finial", new Vector3(0, height + 1.3f, 0), 0.12f, 1.2f, M(Pal.Gold, 0.7f, 0.8f), false);
            WorldKit.Sphere(g, "Crescent", new Vector3(0, height + 2.0f, 0), new Vector3(0.4f, 0.4f, 0.1f), M(Pal.Gold, 0.7f, 0.8f));
        }

        /// <summary>Simple shade tree.</summary>
        public static void Tree(Transform parent, Vector3 pos, System.Random r)
        {
            var g = WorldKit.Group(parent, "Tree");
            g.localPosition = pos;
            WorldKit.Cyl(g, "Trunk", new Vector3(0, 1.4f, 0), 0.3f, 2.8f, M(Pal.H("#6D4C33")), true);
            float s = 2.2f + (float)r.NextDouble();
            WorldKit.Sphere(g, "Crown", new Vector3(0, 3.4f, 0), new Vector3(s, s * 0.8f, s), M(Pal.H("#4E8B3A"), 0.1f));
            WorldKit.Sphere(g, "Crown2", new Vector3(0.5f, 3.9f, 0.3f), new Vector3(s * 0.7f, s * 0.6f, s * 0.7f), M(Pal.H("#5E9E45"), 0.1f));
        }

        /// <summary>Street lamp.</summary>
        public static void Lamp(Transform parent, Vector3 pos, float yaw)
        {
            var g = WorldKit.Group(parent, "StreetLamp");
            g.localPosition = pos; g.localRotation = Quaternion.Euler(0, yaw, 0);
            WorldKit.Cyl(g, "Pole", new Vector3(0, 2.5f, 0), 0.14f, 5f, M(Pal.H("#3C3C3C"), 0.5f, 0.6f), true);
            WorldKit.Box(g, "Arm", new Vector3(0, 4.9f, 0.6f), new Vector3(0.08f, 0.08f, 1.2f), M(Pal.H("#3C3C3C"), 0.5f, 0.6f), false);
            WorldKit.Box(g, "Head", new Vector3(0, 4.8f, 1.2f), new Vector3(0.35f, 0.15f, 0.5f), MaterialLibrary.Emissive(Pal.H("#FFE9B0"), 1.2f), false);
        }
    }
}
