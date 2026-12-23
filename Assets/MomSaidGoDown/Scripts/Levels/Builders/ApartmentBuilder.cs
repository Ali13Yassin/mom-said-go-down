using UnityEngine;

namespace MomGame
{
    /// <summary>
    /// The family's apartment building: 4 floors (ground + 3), switch-back tiled staircase,
    /// hallways with doors, an old elevator, the lobby with the bawab's bench, and the family
    /// apartment on the top floor (living room, kitchen, balcony with a view of the city).
    ///
    /// Layout (metres): stairwell x[-3,3] z[0,8]; hallways z[-3,0]; lobby z[-8,0] on floor 0;
    /// apartment x[-9,9] z[-14,-3] on floor 3 (y = 9). Floor height 3.
    /// </summary>
    public static class ApartmentBuilder
    {
        public const float H = 3f;
        public const int TopFloor = 6;
        public const float TopY = TopFloor * H;

        public class Refs
        {
            public Transform root;
            public Transform aptDoor;
            public Transform keys;
            public Transform elevatorTop, elevatorGround;
            public Transform momSpot, kidSpot, neighborSpot, bawabSpot;
            public GameObject neighborBlocker;
            public Vector3 spawnApartment = new Vector3(-2f, TopY + 0.05f, -8.5f);
            public Vector3 spawnLobby = new Vector3(0f, 0.05f, -12f);
        }

        static Material M(Color c, float s = 0.2f) => MaterialLibrary.Get(c, s);

        public static Refs Build(Transform parent, bool includeOutsideBackdrop = true)
        {
            var refs = new Refs();
            var root = WorldKit.Group(parent, "ApartmentBuilding");
            refs.root = root;
            var wallM = MaterialLibrary.Textured("plaster", Pal.H("#E8D9BC"), new Vector2(3, 1));
            var wallLow = M(Pal.H("#7E9C8C"), 0.3f); // painted dado (oil paint, typical stairwell)
            var tiles = MaterialLibrary.Textured("tiles", Color.white, new Vector2(3, 3));
            var granito = MaterialLibrary.Textured("granito", Color.white, new Vector2(2, 2));
            var slabM = M(Pal.H("#BDB4A6"));

            // ---------------------------------------------------------- ground + lobby
            WorldKit.BoxMM(root, "GroundSlab", new Vector3(-9.2f, -0.3f, -14.4f), new Vector3(9.2f, 0f, 8.2f), granito);
            WorldKit.BoxMM(root, "LobbyCeiling", new Vector3(-9.2f, 3f - 0.2f, -14.2f), new Vector3(9.2f, 3f, -3f), slabM);
            // the other families' flats on floors 1-2 (not enterable) fill the volume under our apartment
            WorldKit.BoxMM(root, "LowerFlats", new Vector3(-9.4f, 3f, -14.4f), new Vector3(9.4f, TopY - 0.2f, -3.2f), MaterialLibrary.Textured("plaster", Pal.H("#D9B98C"), new Vector2(6, 2)));

            // ---------------------------------------------------------- floors
            for (int f = 0; f <= TopFloor; f++)
            {
                float y = f * H;
                var fl = WorldKit.Group(root, "Floor" + f);
                if (f > 0)
                {
                    WorldKit.BoxMM(fl, "Landing", new Vector3(-3, y - 0.2f, 0), new Vector3(3, y, 2), granito);
                    WorldKit.BoxMM(fl, "Hallway", new Vector3(-9.2f, y - 0.2f, -3.2f), new Vector3(9.2f, y, 0), tiles);
                }
                // hallway walls
                WorldKit.BoxMM(fl, "HallSideL", new Vector3(-9.4f, y, -3.2f), new Vector3(-9.2f, y + H, 0.2f), wallM);
                WorldKit.BoxMM(fl, "HallSideR", new Vector3(9.2f, y, -3.2f), new Vector3(9.4f, y + H, 0.2f), wallM);
                WorldKit.BoxMM(fl, "HallFrontL", new Vector3(-9.2f, y, 0), new Vector3(-3.2f, y + H, 0.2f), wallM);
                WorldKit.BoxMM(fl, "HallFrontR", new Vector3(3.2f, y, 0), new Vector3(9.2f, y + H, 0.2f), wallM);
                WorldKit.BoxMM(fl, "DadoFL", new Vector3(-9.2f, y, -0.02f), new Vector3(-3.2f, y + 1.2f, 0f), wallLow, false);
                WorldKit.BoxMM(fl, "DadoFR", new Vector3(3.2f, y, -0.02f), new Vector3(9.2f, y + 1.2f, 0f), wallLow, false);
                if (f > 0)
                {
                    if (f == TopFloor)
                    {
                        // opening for the family apartment door at x [-6.6,-5.4]
                        WorldKit.BoxMM(fl, "HallBackA", new Vector3(-9.2f, y, -3.2f), new Vector3(-6.6f, y + H, -3f), wallM);
                        WorldKit.BoxMM(fl, "HallBackB", new Vector3(-5.4f, y, -3.2f), new Vector3(9.2f, y + H, -3f), wallM);
                        WorldKit.BoxMM(fl, "HallBackLintel", new Vector3(-6.6f, y + 2.3f, -3.2f), new Vector3(-5.4f, y + H, -3f), wallM);
                    }
                    else WorldKit.BoxMM(fl, "HallBack", new Vector3(-9.2f, y, -3.2f), new Vector3(9.2f, y + H, -3f), wallM);
                    WorldKit.BoxMM(fl, "DadoB", new Vector3(-9.2f, y, -3f), new Vector3(9.2f, y + 1.2f, -2.98f), wallLow, false);
                    // neighbour doors (decorative)
                    if (f != TopFloor) Door(fl, new Vector3(-6f, y, -2.98f), "شقة " + (f * 2 - 1), false);
                    Door(fl, new Vector3(6f, y, -2.98f), "شقة " + (f * 2), false);
                    WorldKit.PointLight(fl, "HallLight", new Vector3(0, y + 2.6f, -1.5f), Pal.H("#FFD9A0"), 2.2f, 9f);
                    WorldKit.Sphere(fl, "Bulb", new Vector3(0, y + 2.75f, -1.5f), new Vector3(0.25f, 0.25f, 0.25f), MaterialLibrary.Emissive(Pal.H("#FFE6B0"), 3f));
                    WorldKit.Sign(fl, "الدور " + OrdinalAr(f), new Vector3(-4.5f, y + 2.2f, -0.01f), Quaternion.Euler(0, 180, 0), 1.3f, 0.45f, Pal.H("#1D4E89"), Color.white, 0.03f);
                }
                Elevator(fl, y, f, refs);
            }
            // ceiling / walkable roof slab (السطح) above top floor
            float roofY = TopFloor * H + H;
            WorldKit.BoxMM(root, "Roof", new Vector3(-9.4f, roofY, -16.5f), new Vector3(9.4f, roofY + 0.3f, 8.4f), slabM);
            // Roof parapet walls + satellite dish + pigeon coop props (ready for Phase 2 Quest 1)
            var roofG = WorldKit.Group(root, "RoofTop");
            WorldKit.BoxMM(roofG, "ParapetN", new Vector3(-9.4f, roofY + 0.3f, 8.1f), new Vector3(9.4f, roofY + 1.3f, 8.4f), wallM);
            WorldKit.BoxMM(roofG, "ParapetS", new Vector3(-9.4f, roofY + 0.3f, -16.5f), new Vector3(9.4f, roofY + 1.3f, -16.2f), wallM);
            WorldKit.BoxMM(roofG, "ParapetW", new Vector3(-9.4f, roofY + 0.3f, -16.5f), new Vector3(-9.1f, roofY + 1.3f, 8.4f), wallM);
            WorldKit.BoxMM(roofG, "ParapetE", new Vector3(9.1f, roofY + 0.3f, -16.5f), new Vector3(9.4f, roofY + 1.3f, 8.4f), wallM);
            WorldKit.Cyl(roofG, "SatelliteDish", new Vector3(-5f, roofY + 1.4f, -12f), 1.4f, 0.15f, M(Pal.H("#DCE3E8"), 0.6f), false, Quaternion.Euler(45, 25, 0));
            WorldKit.Box(roofG, "PigeonCoop", new Vector3(5.5f, roofY + 1.5f, 3f), new Vector3(3.2f, 2.4f, 2.6f), MaterialLibrary.Textured("wood", Pal.H("#7A4A26"), Vector2.one), true);

            Stairwell(root, wallM, wallLow, granito);
            Lobby(root, refs, wallM, wallLow, includeOutsideBackdrop);
            Apartment(root, refs, wallM, tiles);
            return refs;
        }

