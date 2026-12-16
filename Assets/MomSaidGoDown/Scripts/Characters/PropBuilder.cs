using UnityEngine;

namespace MomGame
{
    /// <summary>Vehicles, the street dog, products and other reusable props built from primitives.</summary>
    public static class PropBuilder
    {
        static Material M(Color c, float s = 0.3f) => MaterialLibrary.Get(c, s);

        static void Wheel(Transform p, Vector3 pos, float d, float w)
        {
            WorldKit.Cyl(p, "Wheel", pos, d, w, M(Pal.H("#1C1C1C"), 0.1f), false, Quaternion.Euler(0, 0, 90));
            WorldKit.Cyl(p, "Hub", pos + new Vector3(Mathf.Sign(pos.x) * w * 0.5f, 0, 0), d * 0.45f, 0.02f, M(Pal.H("#BDBDBD"), 0.7f, 0.6f), false, Quaternion.Euler(0, 0, 90));
        }

        static Material M(Color c, float s, float metal) => MaterialLibrary.Get(c, s, metal);

        /// <summary>Tuk-tuk facing +Z, origin at ground centre.</summary>
        public static GameObject TukTuk(string name, Color body)
        {
            var root = new GameObject(name);
            var t = root.transform;
            var bodyM = M(body, 0.6f);
            WorldKit.Box(t, "Floor", new Vector3(0, 0.45f, -0.2f), new Vector3(1.3f, 0.25f, 2.2f), bodyM, false);
            WorldKit.Box(t, "Front", new Vector3(0, 0.95f, 0.85f), new Vector3(1.1f, 0.9f, 0.25f), bodyM, false);
            WorldKit.Box(t, "Windshield", new Vector3(0, 1.55f, 0.85f), new Vector3(1.05f, 0.55f, 0.05f), M(Pal.H("#9FD3E6"), 0.95f), false);
            WorldKit.Box(t, "Roof", new Vector3(0, 1.9f, -0.2f), new Vector3(1.4f, 0.1f, 2.4f), M(Pal.H("#1D1D1D"), 0.3f), false);
            WorldKit.Box(t, "RoofTrim", new Vector3(0, 1.84f, -0.2f), new Vector3(1.42f, 0.06f, 2.42f), M(Pal.Gold, 0.5f), false);
            for (int i = 0; i < 4; i++)
            {
                float x = i < 2 ? -0.62f : 0.62f; float z = i % 2 == 0 ? 0.85f : -1.3f;
                WorldKit.Box(t, "Pillar", new Vector3(x, 1.3f, z), new Vector3(0.06f, 1.1f, 0.06f), M(Pal.H("#1D1D1D")), false);
            }
            WorldKit.Box(t, "BackSeat", new Vector3(0, 0.8f, -0.9f), new Vector3(1.2f, 0.5f, 0.6f), M(Pal.H("#3E2723"), 0.2f), false);
            WorldKit.Box(t, "SidePanelL", new Vector3(-0.64f, 0.85f, -0.75f), new Vector3(0.05f, 0.6f, 1.1f), bodyM, false);
            WorldKit.Box(t, "SidePanelR", new Vector3(0.64f, 0.85f, -0.75f), new Vector3(0.05f, 0.6f, 1.1f), bodyM, false);
            WorldKit.Box(t, "Stripe", new Vector3(0, 1.0f, 0.99f), new Vector3(1.0f, 0.1f, 0.02f), M(Pal.Gold, 0.6f), false);
            WorldKit.Sphere(t, "Headlight", new Vector3(0, 1.2f, 1.0f), new Vector3(0.22f, 0.22f, 0.1f), MaterialLibrary.Emissive(Pal.H("#FFF2B0"), 2.5f));
            // fringe decoration
            for (int i = 0; i < 9; i++)
                WorldKit.Box(t, "Fringe", new Vector3(-0.6f + i * 0.15f, 1.76f, 1.0f), new Vector3(0.05f, 0.12f, 0.02f), M(Pal.Clothes[i % Pal.Clothes.Length]), false);
            Wheel(t, new Vector3(0, 0.28f, 0.9f), 0.55f, 0.15f);
            Wheel(t, new Vector3(-0.68f, 0.28f, -1.1f), 0.55f, 0.15f);
            Wheel(t, new Vector3(0.68f, 0.28f, -1.1f), 0.55f, 0.15f);
            var driver = CharacterBuilder.Build("Driver", CharacterStyle.Random(new System.Random(name.GetHashCode()), false));
            driver.transform.SetParent(t, false); driver.transform.localPosition = new Vector3(0, 0.25f, 0.35f);
            driver.transform.localScale *= 0.85f;
            Object.DestroyImmediate(driver.GetComponent<CharacterRig>());
            var col = root.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1f, -0.2f); col.size = new Vector3(1.4f, 2f, 2.6f);
            return root;
        }

