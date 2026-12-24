using UnityEngine;

namespace MomGame
{
    public enum Outfit { Casual, Galabeya, Dress, Kid, Apron, Coat, HeroJacket }
    public enum HairStyle { Short, Curly, Hijab, Bald, Cap, Long, Taqiyah, HeroSpiky }

    [System.Serializable]
    public class CharacterStyle
    {
        public Color skin = Pal.Skins[0];
        public Color shirt = Pal.Clothes[1];
        public Color pants = Pal.H("#33415C");
        public Color hair = Pal.H("#2A1B12");
        public Color shoes = Pal.H("#3A2A20");
        public Color accent = Pal.Gold;
        public Outfit outfit = Outfit.Casual;
        public HairStyle hairStyle = HairStyle.Short;
        public bool mustache, beard, glasses;
        public float scale = 1f;
        public float belly = 1f;
        public float headScale = 1f;

        public static CharacterStyle Random(System.Random r, bool female = false)
        {
            var s = new CharacterStyle
            {
                skin = WorldKit.Pick(Pal.Skins, r),
                shirt = WorldKit.Pick(Pal.Clothes, r),
                pants = WorldKit.Pick(new[] { Pal.H("#33415C"), Pal.H("#4E342E"), Pal.H("#263238"), Pal.H("#5D6D7E") }, r),
                belly = 0.9f + (float)r.NextDouble() * 0.35f,
                scale = 0.92f + (float)r.NextDouble() * 0.14f,
            };
            if (female)
            {
                s.hairStyle = HairStyle.Hijab; s.outfit = r.NextDouble() < 0.6 ? Outfit.Dress : Outfit.Casual;
                s.hair = WorldKit.Pick(new[] { Pal.H("#6A1B9A"), Pal.H("#1565C0"), Pal.H("#AD1457"), Pal.H("#00695C"), Pal.H("#5D4037"), Pal.H("#212121") }, r);
            }
            else
            {
                s.hairStyle = WorldKit.Pick(new[] { HairStyle.Short, HairStyle.Curly, HairStyle.Bald, HairStyle.Short }, r);
                s.outfit = r.NextDouble() < 0.3 ? Outfit.Galabeya : Outfit.Casual;
                s.mustache = r.NextDouble() < 0.5;
                s.glasses = r.NextDouble() < 0.2;
            }
            return s;
        }
    }

    /// <summary>Builds stylised big-headed cartoon characters out of primitives.</summary>
    public static class CharacterBuilder
    {
        static Material M(Color c, float s = 0.3f) => MaterialLibrary.Get(c, s);