        static string OrdinalAr(int f)
        {
            switch (f) { case 1: return "الأول"; case 2: return "التاني"; case 3: return "التالت"; case 4: return "الرابع"; case 5: return "الخامس"; case 6: return "السادس"; default: return "الأرضي"; }
        }

        static void Door(Transform p, Vector3 pos, string label, bool open)
        {
            var wood = MaterialLibrary.Textured("wood", Pal.H("#9A6838"), new Vector2(1, 2));
            WorldKit.Box(p, "DoorFrame", pos + new Vector3(0, 1.15f, 0.03f), new Vector3(1.3f, 2.35f, 0.06f), M(Pal.H("#6B4423")), false);
            WorldKit.Box(p, "Door", pos + new Vector3(0, 1.1f, 0.07f), new Vector3(1.1f, 2.2f, 0.06f), wood, false);
            WorldKit.Sphere(p, "Knob", pos + new Vector3(0.42f, 1.05f, 0.13f), Vector3.one * 0.08f, M(Pal.Gold, 0.8f));
            WorldKit.Box(p, "Peephole", pos + new Vector3(0, 1.6f, 0.11f), new Vector3(0.05f, 0.05f, 0.02f), M(Pal.H("#222222")), false);
            WorldKit.Sign(p, label, pos + new Vector3(0, 2.0f, 0.12f), Quaternion.identity, 0.6f, 0.22f, Pal.Gold, Pal.DarkBrown, 0.02f);
            WorldKit.Box(p, "Doormat", pos + new Vector3(0, 0.01f, 0.6f), new Vector3(0.9f, 0.02f, 0.55f), M(Pal.H("#8E2C2C")), false);
        }