        public static GameObject Car(string name, Color body, bool taxi)
        {
            var root = new GameObject(name);
            var t = root.transform;
            var bodyM = M(body, 0.7f, 0.2f);
            WorldKit.Box(t, "Body", new Vector3(0, 0.6f, 0), new Vector3(1.75f, 0.6f, 4.0f), bodyM, false);
            WorldKit.Box(t, "Cabin", new Vector3(0, 1.15f, -0.2f), new Vector3(1.55f, 0.55f, 2.0f), bodyM, false);
            WorldKit.Box(t, "WinF", new Vector3(0, 1.15f, 0.81f), new Vector3(1.45f, 0.45f, 0.02f), M(Pal.H("#7FB3C8"), 0.95f), false);
            WorldKit.Box(t, "WinB", new Vector3(0, 1.15f, -1.21f), new Vector3(1.45f, 0.45f, 0.02f), M(Pal.H("#7FB3C8"), 0.95f), false);
            WorldKit.Box(t, "WinL", new Vector3(-0.78f, 1.15f, -0.2f), new Vector3(0.02f, 0.42f, 1.8f), M(Pal.H("#7FB3C8"), 0.95f), false);
            WorldKit.Box(t, "WinR", new Vector3(0.78f, 1.15f, -0.2f), new Vector3(0.02f, 0.42f, 1.8f), M(Pal.H("#7FB3C8"), 0.95f), false);
            if (taxi)
            {
                for (int i = 0; i < 8; i++)
                    WorldKit.Box(t, "Check", new Vector3(0, 0.75f, -1.75f + i * 0.5f), new Vector3(1.77f, 0.12f, 0.25f), M(Pal.H("#111111")), false);
                WorldKit.Box(t, "TaxiSign", new Vector3(0, 1.5f, -0.2f), new Vector3(0.5f, 0.15f, 0.2f), MaterialLibrary.Emissive(Pal.H("#FFEB3B"), 1.2f), false);
            }
            WorldKit.Box(t, "Bumper", new Vector3(0, 0.38f, 2.02f), new Vector3(1.8f, 0.15f, 0.08f), M(Pal.H("#9E9E9E"), 0.8f, 0.8f), false);
            WorldKit.Sphere(t, "LightL", new Vector3(-0.6f, 0.65f, 2.0f), new Vector3(0.25f, 0.18f, 0.06f), MaterialLibrary.Emissive(Pal.H("#FFF8E1"), 2f));
            WorldKit.Sphere(t, "LightR", new Vector3(0.6f, 0.65f, 2.0f), new Vector3(0.25f, 0.18f, 0.06f), MaterialLibrary.Emissive(Pal.H("#FFF8E1"), 2f));
            WorldKit.Box(t, "TailL", new Vector3(-0.6f, 0.65f, -2.0f), new Vector3(0.3f, 0.12f, 0.04f), MaterialLibrary.Emissive(Pal.H("#E53935"), 1.5f), false);
            WorldKit.Box(t, "TailR", new Vector3(0.6f, 0.65f, -2.0f), new Vector3(0.3f, 0.12f, 0.04f), MaterialLibrary.Emissive(Pal.H("#E53935"), 1.5f), false);
            Wheel(t, new Vector3(-0.85f, 0.32f, 1.3f), 0.62f, 0.2f);
            Wheel(t, new Vector3(0.85f, 0.32f, 1.3f), 0.62f, 0.2f);
            Wheel(t, new Vector3(-0.85f, 0.32f, -1.3f), 0.62f, 0.2f);
            Wheel(t, new Vector3(0.85f, 0.32f, -1.3f), 0.62f, 0.2f);
            var col = root.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.8f, 0); col.size = new Vector3(1.8f, 1.5f, 4.1f);
            return root;
        }

        public static GameObject Microbus(string name)
        {
            var root = new GameObject(name);
            var t = root.transform;
            var white = M(Pal.H("#F2F2F0"), 0.6f, 0.1f);
            WorldKit.Box(t, "Body", new Vector3(0, 1.25f, 0), new Vector3(2.0f, 1.9f, 4.8f), white, false);
            WorldKit.Box(t, "Stripe", new Vector3(0, 0.75f, 0), new Vector3(2.02f, 0.18f, 4.82f), M(Pal.H("#1565C0"), 0.5f), false);
            WorldKit.Box(t, "WindowsL", new Vector3(-1.01f, 1.6f, -0.3f), new Vector3(0.02f, 0.6f, 3.6f), M(Pal.H("#2F3E46"), 0.95f), false);
            WorldKit.Box(t, "WindowsR", new Vector3(1.01f, 1.6f, -0.3f), new Vector3(0.02f, 0.6f, 3.6f), M(Pal.H("#2F3E46"), 0.95f), false);
            WorldKit.Box(t, "Windshield", new Vector3(0, 1.65f, 2.41f), new Vector3(1.85f, 0.75f, 0.02f), M(Pal.H("#7FB3C8"), 0.95f), false);
            WorldKit.Box(t, "RoofRack", new Vector3(0, 2.26f, -0.3f), new Vector3(1.8f, 0.1f, 3.4f), M(Pal.H("#424242"), 0.4f, 0.6f), false);
            WorldKit.Box(t, "Luggage", new Vector3(0.2f, 2.45f, -0.8f), new Vector3(1.0f, 0.3f, 0.9f), M(Pal.H("#795548")), false);
            WorldKit.Sphere(t, "LightL", new Vector3(-0.7f, 0.9f, 2.42f), new Vector3(0.3f, 0.2f, 0.06f), MaterialLibrary.Emissive(Pal.H("#FFF8E1"), 2f));
            WorldKit.Sphere(t, "LightR", new Vector3(0.7f, 0.9f, 2.42f), new Vector3(0.3f, 0.2f, 0.06f), MaterialLibrary.Emissive(Pal.H("#FFF8E1"), 2f));
            Wheel(t, new Vector3(-0.95f, 0.35f, 1.6f), 0.7f, 0.22f);
            Wheel(t, new Vector3(0.95f, 0.35f, 1.6f), 0.7f, 0.22f);
            Wheel(t, new Vector3(-0.95f, 0.35f, -1.6f), 0.7f, 0.22f);
            Wheel(t, new Vector3(0.95f, 0.35f, -1.6f), 0.7f, 0.22f);
            var col = root.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1.2f, 0); col.size = new Vector3(2.05f, 2.2f, 4.9f);
            return root;
        }

        /// <summary>Street dog facing +Z with a DogRig for the run cycle.</summary>
        public static GameObject Dog(string name, Color? furColor = null)
        {
            var root = new GameObject(name);
            var t = root.transform;
            var fur = M(furColor ?? Pal.H("#C49A6C"), 0.2f);
            var dark = M(Pal.H("#5D4037"), 0.2f);
            var rig = root.AddComponent<DogRig>();
            var body = WorldKit.Group(t, "Body"); body.localPosition = new Vector3(0, 0.45f, 0);
            WorldKit.Capsule(body, "Torso", Vector3.zero, new Vector3(0.32f, 0.38f, 0.32f), fur).transform.localRotation = Quaternion.Euler(90, 0, 0);
            var head = WorldKit.Group(body, "Head"); head.localPosition = new Vector3(0, 0.2f, 0.38f);
            WorldKit.Sphere(head, "Skull", Vector3.zero, new Vector3(0.28f, 0.26f, 0.3f), fur);
            WorldKit.Box(head, "Snout", new Vector3(0, -0.04f, 0.17f), new Vector3(0.13f, 0.11f, 0.16f), fur, false);
            WorldKit.Sphere(head, "Nose", new Vector3(0, -0.01f, 0.26f), Vector3.one * 0.05f, M(Pal.H("#111111"), 0.8f));
            WorldKit.Box(head, "EarL", new Vector3(-0.1f, 0.14f, -0.02f), new Vector3(0.07f, 0.12f, 0.04f), dark, false, Quaternion.Euler(0, 0, 20));
            WorldKit.Box(head, "EarR", new Vector3(0.1f, 0.14f, -0.02f), new Vector3(0.07f, 0.12f, 0.04f), dark, false, Quaternion.Euler(0, 0, -20));
            WorldKit.Sphere(head, "EyeL", new Vector3(-0.07f, 0.05f, 0.13f), Vector3.one * 0.045f, M(Pal.H("#111111"), 0.9f));
            WorldKit.Sphere(head, "EyeR", new Vector3(0.07f, 0.05f, 0.13f), Vector3.one * 0.045f, M(Pal.H("#111111"), 0.9f));
            var tail = WorldKit.Group(body, "Tail"); tail.localPosition = new Vector3(0, 0.08f, -0.36f);
            WorldKit.Capsule(tail, "TailMesh", new Vector3(0, 0.1f, -0.05f), new Vector3(0.05f, 0.13f, 0.05f), fur).transform.localRotation = Quaternion.Euler(-40, 0, 0);
            Transform Leg(string n, Vector3 p)
            {
                var pv = WorldKit.Group(body, n); pv.localPosition = p;
                WorldKit.Capsule(pv, "Leg", new Vector3(0, -0.2f, 0), new Vector3(0.08f, 0.2f, 0.08f), fur);
                return pv;
            }
            rig.body = body; rig.head = head; rig.tail = tail;
            rig.legs = new[] { Leg("LegFL", new Vector3(-0.1f, -0.05f, 0.22f)), Leg("LegFR", new Vector3(0.1f, -0.05f, 0.22f)), Leg("LegBL", new Vector3(-0.1f, -0.05f, -0.22f)), Leg("LegBR", new Vector3(0.1f, -0.05f, -0.22f)) };
            return root;
        }

        /// <summary>Visual for a product (used on shelves, in shops and in the player's bags).</summary>
        public static GameObject Product(Transform parent, ProductDefinition p, Vector3 pos, float scale = 1f)
        {
            var g = WorldKit.Group(parent, "Prod_" + p.id);
            g.localPosition = pos;
            g.localScale = Vector3.one * scale;
            var s = p.size;
            var main = M(p.color, 0.35f); var acc = M(p.accent, 0.4f);
            switch (p.shape)
            {
                case ProductShape.Loaf:
                    if (s.x > s.z * 1.8f) { WorldKit.Capsule(g, "Loaf", new Vector3(0, s.y, 0), new Vector3(s.z, s.x * 0.5f, s.z), main).transform.localRotation = Quaternion.Euler(0, 0, 90); }
                    else { WorldKit.Cyl(g, "Loaf", new Vector3(0, s.y * 0.5f, 0), s.x, s.y, main); WorldKit.Cyl(g, "Crust", new Vector3(0, s.y, 0), s.x * 0.8f, 0.01f, acc); }
                    break;
                case ProductShape.Bag:
                    WorldKit.Box(g, "Bag", new Vector3(0, s.y * 0.5f, 0), s, main, false);
                    WorldKit.Box(g, "Band", new Vector3(0, s.y * 0.55f, 0), new Vector3(s.x * 1.01f, s.y * 0.25f, s.z * 1.01f), acc, false);
                    WorldKit.Box(g, "Top", new Vector3(0, s.y * 1.02f, 0), new Vector3(s.x * 0.9f, s.y * 0.08f, s.z * 0.5f), main, false);
                    break;
                case ProductShape.Box:
                case ProductShape.Card:
                    WorldKit.Box(g, "Box", new Vector3(0, s.y * 0.5f, 0), s, main, false);
                    WorldKit.Box(g, "Label", new Vector3(0, s.y * 0.5f, s.z * 0.51f), new Vector3(s.x * 0.7f, s.y * 0.5f, 0.005f), acc, false);
                    break;
                case ProductShape.Carton:
                    WorldKit.Box(g, "Carton", new Vector3(0, s.y * 0.45f, 0), new Vector3(s.x, s.y * 0.9f, s.z), main, false);
                    WorldKit.Box(g, "Roof", new Vector3(0, s.y * 0.93f, 0), new Vector3(s.x * 0.95f, s.y * 0.1f, s.z * 0.5f), main, false, Quaternion.Euler(0, 0, 0));
                    WorldKit.Cyl(g, "Cap", new Vector3(0, s.y * 1.0f, s.z * 0.2f), s.x * 0.35f, s.y * 0.08f, acc);
                    WorldKit.Box(g, "Label", new Vector3(0, s.y * 0.45f, s.z * 0.51f), new Vector3(s.x * 0.8f, s.y * 0.3f, 0.005f), acc, false);
                    break;
                case ProductShape.Bottle:
                    WorldKit.Cyl(g, "Bottle", new Vector3(0, s.y * 0.4f, 0), s.x, s.y * 0.8f, main);
                    WorldKit.Cyl(g, "Neck", new Vector3(0, s.y * 0.88f, 0), s.x * 0.4f, s.y * 0.2f, main);
                    WorldKit.Cyl(g, "Cap", new Vector3(0, s.y, 0), s.x * 0.45f, s.y * 0.06f, acc);
                    WorldKit.Cyl(g, "Label", new Vector3(0, s.y * 0.4f, 0), s.x * 1.02f, s.y * 0.3f, acc);
                    break;
                case ProductShape.Jar:
                case ProductShape.Can:
                    WorldKit.Cyl(g, "Jar", new Vector3(0, s.y * 0.5f, 0), s.x, s.y, main);
                    WorldKit.Cyl(g, "Lid", new Vector3(0, s.y, 0), s.x * 0.95f, s.y * 0.12f, acc);
                    break;
                case ProductShape.Produce:
                    WorldKit.Box(g, "Crate", new Vector3(0, s.y * 0.25f, 0), new Vector3(s.x, s.y * 0.5f, s.z), M(Pal.Wood), false);
                    for (int i = 0; i < 5; i++)
                        WorldKit.Sphere(g, "Veg", new Vector3((i % 3 - 1) * s.x * 0.28f, s.y * 0.6f, (i / 3 - 0.5f) * s.z * 0.4f), Vector3.one * s.x * 0.34f, main);
                    break;
                case ProductShape.Cloth:
                    WorldKit.Box(g, "Shirt", new Vector3(0, s.y * 0.5f, 0), s, main, false);
                    WorldKit.Box(g, "Collar", new Vector3(0, s.y, s.z * 0.35f), new Vector3(s.x * 0.4f, s.y * 0.6f, s.z * 0.15f), acc, false);
                    break;
                case ProductShape.Plate:
                    WorldKit.Cyl(g, "Plate", new Vector3(0, 0.02f, 0), s.x, 0.04f, main);
                    break;
            }
            return g.gameObject;
        }

        /// <summary>Plastic shopping bag (the classic striped "kees").</summary>
        public static GameObject ShoppingBag(Transform parent, Color c)
        {
            var g = WorldKit.Group(parent, "ShoppingBag");
            WorldKit.Box(g, "Bag", new Vector3(0, -0.2f, 0), new Vector3(0.28f, 0.32f, 0.16f), MaterialLibrary.Get(c, 0.6f), false);
            WorldKit.Box(g, "Stripe", new Vector3(0, -0.12f, 0), new Vector3(0.285f, 0.04f, 0.165f), MaterialLibrary.Get(Pal.White, 0.6f), false);
            WorldKit.Box(g, "HandleL", new Vector3(-0.07f, -0.02f, 0), new Vector3(0.03f, 0.1f, 0.03f), MaterialLibrary.Get(c, 0.6f), false);
            WorldKit.Box(g, "HandleR", new Vector3(0.07f, -0.02f, 0), new Vector3(0.03f, 0.1f, 0.03f), MaterialLibrary.Get(c, 0.6f), false);
            return g.gameObject;
        }

        public static GameObject Basket(Transform parent)
        {
            var g = WorldKit.Group(parent, "Basket");
            var red = MaterialLibrary.Get(Pal.H("#D32F2F"), 0.5f);
            WorldKit.Box(g, "Bottom", new Vector3(0, -0.32f, 0.1f), new Vector3(0.45f, 0.03f, 0.3f), red, false);
            WorldKit.Box(g, "Front", new Vector3(0, -0.22f, 0.25f), new Vector3(0.45f, 0.22f, 0.02f), red, false);
            WorldKit.Box(g, "Back", new Vector3(0, -0.22f, -0.05f), new Vector3(0.45f, 0.22f, 0.02f), red, false);
            WorldKit.Box(g, "L", new Vector3(-0.22f, -0.22f, 0.1f), new Vector3(0.02f, 0.22f, 0.3f), red, false);
            WorldKit.Box(g, "R", new Vector3(0.22f, -0.22f, 0.1f), new Vector3(0.02f, 0.22f, 0.3f), red, false);
            WorldKit.Box(g, "Handle", new Vector3(0, -0.02f, 0.1f), new Vector3(0.04f, 0.04f, 0.3f), MaterialLibrary.Get(Pal.H("#212121")), false);
            return g.gameObject;
        }

        public static GameObject GasCylinder(Transform parent, Vector3 pos)
        {
            var g = WorldKit.Group(parent, "GasCylinder");
            g.localPosition = pos;
            WorldKit.Cyl(g, "Tank", new Vector3(0, 0.38f, 0), 0.34f, 0.7f, MaterialLibrary.Get(Pal.H("#1E88E5"), 0.5f, 0.3f));
            WorldKit.Sphere(g, "Top", new Vector3(0, 0.73f, 0), new Vector3(0.34f, 0.12f, 0.34f), MaterialLibrary.Get(Pal.H("#1E88E5"), 0.5f, 0.3f));
            WorldKit.Cyl(g, "Valve", new Vector3(0, 0.82f, 0), 0.08f, 0.1f, MaterialLibrary.Get(Pal.H("#9E9E9E"), 0.8f, 0.8f));
            return g.gameObject;
        }
    }
}
