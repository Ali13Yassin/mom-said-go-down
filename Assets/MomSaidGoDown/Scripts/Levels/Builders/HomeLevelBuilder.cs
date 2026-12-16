using UnityEngine;

namespace MomGame
{
    /// <summary>Builds Level 1 (leaving home) and Level 5 (final inspection) in the family building.</summary>
    public static class HomeLevelBuilder
    {
        public static void Build(int level)
        {
            var root = new GameObject("Level0" + level).transform;
            var env = WorldKit.Group(root, "Environment");
            var dyn = WorldKit.Group(root, "Dynamic");
            LevelScaffold.Environment(root, LevelScaffold.Interior, "Home" + level);
            var refs = ApartmentBuilder.Build(env);

            // ---- interactables
            var keys = refs.keys.gameObject.AddComponent<EventInteractable>();
            keys.id = "keys"; keys.prompt = "دوّر بين المخدات"; keys.radius = 2.0f; keys.focusOffset = Vector3.zero; keys.sound = "pickup";
            if (level == 5) keys.gameObject.SetActive(false);

            var door = refs.aptDoor.gameObject.AddComponent<EventInteractable>();
            door.id = "apt_door"; door.prompt = "افتح باب الشقة"; door.radius = 2.2f; door.focusOffset = new Vector3(0.55f, 1.1f, 0); door.sound = "door";

            var elevTop = refs.elevatorTop.gameObject.AddComponent<EventInteractable>();
            elevTop.id = "elevator"; elevTop.prompt = "اطلب الأسانسير"; elevTop.radius = 2.2f; elevTop.focusOffset = Vector3.zero; elevTop.sound = "click";
            var elevGround = refs.elevatorGround.gameObject.AddComponent<EventInteractable>();
            elevGround.id = "elevator0"; elevGround.prompt = "اطلب الأسانسير"; elevGround.radius = 2.2f; elevGround.focusOffset = Vector3.zero; elevGround.sound = "click";
            if (level == 1) elevGround.interactable = false;

            // ---- NPCs
            var mom = LevelScaffold.NPC(dyn, "Mom", CharacterBuilder.MomStyle, "ماما", refs.momSpot.position, -90f, "mom", level == 1 ? "mom_list" : null, null, true);
            var bawab = LevelScaffold.NPC(dyn, "Bawab", CharacterBuilder.BawabStyle, "عم عبده", refs.bawabSpot.position, 60f, "bawab", level == 1 ? "bawab_l1" : "bawab_l5");
            var kid = LevelScaffold.NPC(dyn, "Kid", CharacterBuilder.KidStyle, "كريم", new Vector3(-2.4f, 6f, -1.6f), 50f, "kid", "kid_l1");
            var ball = WorldKit.Sphere(dyn, "Football", new Vector3(-2f, 6.25f, -1f), new Vector3(0.42f, 0.42f, 0.42f), MaterialLibrary.Get(Color.white, 0.5f));
            for (int i = 0; i < 6; i++)
            {
                var d = Quaternion.Euler(i * 60, i * 47, 0) * Vector3.forward * 0.19f;
                WorldKit.Sphere(ball.transform, "Patch", d / 0.42f, Vector3.one * 0.3f, MaterialLibrary.Get(Pal.H("#111111"), 0.5f));
            }
            var kb = ball.AddComponent<KickBall>();
            kb.id = "ball"; kb.a = new Vector3(-2.0f, 6.25f, -1.0f); kb.b = new Vector3(2.5f, 6.25f, 1.8f); kb.kid = kid; kb.radius = 2.6f; kb.focusOffset = Vector3.zero;

            NPCController neighbor;
            GameObject blocker = null;
            if (level == 1)
            {
                neighbor = LevelScaffold.NPC(dyn, "UmSayed", CharacterBuilder.UmSayedStyle, "أم سيد", new Vector3(0.2f, 4.5f, 7.1f), 225f, "neighbor", "neighbor_l1");
                // laundry basket she is carrying
                WorldKit.Box(neighbor.transform, "LaundryBasket", new Vector3(0, 1.0f, 0.45f), new Vector3(0.7f, 0.4f, 0.45f), MaterialLibrary.Get(Pal.H("#1E88E5"), 0.4f), false);
                WorldKit.Box(neighbor.transform, "Clothes", new Vector3(0, 1.25f, 0.45f), new Vector3(0.6f, 0.15f, 0.4f), MaterialLibrary.Get(Pal.H("#F48FB1"), 0.1f), false);
                blocker = WorldKit.Blocker(dyn, "NeighborBlocker", new Vector3(0.1f, 5.8f, 7.1f), new Vector3(1.6f, 2.6f, 2.4f));
            }
            else
            {
                neighbor = LevelScaffold.NPC(dyn, "UmSayed", CharacterBuilder.UmSayedStyle, "أم سيد", new Vector3(-6f, 3f, -2.2f), 180f, "neighbor", "neighbor_l5");
            }

            // ---- floor 4: movers' furniture barricade across the landing -> jump over it (platforming)
            if (level == 1)
            {
                float fy = 4 * ApartmentBuilder.H;
                var bar = WorldKit.Group(dyn, "FurnitureBarricade");
                var carton = MaterialLibrary.Get(Pal.H("#B98A55"), 0.2f);
                for (int i = 0; i < 6; i++)
                {
                    float z = -2.6f + i * 0.85f;
                    float h = 0.62f + (i % 2) * 0.1f;
                    WorldKit.Box(bar, "Carton", new Vector3((i % 2) * 0.08f, fy + h * 0.5f, z), new Vector3(0.8f, h, 0.8f), carton, true);
                    WorldKit.Box(bar, "Tape", new Vector3((i % 2) * 0.08f, fy + h + 0.005f, z), new Vector3(0.12f, 0.01f, 0.82f), MaterialLibrary.Get(Pal.H("#8D6E3C")), false);
                }
                WorldKit.Box(bar, "Mattress", new Vector3(0f, fy + 1.25f, 1.6f), new Vector3(0.25f, 1.0f, 1.0f), MaterialLibrary.Get(Pal.H("#E1F5FE"), 0.1f), false, Quaternion.Euler(0, 0, 8));
                WorldKit.Sign(bar, "عفش جديد! اتنطط بالراحة", new Vector3(-0.5f, fy + 1.6f, 0.1f), Quaternion.Euler(0, -90, 0), 1.7f, 0.36f, Pal.H("#FFF59D"), Pal.DarkBrown, 0.02f);
                var mover = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[2], shirt = Pal.H("#5D4037"), outfit = Outfit.Galabeya, hairStyle = HairStyle.Bald, mustache = true, belly = 1.2f }, "عامل العفش", new Vector3(2.0f, fy, -1.8f), -90, "mover", null,
                    new[] { "معلش يا أستاذ! العفش سادد السلم... اتنطط من فوقه (Space).", "شيل معانا لو فاضي! ... بهزر، عدّي." });
                mover.lookRadius = 8f;
                WorldKit.AddTrigger<TriggerZone>(dyn, "T_floor4", new Vector3(1.8f, fy + 1f, 0.8f), new Vector3(2.4f, 2f, 3.2f)).id = "floor4";
            }