        static void Elevator(Transform p, float y, int f, Refs refs)
        {
            // shaft behind the hallway front wall, door faces -Z
            WorldKit.BoxMM(p, "ShaftWall", new Vector3(3.2f, y, 0.2f), new Vector3(8.2f, y + H, 2.8f), M(Pal.H("#CFC4AE")));
            var door = WorldKit.Group(p, "ElevatorDoor" + f);
            door.localPosition = new Vector3(5.75f, y, -0.02f);
            WorldKit.Box(door, "Frame", new Vector3(0, 1.2f, 0), new Vector3(1.7f, 2.5f, 0.06f), M(Pal.H("#5D6D7E"), 0.6f), false);
            WorldKit.Box(door, "Door", new Vector3(0, 1.1f, -0.03f), new Vector3(1.3f, 2.2f, 0.04f), MaterialLibrary.Get(Pal.H("#8D99A6"), 0.7f, 0.6f), false);
            WorldKit.Box(door, "Window", new Vector3(0, 1.6f, -0.06f), new Vector3(0.25f, 0.8f, 0.02f), M(Pal.Glass, 0.9f), false);
            WorldKit.Box(door, "FloorPanel", new Vector3(0, 2.55f, -0.04f), new Vector3(0.6f, 0.2f, 0.03f), M(Pal.H("#222222")), false);
            WorldKit.Box(door, "FloorNum", new Vector3(0, 2.55f, -0.06f), new Vector3(0.12f, 0.14f, 0.01f), MaterialLibrary.Emissive(Pal.H("#FF5533"), 2f), false);
            var btn = WorldKit.Group(p, "ElevatorButton" + f);
            btn.localPosition = new Vector3(7.0f, y + 1.2f, -0.05f);
            WorldKit.Box(btn, "Plate", Vector3.zero, new Vector3(0.18f, 0.3f, 0.03f), M(Pal.H("#C0C0C0"), 0.7f), false);
            WorldKit.Sphere(btn, "Button", new Vector3(0, 0, -0.02f), new Vector3(0.08f, 0.08f, 0.04f), MaterialLibrary.Emissive(Pal.H("#FFB020"), 1.5f));
            if (f == TopFloor) refs.elevatorTop = btn;
            if (f == 0) refs.elevatorGround = btn;
        }

        static void Stairwell(Transform root, Material wallM, Material wallLow, Material granito)
        {
            var sw = WorldKit.Group(root, "Stairwell");
            float top = TopFloor * H + H;
            WorldKit.BoxMM(sw, "WallL", new Vector3(-3.4f, 0, 0.2f), new Vector3(-3.2f, top, 8.4f), wallM);
            WorldKit.BoxMM(sw, "WallR", new Vector3(3.2f, 0, 2.8f), new Vector3(3.4f, top, 8.4f), wallM);
            WorldKit.BoxMM(sw, "WallBack", new Vector3(-3.4f, 0, 8.2f), new Vector3(3.4f, top, 8.4f), wallM);
            WorldKit.BoxMM(sw, "Core", new Vector3(-0.1f, 0, 2f), new Vector3(0.1f, top, 6f), wallM);
            WorldKit.BoxMM(sw, "CoreDadoL", new Vector3(-0.12f, 0, 2f), new Vector3(-0.1f, top, 6f), wallLow, false);
            WorldKit.BoxMM(sw, "CoreDadoR", new Vector3(0.1f, 0, 2f), new Vector3(0.12f, top, 6f), wallLow, false);
            var stepM = MaterialLibrary.Textured("granito", Pal.H("#E6DCCB"), new Vector2(1, 0.3f));
            var noseM = M(Pal.H("#8C7B66"));
            for (int f = 1; f <= TopFloor; f++)
            {
                float y = f * H;
                var g = WorldKit.Group(sw, "Flight" + f);
                // mid landing
                WorldKit.BoxMM(g, "MidLanding", new Vector3(-3.2f, y - 1.5f - 0.2f, 6f), new Vector3(3.2f, y - 1.5f, 8.2f), granito);
                for (int k = 0; k < 8; k++)
                {
                    float topA = y - (k + 1) * 0.1875f;
                    float z0 = 2f + 0.5f * k;
                    WorldKit.BoxMM(g, "StepA", new Vector3(-3.2f, topA - 0.3f, z0), new Vector3(-0.1f, topA, z0 + 0.5f), stepM);
                    WorldKit.BoxMM(g, "NoseA", new Vector3(-3.2f, topA - 0.04f, z0 - 0.02f), new Vector3(-0.1f, topA + 0.005f, z0 + 0.04f), noseM, false);
                    float topB = y - 1.5f - (k + 1) * 0.1875f;
                    float z1 = 6f - 0.5f * k;
                    WorldKit.BoxMM(g, "StepB", new Vector3(0.1f, topB - 0.3f, z1 - 0.5f), new Vector3(3.2f, topB, z1), stepM);
                    WorldKit.BoxMM(g, "NoseB", new Vector3(0.1f, topB - 0.04f, z1 - 0.04f), new Vector3(3.2f, topB + 0.005f, z1 + 0.02f), noseM, false);
                }
                float ang = Mathf.Atan2(1.5f, 4f) * Mathf.Rad2Deg;
                WorldKit.Box(g, "UnderA", new Vector3(-1.65f, y - 0.75f - 0.38f, 4f), new Vector3(3.1f, 0.12f, 4.3f), M(Pal.H("#D7CBB6")), false, Quaternion.Euler(ang, 0, 0));
                WorldKit.Box(g, "UnderB", new Vector3(1.65f, y - 2.25f - 0.38f, 4f), new Vector3(3.1f, 0.12f, 4.3f), M(Pal.H("#D7CBB6")), false, Quaternion.Euler(-ang, 0, 0));
                // window on the back wall at the mid landing
                WorldKit.Box(g, "StairWindow", new Vector3(0, y - 1.5f + 1.5f, 8.19f), new Vector3(1.6f, 1.2f, 0.04f), MaterialLibrary.Emissive(Pal.H("#BFE3F2"), 1.1f), false);
                WorldKit.Box(g, "StairWindowBars", new Vector3(0, y - 1.5f + 1.5f, 8.15f), new Vector3(1.6f, 0.05f, 0.03f), M(Pal.H("#333333")), false);
                WorldKit.PointLight(g, "StairLight", new Vector3(0, y - 1.5f + 2.4f, 7.2f), Pal.H("#FFE1B0"), 1.6f, 7f);
                // wooden handrail along the outer walls
                WorldKit.Box(g, "RailA", new Vector3(-3.12f, y - 0.75f + 0.9f, 4f), new Vector3(0.08f, 0.08f, 4.3f), M(Pal.Wood, 0.5f), false, Quaternion.Euler(ang, 0, 0));
                WorldKit.Box(g, "RailB", new Vector3(3.12f, y - 2.25f + 0.9f, 4f), new Vector3(0.08f, 0.08f, 4.3f), M(Pal.Wood, 0.5f), false, Quaternion.Euler(-ang, 0, 0));
            }
        }