        public static GameObject Build(string name, CharacterStyle st)
        {
            var root = new GameObject(name);
            var rig = root.AddComponent<CharacterRig>();
            var skin = M(st.skin, 0.35f);
            var shirt = M(st.shirt, 0.15f);
            var pants = M(st.pants, 0.1f);
            var shoes = M(st.shoes, 0.4f);
            var hairM = M(st.hair, 0.25f);

            var hips = WorldKit.Group(root.transform, "Hips"); hips.localPosition = new Vector3(0, 0.88f, 0);
            rig.hips = hips;

            bool longRobe = st.outfit == Outfit.Galabeya || st.outfit == Outfit.Dress;
            bool isHero = st.outfit == Outfit.HeroJacket;
            Transform Leg(string n, float x)
            {
                var pv = WorldKit.Group(hips, n); pv.localPosition = new Vector3(x, 0, 0);
                WorldKit.Capsule(pv, "Thigh", new Vector3(0, -0.4f, 0), new Vector3(0.19f, 0.42f, 0.19f), st.outfit == Outfit.Kid ? skin : pants);
                if (st.outfit == Outfit.Kid) WorldKit.Capsule(pv, "Shorts", new Vector3(0, -0.15f, 0), new Vector3(0.21f, 0.18f, 0.21f), pants);
                if (isHero)
                {
                    // Folded lighter-blue jeans cuff + red sneakers with crisp white toes & soles!
                    WorldKit.Cyl(pv, "JeanCuff", new Vector3(0, -0.74f, 0), 0.21f, 0.08f, M(Pal.H("#5C7FA8"), 0.15f));
                    WorldKit.Box(pv, "ShoeSole", new Vector3(0, -0.87f, 0.06f), new Vector3(0.19f, 0.045f, 0.32f), M(Color.white, 0.3f), false);
                    WorldKit.Box(pv, "Shoe", new Vector3(0, -0.82f, 0.04f), new Vector3(0.18f, 0.085f, 0.24f), shoes, false);
                    WorldKit.Box(pv, "ShoeToe", new Vector3(0, -0.82f, 0.17f), new Vector3(0.17f, 0.07f, 0.09f), M(Color.white, 0.35f), false);
                }
                else
                {
                    WorldKit.Box(pv, "Shoe", new Vector3(0, -0.84f, 0.06f), new Vector3(0.18f, 0.1f, 0.3f), shoes, false);
                }
                return pv;
            }
            rig.legL = Leg("LegL", -0.12f);
            rig.legR = Leg("LegR", 0.12f);

            var torso = WorldKit.Group(hips, "Torso");
            rig.torso = torso;
            float bw = 0.52f * st.belly;
            WorldKit.Capsule(torso, "Body", new Vector3(0, 0.32f, 0), new Vector3(bw, 0.36f, 0.36f * Mathf.Lerp(1f, st.belly, 0.7f)), shirt);
            if (isHero)
            {
                // Open red bomber jacket revealing blue plaid flannel lapels + white tee + gold scarab pendant (matching player.png!)
                var whiteTee = M(Pal.H("#F4F4EE"), 0.15f);
                var plaidDark = M(Pal.H("#16305A"), 0.15f);
                var plaidMid = M(Pal.H("#2E66A6"), 0.18f);
                var ribDark = M(Pal.H("#263238"), 0.2f);
                var goldCharm = MaterialLibrary.Emissive(UIKit.Gold, 1.4f);

                // White crew-neck t-shirt visible through open front
                WorldKit.Box(torso, "WhiteTee", new Vector3(0, 0.30f, 0.165f), new Vector3(0.20f, 0.56f, 0.06f), whiteTee, false);

                // Blue plaid flannel inner flaps + horizontal check stripes
                foreach (int sx in new[] { -1, 1 })
                {
                    float fx = sx * 0.115f;
                    WorldKit.Box(torso, sx < 0 ? "PlaidL" : "PlaidR", new Vector3(fx, 0.30f, 0.172f), new Vector3(0.085f, 0.56f, 0.065f), plaidDark, false);
                    for (int row = 0; row < 3; row++)
                        WorldKit.Box(torso, "PlaidStripe", new Vector3(fx, 0.14f + row * 0.16f, 0.207f), new Vector3(0.086f, 0.045f, 0.012f), plaidMid, false);
                }

                // Jacket collar, ribbed waist hem & front side lapels
                WorldKit.Cyl(torso, "JacketCollar", new Vector3(0, 0.61f, 0), 0.21f, 0.075f, ribDark);
                WorldKit.Box(torso, "JacketHem", new Vector3(0, 0.04f, 0), new Vector3(bw * 1.04f, 0.075f, 0.38f), ribDark, false);

                // Gold scarab pendant on black cord
                WorldKit.Box(torso, "PendantCord", new Vector3(0, 0.52f, 0.198f), new Vector3(0.025f, 0.16f, 0.015f), M(Pal.H("#2A1B12")), false);
                WorldKit.Sphere(torso, "ScarabPendant", new Vector3(0, 0.42f, 0.21f), new Vector3(0.095f, 0.115f, 0.04f), goldCharm);
            }
            if (longRobe)
            {
                var robe = st.outfit == Outfit.Dress ? shirt : M(st.shirt, 0.1f);
                WorldKit.Cyl(torso, "Robe", new Vector3(0, -0.3f, 0), bw * 1.15f, 1.15f, robe);
                WorldKit.Cyl(torso, "RobeHem", new Vector3(0, -0.82f, 0), bw * 1.3f, 0.12f, robe);
            }
            if (st.outfit == Outfit.Apron)
                WorldKit.Box(torso, "Apron", new Vector3(0, 0.05f, 0.17f * st.belly), new Vector3(bw * 0.8f, 0.7f, 0.03f), M(Pal.White), false);
            if (st.outfit == Outfit.Coat)
                WorldKit.Box(torso, "CoatFront", new Vector3(0, 0.22f, 0.17f), new Vector3(bw * 0.95f, 0.7f, 0.04f), M(Pal.White), false);
            if (st.outfit == Outfit.Galabeya)
                WorldKit.Box(torso, "Collar", new Vector3(0, 0.55f, 0.15f), new Vector3(0.12f, 0.18f, 0.03f), M(st.accent), false);

            Transform Arm(string n, float x)
            {
                var pv = WorldKit.Group(torso, n); pv.localPosition = new Vector3(x * (bw / 0.52f), 0.58f, 0);
                WorldKit.Capsule(pv, "Arm", new Vector3(0, -0.27f, 0), new Vector3(0.14f, 0.3f, 0.14f), shirt);
                if (isHero)
                {
                    // Blue fingerless fighting gloves wrapping the wrists/knuckles!
                    WorldKit.Cyl(pv, "Glove", new Vector3(0, -0.53f, 0), 0.155f, 0.11f, M(Pal.H("#2962A8"), 0.25f));
                }
                var hand = WorldKit.Sphere(pv, "Hand", new Vector3(0, -0.6f, 0), Vector3.one * 0.15f, skin);
                if (n == "ArmR") rig.handR = hand.transform; else rig.handL = hand.transform;
                return pv;
            }
            rig.armL = Arm("ArmL", -0.31f);
            rig.armR = Arm("ArmR", 0.31f);

            WorldKit.Cyl(torso, "Neck", new Vector3(0, 0.7f, 0), 0.14f, 0.12f, skin);
            var head = WorldKit.Group(torso, "Head"); head.localPosition = new Vector3(0, 0.72f, 0);
            head.localScale = Vector3.one * st.headScale;
            rig.head = head;
            BuildFace(rig, head, st, skin, hairM);

            root.transform.localScale = Vector3.one * st.scale;
            return root;
        }

