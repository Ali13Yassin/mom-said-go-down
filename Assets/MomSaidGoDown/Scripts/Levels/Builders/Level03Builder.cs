using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    /// <summary>Level 3 - السوبر ماركت: aisles, fridges, look-alike products, cashier.</summary>
    public static class Level03Builder
    {
        static Material M(Color c, float s = 0.3f) => MaterialLibrary.Get(c, s);
        const float W = 16f, D = 34f, HGT = 4.8f;

        public static void Build()
        {
            var root = new GameObject("Level03").transform;
            var env = WorldKit.Group(root, "Environment");
            var dyn = WorldKit.Group(root, "Dynamic");
            var look = LevelScaffold.Interior;
            look.exposure = 0.35f;
            LevelScaffold.Environment(root, look, "Market");

            // shell
            WorldKit.BoxMM(env, "Floor", new Vector3(-W, -0.3f, -6f), new Vector3(W, 0f, D), MaterialLibrary.Textured("granito", Pal.H("#F2EEE6"), new Vector2(10, 14)));
            WorldKit.BoxMM(env, "Ceiling", new Vector3(-W, HGT, 0), new Vector3(W, HGT + 0.3f, D), M(Pal.H("#F4F1EA")));
            var wall = MaterialLibrary.Textured("plaster", Pal.H("#F7E7C4"), new Vector2(6, 2));
            WorldKit.BoxMM(env, "WallL", new Vector3(-W - 0.2f, 0, 0), new Vector3(-W, HGT, D), wall);
            WorldKit.BoxMM(env, "WallR", new Vector3(W, 0, 0), new Vector3(W + 0.2f, HGT, D), wall);
            WorldKit.BoxMM(env, "WallBack", new Vector3(-W, 0, D), new Vector3(W, HGT, D + 0.2f), wall);
            WorldKit.BoxMM(env, "FrontL", new Vector3(-W, 0, -0.2f), new Vector3(-2.2f, HGT, 0), M(Pal.H("#2E7D32")));
            WorldKit.BoxMM(env, "FrontR", new Vector3(2.2f, 0, -0.2f), new Vector3(W, HGT, 0), M(Pal.H("#2E7D32")));
            WorldKit.BoxMM(env, "FrontTop", new Vector3(-2.2f, 2.8f, -0.2f), new Vector3(2.2f, HGT, 0), M(Pal.H("#2E7D32")));
            WorldKit.Box(env, "ShopWindowL", new Vector3(-7f, 1.6f, -0.22f), new Vector3(8f, 2.2f, 0.04f), MaterialLibrary.Emissive(Pal.H("#CDEBF5"), 0.4f), false);
            WorldKit.Box(env, "ShopWindowR", new Vector3(7f, 1.6f, -0.22f), new Vector3(8f, 2.2f, 0.04f), MaterialLibrary.Emissive(Pal.H("#CDEBF5"), 0.4f), false);
            WorldKit.Box(env, "Stripe", new Vector3(0, 1.2f, D - 0.01f), new Vector3(2 * W, 0.3f, 0.02f), M(Pal.H("#F9A825")), false);
            // outside strip
            WorldKit.BoxMM(env, "OutsideWalk", new Vector3(-W, -0.3f, -6f), new Vector3(W, 0.02f, -0.2f), MaterialLibrary.Textured("sidewalk", Color.white, new Vector2(10, 3)));
            WorldKit.Blocker(env, "OutsideBlock", new Vector3(0, 2, -2.5f), new Vector3(2 * W, 4, 0.5f));
            BuildingKit.Building(env, "Opposite", new Vector3(0, 0, -14f), 0, 30f, 5, 8, 77, new BuildingKit.ShopSpec { sign = "صيدلية", signColor = Pal.H("#2E7D32") });

            // ceiling lights
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 3; j++)
                {
                    var p = new Vector3(-9f + i * 6f, HGT - 0.1f, 8f + j * 9f);
                    WorldKit.Box(env, "Fluorescent", p, new Vector3(0.3f, 0.06f, 3f), MaterialLibrary.Emissive(Pal.H("#F4FBFF"), 2.5f), false);
                    WorldKit.PointLight(env, "ShopLight", p + Vector3.down * 0.4f, Pal.H("#F6F2E8"), 2.2f, 13f, i == 1 && j == 1);
                }
            WorldKit.Sign(env, "سوبر ماركت الخير", new Vector3(-7.5f, 3.6f, 0.05f), Quaternion.identity, 4.5f, 0.8f, Pal.H("#2E7D32"), Pal.Gold);
            WorldKit.Sign(env, "عروض النهارده!", new Vector3(W - 0.05f, 2.8f, 10f), Quaternion.Euler(0, -90, 0), 2.6f, 0.7f, Pal.H("#C62828"), Color.white);
            WorldKit.Sign(env, "خليك في حالك... واشتري اللي ماما قالت عليه", new Vector3(-W + 0.05f, 2.8f, 14f), Quaternion.Euler(0, 90, 0), 4.5f, 0.6f, Pal.H("#1565C0"), Color.white, 0.05f, true, 0.45f);

            var slots = new List<ProductPickup>();
            var rng = new System.Random(11);
            // aisles: shelf units along z at these x positions
            float[] xs = { -12f, -7.5f, -3f, 1.5f, 6f, 10.5f };
            string[] aisleSigns = { "مكرونة ودقيق", "شاي وقهوة", "زيوت وعصاير", "حلويات ومنظفات", "سكر ورز وملح", "سمنة ومعلبات" };
            for (int a = 0; a < xs.Length; a++)
            {
                ShelfUnit(env, new Vector3(xs[a], 0, 17f), 14f, rng);
                WorldKit.Sign(env, aisleSigns[a], new Vector3(xs[a], 3.7f, 9.6f), Quaternion.Euler(0, 180, 0), 2.6f, 0.55f, Pal.H("#F9A825"), Pal.DarkBrown, 0.04f);
                WorldKit.Cyl(env, "SignWire", new Vector3(xs[a], 4.3f, 9.6f), 0.02f, 0.8f, Pal.H("#777777"));
            }
            // product slots: (product, x face, side(+1 = east face), shelf level, z)
            // look-alikes sit side by side; the "wrong" tea waits near the entrance, the right one at the back
            slots.Add(Slot(dyn, "sugar", 6f, -1, 1, 15f));
            slots.Add(Slot(dyn, "salt", 6f, -1, 1, 16.7f));
            slots.Add(Slot(dyn, "rice", 6f, -1, 2, 20f));
            slots.Add(Slot(dyn, "pasta", -12f, 1, 0, 20f));
            slots.Add(Slot(dyn, "tea_nakhla", -7.5f, 1, 1, 12f));
            slots.Add(Slot(dyn, "tea_falaha", -7.5f, 1, 1, 22f));
            slots.Add(Slot(dyn, "oil", -3f, -1, 1, 14f));
            slots.Add(Slot(dyn, "juice", -3f, 1, 2, 12f));
            slots.Add(Slot(dyn, "ghee", 10.5f, 1, 2, 21f));
            slots.Add(Slot(dyn, "chips", 1.5f, -1, 1, 12.5f));
            slots.Add(Slot(dyn, "soap", 1.5f, 1, 1, 18f));

            // fridges along the back wall
            for (int f = 0; f < 6; f++) Fridge(env, new Vector3(-12.5f + f * 5f, 0, D - 0.6f));
            WorldKit.Sign(env, "ألبان", new Vector3(0, 3.6f, D - 0.05f), Quaternion.identity, 2f, 0.6f, Pal.H("#1565C0"), Color.white);
            slots.Add(FridgeSlot(dyn, "milk_red", -11.5f));
            slots.Add(FridgeSlot(dyn, "cheese", -2.5f));
            slots.Add(FridgeSlot(dyn, "milk_blue", 12f));
            var butter = FridgeSlot(dyn, "butter", 3f);
            butter.unavailable = true;
            slots.Add(butter);

            // baskets at the entrance
            var bstack = WorldKit.Group(dyn, "BasketStack");
            bstack.position = new Vector3(3.6f, 0.4f, 2.2f);
            for (int i = 0; i < 4; i++) { var b = PropBuilder.Basket(bstack); b.transform.localPosition = new Vector3(0, i * 0.08f, 0); }
            var basketI = bstack.gameObject.AddComponent<EventInteractable>();
            basketI.id = "baskets"; basketI.prompt = "خد سلة"; basketI.radius = 2.2f; basketI.focusOffset = Vector3.zero; basketI.sound = "pickup";

            // checkout counter
            WorldKit.Box(env, "Counter", new Vector3(-7.5f, 0.5f, 3.4f), new Vector3(5f, 1f, 1f), M(Pal.H("#8D6E63")), true);
            WorldKit.Box(env, "CounterTop", new Vector3(-7.5f, 1.02f, 3.4f), new Vector3(5.1f, 0.05f, 1.1f), M(Pal.H("#ECEFF1"), 0.6f), false);
            WorldKit.Box(env, "Register", new Vector3(-8.5f, 1.25f, 3.3f), new Vector3(0.6f, 0.4f, 0.5f), M(Pal.H("#263238"), 0.5f), false);
            WorldKit.Box(env, "RegisterScreen", new Vector3(-8.5f, 1.5f, 3.6f), new Vector3(0.4f, 0.2f, 0.03f), MaterialLibrary.Emissive(Pal.H("#76FF03"), 1.2f), false);
            WorldKit.Box(env, "GumRack", new Vector3(-5.4f, 1.3f, 3.8f), new Vector3(0.6f, 0.5f, 0.2f), M(Pal.H("#E53935")), false);
            WorldKit.Sign(env, "الحساب هنا", new Vector3(-7.5f, 2.9f, 4.2f), Quaternion.identity, 2f, 0.5f, Pal.H("#C62828"), Color.white);
            var cashier = LevelScaffold.NPC(dyn, "Cashier", CharacterBuilder.ShopkeeperStyle, "المعلم سيد", new Vector3(-7.5f, 0, 2.3f), 0, "cashier", null, null, false);
            cashier.GetComponent<NPCInteraction>().prompt = "ادفع الحساب";
            cashier.GetComponent<NPCInteraction>().radius = 3.2f;
            cashier.GetComponent<NPCInteraction>().focusOffset = new Vector3(0, 1.2f, 1.2f);

            // clerk near the fridges + shoppers with trolleys
            var clerk = LevelScaffold.NPC(dyn, null, () => new CharacterStyle { skin = Pal.Skins[3], shirt = Pal.H("#2E7D32"), outfit = Outfit.Apron, hairStyle = HairStyle.Short }, "ممدوح", new Vector3(1f, 0, D - 2.6f), 180, "clerk", null,
                new[] { "أي خدمة يا باشا؟ اللبن في التلاجة اللي على الشمال.", "الزبدة؟ خلصت من الصبح!" });
            float[] aisleMid = { -9.75f, -5.25f, -0.75f, 3.75f, 8.25f, 13.5f };
            for (int i = 0; i < 6; i++)
            {
                var s = StreetKit.Pedestrian(dyn, new Vector3(aisleMid[i], 0, 12f + (i % 3) * 4f), 900 + i, NPCMode.Patrol);
                s.waypoints = new List<Vector3> { new Vector3(aisleMid[i], 0, 9.5f), new Vector3(aisleMid[i], 0, 25.5f) };
                s.walkSpeed = 0.8f; s.waitAtPoint = 2.5f;
                WorldKit.Box(s.transform, "Trolley", new Vector3(0, 0.55f, 0.7f), new Vector3(0.6f, 0.5f, 0.8f), MaterialLibrary.Get(Pal.H("#B0BEC5"), 0.7f, 0.6f), false);
                var ni = s.GetComponent<NPCInteraction>();
                ni.barks = new[] { "الأسعار دي نار يا ناس!", "مين شاف الجبنة الرومي؟", "يا ابني وسّع العربية!", "هو الزيت غلي تاني؟" };
            }

            var exit = WorldKit.AddTrigger<TriggerZone>(dyn, "T_exit", new Vector3(0, 1f, -0.6f), new Vector3(4.4f, 2f, 1.4f));
            exit.id = "market_exit"; exit.oneShot = false;

            var spawn = new Vector3(0, 0.05f, 3.5f);
            var player = LevelScaffold.Player(dyn, spawn, 0);
            LevelScaffold.CameraRig(root, player.transform);
            var lm = LevelScaffold.Manager<Level03Director>(root, 3, spawn, 0, true, "amb_shop");
            var dir = (Level03Director)lm.director;
            dir.slots = slots.ToArray(); dir.cashier = cashier; dir.clerk = clerk; dir.basketStack = bstack; dir.exitPoint = exit.transform;
        }

        static void ShelfUnit(Transform p, Vector3 c, float len, System.Random r)
        {
            var g = WorldKit.Group(p, "ShelfUnit");
            g.localPosition = c;
            var metal = MaterialLibrary.Get(Pal.H("#ECEFF1"), 0.5f, 0.3f);
            WorldKit.Box(g, "Back", new Vector3(0, 1.1f, 0), new Vector3(0.1f, 2.2f, len), metal, true);
            WorldKit.Box(g, "Base", new Vector3(0, 0.08f, 0), new Vector3(1.2f, 0.16f, len), MaterialLibrary.Get(Pal.H("#455A64")), true);
            for (int s = 0; s < 4; s++)
            {
                float y = 0.3f + s * 0.5f;
                WorldKit.Box(g, "Shelf", new Vector3(0, y, 0), new Vector3(1.2f, 0.04f, len), metal, false);
                WorldKit.Box(g, "PriceRail", new Vector3(0.6f, y - 0.03f, 0), new Vector3(0.02f, 0.06f, len), MaterialLibrary.Get(Pal.H("#F9A825")), false);
                WorldKit.Box(g, "PriceRail", new Vector3(-0.6f, y - 0.03f, 0), new Vector3(0.02f, 0.06f, len), MaterialLibrary.Get(Pal.H("#F9A825")), false);
                // filler goods on both sides
                for (float z = -len * 0.5f + 0.3f; z < len * 0.5f - 0.2f; z += 0.32f)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        if (r.NextDouble() < 0.15) continue;
                        float h = 0.18f + (float)r.NextDouble() * 0.2f;
                        WorldKit.Box(g, "Filler", new Vector3(side * 0.35f, y + 0.02f + h * 0.5f, z), new Vector3(0.36f, h, 0.24f), MaterialLibrary.Get(WorldKit.Pick(Pal.Clothes, r) * 0.85f, 0.35f), false);
                    }
            }
            // end caps (stops filler from looking like it floats)
            WorldKit.Box(g, "EndCapA", new Vector3(0, 1.1f, len * 0.5f), new Vector3(1.25f, 2.25f, 0.08f), MaterialLibrary.Get(Pal.H("#2E7D32")), true);
            WorldKit.Box(g, "EndCapB", new Vector3(0, 1.1f, -len * 0.5f), new Vector3(1.25f, 2.25f, 0.08f), MaterialLibrary.Get(Pal.H("#2E7D32")), true);
        }

        /// <summary>A labelled product slot (interactive) on a shelf face. Clears room among the filler.</summary>
        static ProductPickup Slot(Transform p, string productId, float unitX, int side, int level, float z)
        {
            var prod = ContentDatabase.Product(productId);
            float y = 0.3f + level * 0.5f;
            var g = WorldKit.Group(p, "Slot_" + productId);
            g.position = new Vector3(unitX + side * 0.66f, y, z);
            g.rotation = Quaternion.Euler(0, side > 0 ? 90 : -90, 0);
            // a backing panel hides the filler behind the slot
            WorldKit.Box(g, "SlotBack", new Vector3(0, 0.22f, -0.12f), new Vector3(1.3f, 0.44f, 0.02f), MaterialLibrary.Get(Pal.H("#FFFFFF"), 0.3f), false);
            for (int i = 0; i < 4; i++)
                PropBuilder.Product(g, prod, new Vector3(-0.45f + i * 0.3f, 0.03f, 0.08f), 0.95f);
            var tag = WorldKit.Sign(g, prod.nameAr, new Vector3(0, -0.12f, 0.26f), Quaternion.identity, 1.25f, 0.28f, Pal.H("#FFF59D"), Pal.DarkBrown, 0.02f, true, 0.32f);
            var pp = g.gameObject.AddComponent<ProductPickup>();
            pp.id = "slot_" + productId; pp.productId = productId; pp.radius = 2.0f; pp.focusOffset = new Vector3(0, 0.2f, 0);
            pp.priceLabel = tag.GetComponentInChildren<RtlText>();
            return pp;
        }

        static void Fridge(Transform p, Vector3 c)
        {
            var g = WorldKit.Group(p, "Fridge");
            g.localPosition = c;
            WorldKit.Box(g, "Body", new Vector3(0, 1.1f, 0), new Vector3(4.6f, 2.2f, 1.0f), MaterialLibrary.Get(Pal.H("#ECEFF1"), 0.6f), true);
            WorldKit.Box(g, "Inside", new Vector3(0, 1.1f, -0.505f), new Vector3(4.3f, 1.9f, 0.02f), MaterialLibrary.Emissive(Pal.H("#D7F1FF"), 0.8f), false);
            for (int s = 0; s < 3; s++) WorldKit.Box(g, "Shelf", new Vector3(0, 0.45f + s * 0.55f, -0.55f), new Vector3(4.3f, 0.03f, 0.25f), MaterialLibrary.Get(Pal.H("#B0BEC5"), 0.6f), false);
            WorldKit.Box(g, "Top", new Vector3(0, 2.3f, 0), new Vector3(4.7f, 0.2f, 1.05f), MaterialLibrary.Get(Pal.H("#1565C0")), false);
        }

        static ProductPickup FridgeSlot(Transform p, string productId, float x)
        {
            var prod = ContentDatabase.Product(productId);
            var g = WorldKit.Group(p, "Slot_" + productId);
            g.position = new Vector3(x, 1.0f, D - 1.32f);
            g.rotation = Quaternion.Euler(0, 180, 0);
            for (int i = 0; i < 5; i++)
                PropBuilder.Product(g, prod, new Vector3(-0.5f + i * 0.25f, 0.02f, 0.02f), 1f);
            var tag = WorldKit.Sign(g, prod.nameAr, new Vector3(0, -0.15f, 0.12f), Quaternion.identity, 1.6f, 0.3f, Pal.H("#FFF59D"), Pal.DarkBrown, 0.02f, true, 0.3f);
            var pp = g.gameObject.AddComponent<ProductPickup>();
            pp.id = "slot_" + productId; pp.productId = productId; pp.radius = 2.1f; pp.focusOffset = new Vector3(0, 0.15f, 0);
            pp.priceLabel = tag.GetComponentInChildren<RtlText>();
            return pp;
        }
    }
}