        static void Lobby(Transform root, Refs refs, Material wallM, Material wallLow, bool includeOutsideBackdrop)
        {
            var lb = WorldKit.Group(root, "Lobby");
            const float fz = -14.4f; // building front line
            WorldKit.BoxMM(lb, "FrontL", new Vector3(-9.4f, 0, fz), new Vector3(-1.3f, 3f, fz + 0.2f), wallM);
            WorldKit.BoxMM(lb, "FrontR", new Vector3(1.3f, 0, fz), new Vector3(9.4f, 3f, fz + 0.2f), wallM);
            WorldKit.BoxMM(lb, "FrontTop", new Vector3(-1.3f, 2.6f, fz), new Vector3(1.3f, 3f, fz + 0.2f), wallM);
            WorldKit.BoxMM(lb, "SideL", new Vector3(-9.4f, 0, fz), new Vector3(-9.2f, 3f, -3f), wallM);
            WorldKit.BoxMM(lb, "SideR", new Vector3(9.2f, 0, fz), new Vector3(9.4f, 3f, -3f), wallM);
            WorldKit.BoxMM(lb, "DadoL", new Vector3(-9.2f, 0, -14.2f), new Vector3(-9.18f, 1.2f, -3f), wallLow, false);
            WorldKit.BoxMM(lb, "DadoR", new Vector3(9.18f, 0, -14.2f), new Vector3(9.2f, 1.2f, -3f), wallLow, false);
            // open iron double doors
            var iron = MaterialLibrary.Get(Pal.H("#2B2B2B"), 0.6f, 0.5f);
            WorldKit.Box(lb, "GateL", new Vector3(-1.85f, 1.2f, -13.7f), new Vector3(0.06f, 2.4f, 1.1f), iron, true);
            WorldKit.Box(lb, "GateR", new Vector3(1.85f, 1.2f, -13.7f), new Vector3(0.06f, 2.4f, 1.1f), iron, true);
            // bawab's bench (dikka) + tea
            var bench = MaterialLibrary.Textured("wood", Pal.H("#8B5A33"), new Vector2(2, 1));
            WorldKit.Box(lb, "Dikka", new Vector3(-6.5f, 0.25f, -13.6f), new Vector3(2.4f, 0.5f, 0.8f), bench, true);
            WorldKit.Box(lb, "DikkaCushion", new Vector3(-6.5f, 0.55f, -13.6f), new Vector3(2.3f, 0.1f, 0.7f), M(Pal.H("#B71C1C")), false);
            WorldKit.Cyl(lb, "TeaGlass", new Vector3(-5.6f, 0.68f, -13.4f), 0.07f, 0.12f, MaterialLibrary.Emissive(Pal.H("#9C4A1A"), 0.3f), false);
            WorldKit.Box(lb, "Radio", new Vector3(-7.3f, 0.7f, -13.7f), new Vector3(0.4f, 0.25f, 0.15f), M(Pal.H("#4E342E")), false);
            refs.bawabSpot = WorldKit.Group(lb, "BawabSpot");
            refs.bawabSpot.localPosition = new Vector3(-4.8f, 0, -12.4f);
            for (int i = 0; i < 6; i++)
                WorldKit.Box(lb, "Mailbox", new Vector3(9.15f, 1.3f + (i / 3) * 0.4f, -11.5f + (i % 3) * 0.45f), new Vector3(0.1f, 0.35f, 0.4f), M(Pal.H("#6D7B5A"), 0.4f), false);
            WorldKit.Cyl(lb, "PlantPot", new Vector3(8.4f, 0.3f, -2.6f), 0.6f, 0.6f, M(Pal.Terracotta), true);
            WorldKit.Sphere(lb, "Plant", new Vector3(8.4f, 1.0f, -2.6f), new Vector3(1f, 1.1f, 1f), M(Pal.Green, 0.1f));
            WorldKit.PointLight(lb, "LobbyLight", new Vector3(0, 2.6f, -10f), Pal.H("#FFD9A0"), 2.4f, 10f);
            WorldKit.PointLight(lb, "LobbyLight2", new Vector3(0, 2.6f, -3.5f), Pal.H("#FFD9A0"), 2.0f, 9f);
            WorldKit.Sign(lb, "بسم الله ما شاء الله", new Vector3(0, 2.25f, -14.15f), Quaternion.identity, 2.4f, 0.5f, Pal.H("#0F5E63"), Pal.Gold, 0.04f);
            WorldKit.BoxMM(lb, "LobbyRug", new Vector3(-1.2f, 0f, -13.5f), new Vector3(1.2f, 0.02f, -5f), M(Pal.H("#7B1F1F")), false);

            // exterior facade details on the front line (windows of the lower flats + our apartment)
            var ext = WorldKit.Group(root, "Facade");
            var glass = M(Pal.Glass, 0.85f);
            var shutter = M(Pal.H("#2E6B4F"), 0.3f);
            for (int f = 1; f <= TopFloor; f++)
                for (int c = 0; c < 4; c++)
                {
                    float x = -6.75f + c * 4.5f;
                    if (f == TopFloor) continue; // our apartment has real openings
                    WorldKit.Box(ext, "Win", new Vector3(x, f * H + 1.5f, fz - 0.03f), new Vector3(1.1f, 1.4f, 0.06f), glass, false);
                    WorldKit.Box(ext, "ShutL", new Vector3(x - 0.8f, f * H + 1.5f, fz - 0.06f), new Vector3(0.5f, 1.4f, 0.05f), shutter, false);
                    WorldKit.Box(ext, "ShutR", new Vector3(x + 0.8f, f * H + 1.5f, fz - 0.06f), new Vector3(0.5f, 1.4f, 0.05f), shutter, false);
                }
            for (int f = 1; f <= TopFloor + 1; f++)
                WorldKit.Box(ext, "Cornice", new Vector3(0, f * H, fz - 0.08f), new Vector3(19f, 0.15f, 0.2f), M(Pal.H("#F0E2C8")), false);
            WorldKit.Sign(ext, "عمارة 17", new Vector3(0, 2.8f, fz - 0.1f), Quaternion.Euler(0, 180, 0), 1.3f, 0.4f, Pal.H("#1D4E89"), Color.white, 0.04f);

            // outside: sidewalk + street strip + facing buildings (skipped when embedded in Sharea Al-Mahatta Sandbox)
            if (!includeOutsideBackdrop) return;
            var outside = WorldKit.Group(root, "Outside");
            WorldKit.BoxMM(outside, "Sidewalk", new Vector3(-30, -0.3f, -20f), new Vector3(30, 0.0f, fz), MaterialLibrary.Textured("sidewalk", Color.white, new Vector2(20, 2)));
            WorldKit.BoxMM(outside, "Street", new Vector3(-30, -0.45f, -32f), new Vector3(30, -0.15f, -20f), MaterialLibrary.Textured("asphalt", Color.white, new Vector2(20, 4)));
            WorldKit.BoxMM(outside, "FarSidewalk", new Vector3(-30, -0.3f, -36f), new Vector3(30, 0f, -32f), MaterialLibrary.Textured("sidewalk", Color.white, new Vector2(20, 2)));
            WorldKit.Blocker(outside, "OutsideBlocker", new Vector3(0, 2, -18.5f), new Vector3(60, 4, 0.5f));
            WorldKit.Blocker(outside, "OutsideBlockerL", new Vector3(-10, 2, -16.5f), new Vector3(0.5f, 4, 4f));
            WorldKit.Blocker(outside, "OutsideBlockerR", new Vector3(10, 2, -16.5f), new Vector3(0.5f, 4, 4f));
            for (int i = 0; i < 6; i++)
                BuildingKit.Building(outside, "Opposite" + i, new Vector3(-25 + i * 10, 0, -36.5f), 0, 9.6f, 4 + (i % 3), 10, 300 + i,
                    i == 2 ? new BuildingKit.ShopSpec { sign = "بقالة الأمانة", signColor = Pal.H("#1565C0") } : null);
            BuildingKit.Building(outside, "WingL", new Vector3(-15, 0, fz), 180, 11f, 3, 8, 51, null, false);
            BuildingKit.Building(outside, "WingR", new Vector3(15, 0, fz), 180, 11f, 3, 8, 52, new BuildingKit.ShopSpec { sign = "مكوجي رِجل", signColor = Pal.H("#6A1B9A"), open = false }, false);
            BuildingKit.Minaret(outside, new Vector3(30, 0, -60), 26f);
            var tuk = LevelScaffold.Spawn("TukTuk_Red", () => PropBuilder.TukTuk("TukTuk_Red", Pal.H("#C62828")));
            tuk.transform.SetParent(outside, false); tuk.transform.position = new Vector3(-6, -0.15f, -23f); tuk.transform.rotation = Quaternion.Euler(0, 80, 0);
        }
        static void Apartment(Transform root, Refs refs, Material wallM, Material tiles)
        {
            float y = TopFloor * H;
            var ap = WorldKit.Group(root, "Apartment");
            var floorM = MaterialLibrary.Textured("tiles_green", Color.white, new Vector2(8, 5));
            var paint = MaterialLibrary.Textured("plaster", Pal.H("#F1E4C9"), new Vector2(4, 1));
            WorldKit.BoxMM(ap, "Floor", new Vector3(-9.2f, y - 0.2f, -14.2f), new Vector3(9.2f, y, -3.2f), floorM);
            WorldKit.BoxMM(ap, "WallL", new Vector3(-9.4f, y, -14.4f), new Vector3(-9.2f, y + H, -3f), paint);
            WorldKit.BoxMM(ap, "WallR", new Vector3(9.2f, y, -14.4f), new Vector3(9.4f, y + H, -3f), paint);
            // back wall with balcony door x[-7,-3] and a window x[4.5,6.5]
            WorldKit.BoxMM(ap, "BackA", new Vector3(-9.2f, y, -14.4f), new Vector3(-7f, y + H, -14.2f), paint);
            WorldKit.BoxMM(ap, "BackB", new Vector3(-3f, y, -14.4f), new Vector3(4.5f, y + H, -14.2f), paint);
            WorldKit.BoxMM(ap, "BackC", new Vector3(6.5f, y, -14.4f), new Vector3(9.2f, y + H, -14.2f), paint);
            WorldKit.BoxMM(ap, "BackLintel", new Vector3(-7f, y + 2.4f, -14.4f), new Vector3(-3f, y + H, -14.2f), paint);
            WorldKit.BoxMM(ap, "WinSill", new Vector3(4.5f, y, -14.4f), new Vector3(6.5f, y + 1.0f, -14.2f), paint);
            WorldKit.BoxMM(ap, "WinTop", new Vector3(4.5f, y + 2.4f, -14.4f), new Vector3(6.5f, y + H, -14.2f), paint);
            WorldKit.Box(ap, "WinBar", new Vector3(5.5f, y + 1.7f, -14.3f), new Vector3(0.05f, 1.4f, 0.05f), M(Pal.Wood), false);
            // kitchen partition
            WorldKit.BoxMM(ap, "KitchenWall", new Vector3(3f, y, -14.2f), new Vector3(3.2f, y + H, -10f), paint);
            WorldKit.Box(ap, "Skirting", new Vector3(0, y + 0.06f, -14.18f), new Vector3(18.4f, 0.12f, 0.03f), M(Pal.Wood), false);

            // door into the hallway: hinged panel
            var hinge = WorldKit.Group(ap, "AptDoorHinge");
            hinge.localPosition = new Vector3(-6.55f, y, -3.1f);
            var wood = MaterialLibrary.Textured("wood", Pal.H("#7A4A26"), new Vector2(1, 2));
            var panel = WorldKit.Box(hinge, "AptDoor", new Vector3(0.55f, 1.15f, 0), new Vector3(1.1f, 2.3f, 0.08f), wood, true);
            WorldKit.Sphere(hinge, "Knob", new Vector3(0.98f, 1.05f, -0.07f), Vector3.one * 0.09f, M(Pal.Gold, 0.8f));
            WorldKit.Sphere(hinge, "Knob2", new Vector3(0.98f, 1.05f, 0.07f), Vector3.one * 0.09f, M(Pal.Gold, 0.8f));
            WorldKit.Sign(hinge, "شقة 5", new Vector3(0.55f, 2.0f, 0.06f), Quaternion.identity, 0.6f, 0.22f, Pal.Gold, Pal.DarkBrown, 0.02f);
            refs.aptDoor = hinge;

            // ---- living room
            var rug = MaterialLibrary.Textured("rug", Color.white, new Vector2(1, 1));
            WorldKit.Box(ap, "Rug", new Vector3(-4.5f, y + 0.01f, -9.5f), new Vector3(5f, 0.02f, 4f), rug, false);
            // gilded "Louis" sofa set
            var fabric = M(Pal.H("#8E2430"), 0.25f);
            var gilt = MaterialLibrary.Get(Pal.Gold, 0.7f, 0.6f);
            WorldKit.Box(ap, "SofaBase", new Vector3(-4.5f, y + 0.25f, -13.2f), new Vector3(4.2f, 0.5f, 1.0f), fabric, true);
            WorldKit.Box(ap, "SofaBack", new Vector3(-4.5f, y + 0.85f, -13.65f), new Vector3(4.2f, 0.8f, 0.2f), fabric, false);
            WorldKit.Box(ap, "SofaGilt", new Vector3(-4.5f, y + 1.27f, -13.65f), new Vector3(4.4f, 0.08f, 0.24f), gilt, false);
            WorldKit.Box(ap, "SofaArmL", new Vector3(-6.7f, y + 0.55f, -13.2f), new Vector3(0.25f, 0.6f, 1.0f), gilt, false);
            WorldKit.Box(ap, "SofaArmR", new Vector3(-2.3f, y + 0.55f, -13.2f), new Vector3(0.25f, 0.6f, 1.0f), gilt, false);
            WorldKit.Box(ap, "Cushion1", new Vector3(-5.6f, y + 0.6f, -13.1f), new Vector3(1.3f, 0.2f, 0.8f), M(Pal.H("#A83240")), false);
            WorldKit.Box(ap, "Cushion2", new Vector3(-3.4f, y + 0.6f, -13.1f), new Vector3(1.3f, 0.2f, 0.8f), M(Pal.H("#A83240")), false);
            WorldKit.Box(ap, "Armchair", new Vector3(-8.2f, y + 0.3f, -10f), new Vector3(1.0f, 0.6f, 1.0f), fabric, true);
            WorldKit.Box(ap, "ArmchairBack", new Vector3(-8.65f, y + 0.9f, -10f), new Vector3(0.15f, 0.8f, 1.0f), fabric, false);
            // coffee table with a lace doily and a plate of oranges
            WorldKit.Box(ap, "CoffeeTable", new Vector3(-4.5f, y + 0.4f, -10.6f), new Vector3(1.8f, 0.08f, 0.9f), MaterialLibrary.Textured("wood", Pal.H("#A0703F"), Vector2.one), true);
            for (int i = 0; i < 4; i++)
                WorldKit.Box(ap, "TableLeg", new Vector3(-5.3f + (i % 2) * 1.6f, y + 0.2f, -10.95f + (i / 2) * 0.7f), new Vector3(0.07f, 0.4f, 0.07f), gilt, false);
            WorldKit.Cyl(ap, "Doily", new Vector3(-4.5f, y + 0.45f, -10.6f), 0.7f, 0.01f, M(Color.white), false);
            WorldKit.Cyl(ap, "FruitPlate", new Vector3(-4.5f, y + 0.47f, -10.6f), 0.4f, 0.03f, M(Pal.H("#E0E0E0"), 0.7f), false);
            for (int i = 0; i < 4; i++)
                WorldKit.Sphere(ap, "Orange", new Vector3(-4.6f + (i % 2) * 0.14f, y + 0.54f + (i / 2) * 0.08f, -10.62f + (i % 3) * 0.05f), Vector3.one * 0.12f, M(Pal.H("#F57C00")));
            // keys hidden on the sofa between the cushions
            var keys = WorldKit.Group(ap, "Keys");
            keys.localPosition = new Vector3(-4.5f, y + 0.72f, -13.0f);
            WorldKit.Cyl(keys, "Ring", Vector3.zero, 0.09f, 0.015f, MaterialLibrary.Get(Pal.H("#C0C0C0"), 0.8f, 0.9f));
            WorldKit.Box(keys, "Key1", new Vector3(0.07f, 0, 0.02f), new Vector3(0.12f, 0.015f, 0.03f), MaterialLibrary.Get(Pal.Gold, 0.8f, 0.9f), false);
            WorldKit.Box(keys, "Key2", new Vector3(-0.05f, 0, 0.06f), new Vector3(0.1f, 0.015f, 0.03f), MaterialLibrary.Get(Pal.H("#C0C0C0"), 0.8f, 0.9f), false, Quaternion.Euler(0, 40, 0));
            WorldKit.Box(keys, "Tag", new Vector3(0, 0, -0.08f), new Vector3(0.06f, 0.02f, 0.08f), M(Pal.Red), false);
            refs.keys = keys;
            // TV on a stand + old satellite receiver
            WorldKit.Box(ap, "TVStand", new Vector3(-1f, y + 0.35f, -3.7f), new Vector3(2.2f, 0.7f, 0.6f), MaterialLibrary.Textured("wood", Pal.H("#5A3A22"), Vector2.one), true);
            WorldKit.Box(ap, "TV", new Vector3(-1f, y + 1.15f, -3.65f), new Vector3(1.6f, 0.9f, 0.08f), M(Pal.H("#111111"), 0.8f), false);
            WorldKit.Box(ap, "TVScreen", new Vector3(-1f, y + 1.15f, -3.7f), new Vector3(1.5f, 0.8f, 0.02f), MaterialLibrary.Emissive(Pal.H("#3A6EA5"), 0.9f), false);
            WorldKit.Box(ap, "Receiver", new Vector3(-1.6f, y + 0.75f, -3.7f), new Vector3(0.4f, 0.08f, 0.3f), M(Pal.H("#222222")), false);
            // wall art
            WorldKit.Sign(ap, "ما شاء الله", new Vector3(-4.5f, y + 2.1f, -14.15f), Quaternion.identity, 1.6f, 0.6f, Pal.H("#0F5E63"), Pal.Gold, 0.05f);
            WorldKit.Box(ap, "Frame", new Vector3(-9.15f, y + 1.9f, -8f), new Vector3(0.05f, 0.8f, 1.1f), M(Pal.Gold, 0.6f), false);
            WorldKit.Box(ap, "Photo", new Vector3(-9.12f, y + 1.9f, -8f), new Vector3(0.03f, 0.65f, 0.95f), M(Pal.H("#C8A27A")), false);
            WorldKit.Cyl(ap, "Clock", new Vector3(1.5f, y + 2.3f, -14.15f), 0.5f, 0.05f, M(Color.white), false, Quaternion.Euler(90, 0, 0));
            WorldKit.Box(ap, "ClockHand", new Vector3(1.5f, y + 2.38f, -14.1f), new Vector3(0.03f, 0.18f, 0.02f), M(Pal.H("#111111")), false);
            // dining table with plastic tablecloth
            WorldKit.Box(ap, "DiningTable", new Vector3(0.5f, y + 0.75f, -7f), new Vector3(1.6f, 0.08f, 1.0f), M(Pal.H("#F5F5F0"), 0.85f), true);
            for (int i = 0; i < 4; i++) WorldKit.Box(ap, "DLeg", new Vector3(-0.2f + (i % 2) * 1.4f, y + 0.37f, -7.4f + (i / 2) * 0.8f), new Vector3(0.07f, 0.74f, 0.07f), M(Pal.Wood), false);
            for (int i = 0; i < 4; i++) WorldKit.Box(ap, "Chair", new Vector3(-0.6f + (i % 2) * 2.2f, y + 0.45f, -7.4f + (i / 2) * 0.8f), new Vector3(0.45f, 0.9f, 0.45f), M(Pal.Wood), true);
            // chandelier
            WorldKit.Cyl(ap, "ChandelierStem", new Vector3(-4.5f, y + 2.75f, -9.5f), 0.05f, 0.5f, gilt, false);
            WorldKit.Sphere(ap, "Chandelier", new Vector3(-4.5f, y + 2.4f, -9.5f), new Vector3(0.7f, 0.35f, 0.7f), MaterialLibrary.Emissive(Pal.H("#FFE3A3"), 2.2f));
            WorldKit.PointLight(ap, "LivingLight", new Vector3(-4.5f, y + 2.2f, -9.5f), Pal.H("#FFD49A"), 3f, 12f, true);

            // ---- kitchen
            var counter = M(Pal.H("#E0E0DA"), 0.5f);
            WorldKit.Box(ap, "Counter", new Vector3(8.6f, y + 0.45f, -11.5f), new Vector3(1.0f, 0.9f, 5f), M(Pal.H("#7A5236")), true);
            WorldKit.Box(ap, "CounterTop", new Vector3(8.6f, y + 0.92f, -11.5f), new Vector3(1.1f, 0.06f, 5.1f), counter, false);
            WorldKit.Box(ap, "Stove", new Vector3(8.6f, y + 0.97f, -12.5f), new Vector3(0.9f, 0.06f, 0.9f), M(Pal.H("#2B2B2B"), 0.6f), false);
            for (int i = 0; i < 4; i++) WorldKit.Cyl(ap, "Burner", new Vector3(8.4f + (i % 2) * 0.4f, y + 1.01f, -12.7f + (i / 2) * 0.4f), 0.18f, 0.02f, M(Pal.H("#555555")), false);
            WorldKit.Cyl(ap, "Pot", new Vector3(8.4f, y + 1.15f, -12.7f), 0.35f, 0.3f, MaterialLibrary.Get(Pal.H("#B0B0B0"), 0.8f, 0.8f), false);
            WorldKit.Cyl(ap, "Kettle", new Vector3(8.8f, y + 1.1f, -12.3f), 0.22f, 0.22f, M(Pal.H("#C62828"), 0.6f), false);
            WorldKit.Box(ap, "Sink", new Vector3(8.6f, y + 0.94f, -10.3f), new Vector3(0.7f, 0.04f, 0.9f), MaterialLibrary.Get(Pal.H("#C0C0C0"), 0.9f, 0.8f), false);
            WorldKit.Box(ap, "Fridge", new Vector3(8.5f, y + 0.95f, -8.6f), new Vector3(1.0f, 1.9f, 0.9f), M(Pal.H("#F2F2EE"), 0.6f), true);
            WorldKit.Box(ap, "FridgeHandle", new Vector3(7.98f, y + 1.2f, -8.3f), new Vector3(0.04f, 0.6f, 0.04f), M(Pal.H("#9E9E9E")), false);
            WorldKit.Box(ap, "UpperCabinet", new Vector3(8.95f, y + 2.2f, -11.5f), new Vector3(0.5f, 0.8f, 5f), M(Pal.H("#8D6E52")), false);
            WorldKit.Box(ap, "KitchenTable", new Vector3(5.5f, y + 0.4f, -12.3f), new Vector3(1.2f, 0.06f, 0.8f), M(Pal.H("#F5F5F0"), 0.6f), true);
            WorldKit.Box(ap, "Breadbasket", new Vector3(5.5f, y + 0.5f, -12.3f), new Vector3(0.45f, 0.12f, 0.3f), M(Pal.H("#C79A5B")), false);
            WorldKit.PointLight(ap, "KitchenLight", new Vector3(6, y + 2.6f, -11.5f), Pal.H("#FFF0D0"), 2.5f, 9f);
            refs.momSpot = WorldKit.Group(ap, "MomSpot");
            refs.momSpot.localPosition = new Vector3(7.2f, y, -11.4f);

            // ---- balcony
            var bal = WorldKit.Group(ap, "Balcony");
            WorldKit.BoxMM(bal, "BalconySlab", new Vector3(-7.4f, y - 0.2f, -16.4f), new Vector3(-2.6f, y, -14.2f), MaterialLibrary.Textured("tiles", Color.white, new Vector2(3, 1)));
            WorldKit.BoxMM(bal, "ParapetF", new Vector3(-7.4f, y, -16.6f), new Vector3(-2.6f, y + 1.0f, -16.4f), paint);
            WorldKit.BoxMM(bal, "ParapetL", new Vector3(-7.6f, y, -16.6f), new Vector3(-7.4f, y + 1.0f, -14.2f), paint);
            WorldKit.BoxMM(bal, "ParapetR", new Vector3(-2.6f, y, -16.6f), new Vector3(-2.4f, y + 1.0f, -14.2f), paint);
            WorldKit.Blocker(bal, "BalconyBlocker", new Vector3(-5f, y + 1.5f, -16.5f), new Vector3(5.2f, 3f, 0.3f));
            WorldKit.Box(bal, "Line", new Vector3(-5f, y + 1.9f, -16.1f), new Vector3(4.6f, 0.02f, 0.02f), M(Pal.H("#DDDDDD")), false);
            Color[] cl = { Pal.H("#E53935"), Pal.H("#1E88E5"), Pal.H("#FDD835"), Pal.H("#FFFFFF"), Pal.H("#8E24AA") };
            for (int i = 0; i < 5; i++) WorldKit.Box(bal, "Laundry", new Vector3(-6.7f + i * 0.85f, y + 1.55f, -16.1f), new Vector3(0.55f, 0.7f, 0.02f), M(cl[i], 0.1f), false);
            for (int i = 0; i < 3; i++)
            {
                WorldKit.Cyl(bal, "Pot", new Vector3(-7f + i * 0.6f, y + 0.2f, -14.6f), 0.35f, 0.4f, M(Pal.Terracotta), false);
                WorldKit.Sphere(bal, "Basil", new Vector3(-7f + i * 0.6f, y + 0.55f, -14.6f), new Vector3(0.45f, 0.4f, 0.45f), M(Pal.H("#4C8C3A"), 0.1f));
            }
            WorldKit.Box(bal, "ChairBal", new Vector3(-3.3f, y + 0.4f, -15.5f), new Vector3(0.5f, 0.8f, 0.5f), M(Pal.H("#1565C0"), 0.4f), true);
        }
    }
}