            // ---- triggers
            WorldKit.AddTrigger<TriggerZone>(dyn, "T_hallway3", new Vector3(0, ApartmentBuilder.TopY + 1f, -1.6f), new Vector3(18f, 2f, 2.8f)).id = "hallway3";
            WorldKit.AddTrigger<TriggerZone>(dyn, "T_floor2", new Vector3(0, 7f, 1.2f), new Vector3(6f, 2f, 2.4f)).id = "floor2";
            WorldKit.AddTrigger<TriggerZone>(dyn, "T_neighbor", new Vector3(-1.5f, 5.6f, 4.9f), new Vector3(3f, 2.2f, 2.6f)).id = "neighbor_zone";
            WorldKit.AddTrigger<TriggerZone>(dyn, "T_lobby", new Vector3(0, 1f, -0.5f), new Vector3(6f, 2f, 5f)).id = "lobby";
            WorldKit.AddTrigger<TriggerZone>(dyn, "T_exit", new Vector3(0, 1f, -15.9f), new Vector3(3f, 2f, 2.4f)).id = "exit";
            WorldKit.AddTrigger<TriggerZone>(dyn, "T_apartment", new Vector3(0, ApartmentBuilder.TopY + 1f, -8.5f), new Vector3(18f, 2f, 10f)).id = "apartment";

            // ---- player, camera, manager
            Vector3 spawn = level == 1 ? refs.spawnApartment : refs.spawnLobby;
            float yaw = level == 1 ? 90f : 0f;
            var player = LevelScaffold.Player(dyn, spawn, yaw);
            LevelScaffold.CameraRig(root, player.transform);
            LevelManager lm;
            if (level == 1)
            {
                lm = LevelScaffold.Manager<Level01Director>(root, 1, spawn, yaw, true, "amb_home");
                var d = (Level01Director)lm.director;
                d.mom = mom; d.kid = kid; d.neighbor = neighbor; d.bawab = bawab; d.neighborBlocker = blocker; d.doorHinge = refs.aptDoor; d.keys = refs.keys.gameObject;
                d.hallLight = env.Find("ApartmentBuilding/Floor3/HallLight")?.GetComponent<Light>();
            }
            else
            {
                lm = LevelScaffold.Manager<Level05Director>(root, 5, spawn, yaw, true, "amb_home");
                var d = (Level05Director)lm.director;
                d.mom = mom; d.bawab = bawab; d.doorHinge = refs.aptDoor;
            }
        }
    }
}