        static void BuildFace(CharacterRig rig, Transform head, CharacterStyle st, Material skin, Material hairM)
        {
            float R = 0.3f; // head radius
            WorldKit.Sphere(head, "Skull", new Vector3(0, R, 0), new Vector3(R * 2f, R * 2.05f, R * 1.9f), skin);
            // ears
            WorldKit.Sphere(head, "EarL", new Vector3(-R * 0.98f, R, 0), new Vector3(0.08f, 0.13f, 0.08f), skin);
            WorldKit.Sphere(head, "EarR", new Vector3(R * 0.98f, R, 0), new Vector3(0.08f, 0.13f, 0.08f), skin);
            // eyes
            var white = M(Color.white, 0.6f); var black = M(Pal.H("#1A1410"), 0.8f);
            Transform Eye(string n, float x)
            {
                var e = WorldKit.Group(head, n); e.localPosition = new Vector3(x, R * 1.12f, R * 0.84f);
                e.localScale = Vector3.one;
                WorldKit.Sphere(e, "White", Vector3.zero, new Vector3(0.13f, 0.15f, 0.08f), white);
                WorldKit.Sphere(e, "Pupil", new Vector3(0, -0.005f, 0.035f), new Vector3(0.065f, 0.075f, 0.03f), black);
                WorldKit.Sphere(e, "Shine", new Vector3(0.015f, 0.02f, 0.05f), new Vector3(0.02f, 0.02f, 0.01f), white);
                return e;
            }
            rig.eyeL = Eye("EyeL", -0.105f);
            rig.eyeR = Eye("EyeR", 0.105f);
            var browM = M(st.hairStyle == HairStyle.Hijab ? Pal.H("#2A1B12") : st.hair, 0.2f);
            rig.browL = WorldKit.Box(head, "BrowL", new Vector3(-0.105f, R * 1.42f, R * 0.88f), new Vector3(0.12f, 0.025f, 0.03f), browM, false).transform;
            rig.browR = WorldKit.Box(head, "BrowR", new Vector3(0.105f, R * 1.42f, R * 0.88f), new Vector3(0.12f, 0.025f, 0.03f), browM, false).transform;
            WorldKit.Sphere(head, "Nose", new Vector3(0, R * 0.92f, R * 0.98f), new Vector3(0.08f, 0.09f, 0.1f), M(st.skin * 0.92f, 0.3f));
            rig.mouth = WorldKit.Sphere(head, "Mouth", new Vector3(0, R * 0.6f, R * 0.88f), new Vector3(0.13f, 0.035f, 0.05f), M(Pal.H("#7A2A2A"), 0.5f)).transform;
            var blush = M(Pal.H("#E88A7A"), 0.3f);
            WorldKit.Sphere(head, "CheekL", new Vector3(-0.17f, R * 0.8f, R * 0.72f), new Vector3(0.07f, 0.04f, 0.03f), blush);
            WorldKit.Sphere(head, "CheekR", new Vector3(0.17f, R * 0.8f, R * 0.72f), new Vector3(0.07f, 0.04f, 0.03f), blush);

            if (st.mustache) WorldKit.Box(head, "Mustache", new Vector3(0, R * 0.76f, R * 0.95f), new Vector3(0.2f, 0.045f, 0.04f), hairM, false);
            if (st.beard) WorldKit.Sphere(head, "Beard", new Vector3(0, R * 0.35f, R * 0.55f), new Vector3(0.36f, 0.22f, 0.25f), hairM);
            if (st.glasses)
            {
                var gm = M(Pal.H("#222222"), 0.8f);
                WorldKit.Cyl(head, "LensL", new Vector3(-0.105f, R * 1.12f, R * 1.02f), 0.15f, 0.01f, gm, false, Quaternion.Euler(90, 0, 0));
                WorldKit.Cyl(head, "LensR", new Vector3(0.105f, R * 1.12f, R * 1.02f), 0.15f, 0.01f, gm, false, Quaternion.Euler(90, 0, 0));
                WorldKit.Box(head, "Bridge", new Vector3(0, R * 1.14f, R * 1.02f), new Vector3(0.07f, 0.015f, 0.015f), gm, false);
            }

            switch (st.hairStyle)
            {
                case HairStyle.Short:
                    WorldKit.Sphere(head, "Hair", new Vector3(0, R * 1.25f, -0.02f), new Vector3(R * 2.08f, R * 1.4f, R * 1.95f), hairM);
                    WorldKit.Box(head, "Fringe", new Vector3(0, R * 1.68f, R * 0.62f), new Vector3(0.36f, 0.08f, 0.12f), hairM, false);
                    break;
                case HairStyle.Curly:
                    for (int i = 0; i < 9; i++)
                    {
                        float a = i / 9f * Mathf.PI * 2f;
                        WorldKit.Sphere(head, "Curl", new Vector3(Mathf.Cos(a) * R * 0.7f, R * 1.65f + Mathf.Sin(i) * 0.03f, Mathf.Sin(a) * R * 0.65f - 0.03f), Vector3.one * 0.22f, hairM);
                    }
                    WorldKit.Sphere(head, "CurlTop", new Vector3(0, R * 1.8f, -0.02f), Vector3.one * 0.3f, hairM);
                    break;
                case HairStyle.Bald:
                    WorldKit.Sphere(head, "SideHairL", new Vector3(-R * 0.9f, R * 1.05f, -0.05f), new Vector3(0.1f, 0.18f, 0.3f), hairM);
                    WorldKit.Sphere(head, "SideHairR", new Vector3(R * 0.9f, R * 1.05f, -0.05f), new Vector3(0.1f, 0.18f, 0.3f), hairM);
                    break;
                case HairStyle.Hijab:
                    WorldKit.Sphere(head, "Hijab", new Vector3(0, R * 1.08f, -0.1f), new Vector3(R * 2.3f, R * 2.3f, R * 2.0f), hairM);
                    WorldKit.Cyl(head, "HijabDrape", new Vector3(0, -0.02f, -0.03f), 0.62f, 0.22f, hairM);
                    WorldKit.Box(head, "HijabBand", new Vector3(0, R * 1.62f, R * 0.66f), new Vector3(0.44f, 0.06f, 0.08f), hairM, false);
                    break;
                case HairStyle.Cap:
                    WorldKit.Sphere(head, "Hair", new Vector3(0, R * 1.2f, -0.03f), new Vector3(R * 2.06f, R * 1.3f, R * 1.95f), hairM);
                    WorldKit.Cyl(head, "Cap", new Vector3(0, R * 1.75f, 0), R * 2.05f, 0.14f, M(st.accent, 0.2f));
                    WorldKit.Box(head, "Visor", new Vector3(0, R * 1.62f, R * 0.95f), new Vector3(0.36f, 0.03f, 0.22f), M(st.accent, 0.2f), false);
                    break;
                case HairStyle.Long:
                    WorldKit.Sphere(head, "Hair", new Vector3(0, R * 1.1f, -0.06f), new Vector3(R * 2.15f, R * 2.2f, R * 2.0f), hairM);
                    break;
                case HairStyle.Taqiyah:
                    WorldKit.Cyl(head, "Taqiyah", new Vector3(0, R * 1.78f, -0.01f), R * 1.85f, 0.16f, M(Pal.White, 0.2f));
                    WorldKit.Sphere(head, "SideHairL", new Vector3(-R * 0.9f, R * 1.05f, -0.05f), new Vector3(0.1f, 0.18f, 0.3f), hairM);
                    WorldKit.Sphere(head, "SideHairR", new Vector3(R * 0.9f, R * 1.05f, -0.05f), new Vector3(0.1f, 0.18f, 0.3f), hairM);
                    break;
                case HairStyle.HeroSpiky:
                    // Messy anime curly/spiky dark-brown hair matching player.png!
                    WorldKit.Sphere(head, "HairBase", new Vector3(0, R * 1.32f, -0.05f), new Vector3(R * 2.18f, R * 1.55f, R * 2.08f), hairM);
                    Vector3[] tufts =
                    {
                        new(-0.24f, R * 1.82f, 0.14f), new(0f, R * 1.98f, 0.10f), new(0.24f, R * 1.84f, 0.12f),
                        new(-0.32f, R * 1.48f, 0.04f), new(0.32f, R * 1.48f, 0.04f),
                        new(-0.22f, R * 1.70f, -0.22f), new(0.22f, R * 1.70f, -0.22f), new(0f, R * 1.55f, -0.32f),
                        new(-0.12f, R * 1.74f, 0.24f), new(0.13f, R * 1.72f, 0.23f)
                    };
                    for (int i = 0; i < tufts.Length; i++)
                        WorldKit.Sphere(head, "Tuft_" + i, tufts[i], new Vector3(0.20f, 0.18f, 0.22f), hairM);
                    break;
            }
        }

