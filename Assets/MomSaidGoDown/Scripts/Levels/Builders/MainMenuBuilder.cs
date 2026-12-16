using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MomGame
{
    /// <summary>Main menu backdrop: the family's street, mom waving from the balcony, a parked tuk-tuk.</summary>
    public static class MainMenuBuilder
    {
        public static void Build()
        {
            var root = new GameObject("MainMenu").transform;
            var env = WorldKit.Group(root, "Environment");
            var dyn = WorldKit.Group(root, "Dynamic");
            var look = LevelScaffold.Daylight;
            look.sunEuler = new Vector3(28, 120, 0); look.sun = Pal.H("#FFC98A"); look.sunIntensity = 1.5f;
            LevelScaffold.Environment(root, look, "Menu");

            StreetKit.RoadZ(env, -4, 4, -40, 60);
            StreetKit.Sidewalk(env, new Vector3(4, 0, -40), new Vector3(8, 0, 60));
            StreetKit.Sidewalk(env, new Vector3(-8, 0, -40), new Vector3(-4, 0, 60));
            BuildingKit.Building(env, "HomeBuilding", new Vector3(8, 0, 6), -90, 12, 4, 10, 17, null, true);
            StreetKit.Row(env, new Vector3(8, 0, 12), Vector3.forward, 48, -90, 31, new Dictionary<float, BuildingKit.ShopSpec> { { 4f, new BuildingKit.ShopSpec { sign = "فرن العيش البلدي", signColor = Pal.H("#8D4A1E") } } });
            StreetKit.Row(env, new Vector3(8, 0, -40), Vector3.forward, 40, -90, 32);
            StreetKit.Row(env, new Vector3(-8, 0, -40), Vector3.forward, 100, 90, 33, new Dictionary<float, BuildingKit.ShopSpec> { { 44f, new BuildingKit.ShopSpec { sign = "سوبر ماركت الخير", signColor = Pal.H("#2E7D32") } } });
            BuildingKit.Minaret(env, new Vector3(-24, 0, 40), 30f);
            StreetKit.Furniture(env, new Vector3(4.6f, 0.15f, -30), new Vector3(4.6f, 0.15f, 50), 91);
            StreetKit.Furniture(env, new Vector3(-4.6f, 0.15f, -30), new Vector3(-4.6f, 0.15f, 50), 92);

            // mom waving from a balcony of the home building (3rd floor)
            WorldKit.Box(env, "MomBalcony", new Vector3(7.0f, 3.6f + 2 * 3f + 0.05f, 6f), new Vector3(1.6f, 0.16f, 2.4f), MaterialLibrary.Get(Pal.Concrete), false);
            WorldKit.Box(env, "MomBalconyWall", new Vector3(6.25f, 3.6f + 2 * 3f + 0.55f, 6f), new Vector3(0.1f, 0.9f, 2.4f), MaterialLibrary.Get(Pal.Beige), false);
            var mom = LevelScaffold.NPC(dyn, "Mom", CharacterBuilder.MomStyle, "ماما", new Vector3(7.1f, 3.6f + 6f + 0.12f, 6f), -90, "mom_menu", null, null, true, NPCMode.Idle, false);
            mom.waveAtPlayer = true; mom.lookAtPlayer = false; mom.lookRadius = 100f;
            var hero = CharacterBuilder.Build("HeroMenu", CharacterBuilder.PlayerStyle());
            hero.transform.SetParent(dyn, false); hero.transform.position = new Vector3(5.2f, 0.15f, 3f); hero.transform.rotation = Quaternion.Euler(0, 120, 0);
            hero.GetComponent<CharacterRig>().SetExpression("surprised", 9999f);
            var tuk = LevelScaffold.Spawn("TukTuk_Red", () => PropBuilder.TukTuk("TukTuk_Red", Pal.H("#C62828")));
            tuk.transform.SetParent(dyn, false); tuk.transform.position = new Vector3(2f, 0, 0f); tuk.transform.rotation = Quaternion.Euler(0, 15, 0);
            var bawab = LevelScaffold.NPC(dyn, "Bawab", CharacterBuilder.BawabStyle, "عم عبده", new Vector3(6.6f, 0.15f, 8.6f), -120, "bawab_menu", null, null, false, NPCMode.Idle, false);
            bawab.lookAtPlayer = false;
            for (int i = 0; i < 5; i++) StreetKit.Pedestrian(dyn, new Vector3(i % 2 == 0 ? 6f : -6f, 0.15f, 14f + i * 7f), 1300 + i, NPCMode.Wander, 4f);
            StreetKit.Vehicle(dyn, 1, new Vector3(-1.6f, 0, 58), new Vector3(-1.6f, 0, -38), 6f, 0.2f, 21);
            StreetKit.Vehicle(dyn, 4, new Vector3(1.6f, 0, -38), new Vector3(1.6f, 0, 58), 5f, 0.6f, 22);

            // camera on a slowly swinging pivot
            var pivot = WorldKit.Group(root, "CameraPivot");
            pivot.position = new Vector3(4f, 1.5f, 6f);
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(pivot, false);
            camGo.transform.localPosition = new Vector3(-9.5f, 2.2f, -8.5f);
            camGo.transform.LookAt(pivot.position + new Vector3(2.5f, 3.2f, 0));
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 55f; cam.farClipPlane = 300f;
            camGo.AddComponent<AudioListener>();
            var data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            var ctl = new GameObject("MainMenuController").AddComponent<MainMenuController>();
            ctl.transform.SetParent(root, false);
            ctl.cameraPivot = pivot;
        }
    }
}