        // ------------------------------------------------------------ named characters
        public static CharacterStyle PlayerStyle() => new CharacterStyle
        {
            skin = Pal.H("#C68642"), shirt = Pal.H("#C62828"), pants = Pal.H("#2B4C7E"), hair = Pal.H("#2B1810"),
            shoes = Pal.H("#C62828"), outfit = Outfit.HeroJacket, hairStyle = HairStyle.HeroSpiky,
            scale = 1f, belly = 0.90f, headScale = 1.12f
        };

        public static CharacterStyle MomStyle() => new CharacterStyle
        {
            skin = Pal.H("#E0AC69"), shirt = Pal.H("#7B3F8C"), hair = Pal.H("#C2185B"), outfit = Outfit.Dress,
            hairStyle = HairStyle.Hijab, scale = 0.96f, belly = 1.25f, headScale = 1.05f, shoes = Pal.H("#5D4037")
        };

        public static CharacterStyle UmSayedStyle() => new CharacterStyle
        {
            skin = Pal.H("#C68642"), shirt = Pal.H("#2E7D32"), hair = Pal.H("#212121"), outfit = Outfit.Dress,
            hairStyle = HairStyle.Hijab, scale = 0.93f, belly = 1.4f, glasses = true, headScale = 1.08f
        };

        public static CharacterStyle BawabStyle() => new CharacterStyle
        {
            skin = Pal.H("#8D5524"), shirt = Pal.H("#8D8D7A"), hair = Pal.H("#3A2A20"), outfit = Outfit.Galabeya,
            hairStyle = HairStyle.Taqiyah, mustache = true, scale = 1.02f, belly = 1.2f, accent = Pal.H("#5D4037")
        };

        public static CharacterStyle KidStyle() => new CharacterStyle
        {
            skin = Pal.H("#E0AC69"), shirt = Pal.H("#D32F2F"), pants = Pal.H("#FFFFFF"), hair = Pal.H("#1E140E"),
            outfit = Outfit.Kid, hairStyle = HairStyle.Cap, accent = Pal.H("#1565C0"), scale = 0.62f, headScale = 1.2f
        };

        public static CharacterStyle ShopkeeperStyle() => new CharacterStyle
        {
            skin = Pal.H("#C68642"), shirt = Pal.H("#FFFFFF"), pants = Pal.H("#37474F"), hair = Pal.H("#111111"),
            outfit = Outfit.Apron, hairStyle = HairStyle.Bald, mustache = true, belly = 1.35f
        };
    }
}
