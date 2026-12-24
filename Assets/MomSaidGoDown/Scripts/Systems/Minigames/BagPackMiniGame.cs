using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    /// <summary>
    /// Snappy 4-second 2D Counter Bag-Packing Micro-Game that replaces the old spreadsheet shop UI!
    /// - Needed items from Mama's list sit on the shop counter with golden halos.
    /// - Move the Grab Hand (Left Stick / WASD / Mouse) + press [A/Space/Click] to toss items into the open bag.
    /// - Stubborn grocers slide sneaky Chiclets gum packs toward your open bag — slap them away with [B/RB/Right-Click]
    ///   for +250 PTS and clean change, or suffer a -200 PTS Chiclets penalty if they land in your bag!
    /// - Automatically slices items_sheet.png, bag_props.png, and shop_counter_bg.png once generated.
    /// </summary>
    public static class BagPackMiniGame
    {
        class CounterItem
        {
            public string productId;
            public int qtyToPack;
            public int unitPrice;
            public bool isNeeded;
            public bool isChiclets;
            public bool resolved;
            public Vector2 pos;
            public Vector2 vel;
            public RectTransform rt;
            public Image glow;
            public RtlText tag;
        }

        public static void Launch(ShopCounter shop, Action onDone = null)
        {
            if (shop == null || ModeSwitchManager.Instance == null || ModeSwitchManager.Instance.Active) return;
            ModeSwitchManager.Instance.Run2D(shop.shopNameAr, ModeSwitchStyle.ComicSmash,
                root => PackRoutine(root, shop), onDone);
        }

        static IEnumerator PackRoutine(RectTransform parent, ShopCounter shop)
        {
            var run = GameManager.Instance.Run;

            // ---- 1. Build full-screen 2D shop counter backdrop
            var stage = UIKit.Bordered(parent, "BagPackStage", Pal.H("#3E2723"), UIKit.Gold, 8f);
            UIKit.Place(stage.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1660, 920));

            if (ItemIconAtlas.CounterBg != null)
            {
                var bgRt = UIKit.Rect(stage.transform, "CounterBG");
                UIKit.Stretch(bgRt, 8, 8, 8, 8);
                var bgRaw = bgRt.gameObject.AddComponent<RawImage>();
                bgRaw.texture = ItemIconAtlas.CounterBg;
                bgRaw.raycastTarget = false;
            }
            else
            {
                // Styled comic Cairo marble/wood counter fallback
                var wall = UIKit.Panel(stage.transform, "ShopWall", Pal.H("#1C313A"), false);
                UIKit.Place(wall.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -8), new Vector2(1644, 340));
                var counter = UIKit.Panel(stage.transform, "MarbleCounter", Pal.H("#EFE3CE"), false);
                UIKit.Place(counter.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 8), new Vector2(1644, 564));
                var trim = UIKit.Panel(stage.transform, "Trim", Pal.H("#8D5B34"), false);
                UIKit.Place(trim.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 564), new Vector2(1644, 18));
            }

            // ---- 2. Top comic banner (shopkeeper + balance + controls)
            var head = UIKit.Bordered(stage.transform, "Header", UIKit.DeepTeal, UIKit.Gold, 4f);
            UIKit.Place(head.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -18), new Vector2(1580, 76));
            var titleLbl = UIKit.Label(head.transform, shop.shopNameAr + " — عبّي الطلبات في الشنطة!", 34, UIKit.Cream, TextAnchor.MiddleRight, true, true);
            UIKit.Place((RectTransform)titleLbl.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-24, 0), new Vector2(900, 62));
            var moneyLbl = UIKit.Label(head.transform, "معاك: " + MoneyManager.Balance + " جنيه", 30, UIKit.Gold, TextAnchor.MiddleLeft, true, true);
            UIKit.Place((RectTransform)moneyLbl.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(24, 0), new Vector2(460, 62));

            // ---- 3. Open Egyptian Shopping Bag at bottom-center
            Vector2 bagCenter = new Vector2(0f, -295f);
            var bagRt = UIKit.Rect(stage.transform, "ShoppingBag");
            UIKit.Place(bagRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), bagCenter, new Vector2(310, 250));
            RawImage bagRaw = null;
            Image bagFallback = null;
            if (ItemIconAtlas.BagTexture != null)
            {
                bagRaw = bagRt.gameObject.AddComponent<RawImage>();
                bagRaw.raycastTarget = false;
                ItemIconAtlas.ApplyBagVisual(bagRaw, false);
            }
            else
            {
                bagFallback = UIKit.Bordered(bagRt, "BagBox", Pal.H("#E53935"), UIKit.Cream, 6f);
                UIKit.Stretch(bagFallback.rectTransform);
                var bagLbl = UIKit.Label(bagFallback.transform, "شنطة الطلبات\n↓ ارمي هنا ↓", 26, Color.white, TextAnchor.MiddleCenter, true, true);
                UIKit.Stretch((RectTransform)bagLbl.transform);
            }

            // ---- 4. Build items on the counter (Mama's needed items from this shop + 1 bonus/decoy + optional sneaky Chiclets!)
            var items = new List<CounterItem>();
            var neededIds = new HashSet<string>();

            foreach (var entry in ShoppingListManager.Entries)
            {
                if (!shop.products.Contains(entry.id) || shop.outOfStock.Contains(entry.id)) continue;
                int rem = entry.qty - InventoryManager.Count(entry.id);
                if (rem <= 0) continue;
                neededIds.Add(entry.id);
                items.Add(new CounterItem
                {
                    productId = entry.id,
                    qtyToPack = rem,
                    unitPrice = shop.PriceOf(entry.id),
                    isNeeded = true
                });
            }

            // Add 1–2 extra items from this shop (either a signature snack if nothing is on the list, or a fun decoy)
            var extras = shop.products.Where(pid => !neededIds.Contains(pid) && !shop.outOfStock.Contains(pid)).Take(neededIds.Count == 0 ? 2 : 1).ToList();
            foreach (var pid in extras)
            {
                items.Add(new CounterItem
                {
                    productId = pid,
                    qtyToPack = 1,
                    unitPrice = shop.PriceOf(pid),
                    isNeeded = neededIds.Count == 0 // if player voluntarily walked into a snack/kiosk shop, let them grab snacks!
                });
            }

            // Place regular counter items across the upper counter shelf
            int regularCount = items.Count;
            for (int i = 0; i < regularCount; i++)
            {
                float x = regularCount == 1 ? 0f : Mathf.Lerp(-480f, 480f, i / (float)(regularCount - 1));
                float y = 75f + (i % 2 == 0 ? 35f : -25f);
                items[i].pos = new Vector2(x, y);
                SpawnCounterItemVisual(stage.transform, items[i]);
            }

            // Sneaky Chiclets Trap! Spawns when shop gives Chiclets on big bills (or Mixed Bills bluff) and player lacks Fakka Card
            bool spawnChiclets = shop.givesChicletsOn200 && !run.hasFakkaCard && (MoneyManager.HasUnbroken200 || run.walletScenario == "mixed_bills");
            CounterItem chiclets = null;
            if (spawnChiclets && regularCount > 0)
            {
                chiclets = new CounterItem
                {
                    productId = "chiclets",
                    qtyToPack = 1,
                    unitPrice = 0,
                    isNeeded = false,
                    isChiclets = true,
                    pos = new Vector2(UnityEngine.Random.value < 0.5f ? -620f : 620f, -110f)
                };
                Vector2 toBag = (bagCenter - chiclets.pos).normalized;
                chiclets.vel = toBag * 155f;
                SpawnCounterItemVisual(stage.transform, chiclets);
                items.Add(chiclets);
                UIManager.ComicPop("حاسب! لبان بالباقي!!", UIKit.Red);
            }

            // ---- 5. Grab Hand Cursor (works with Controller LS/RS, WASD, AND Mouse!)
            var cursorRt = UIKit.Rect(stage.transform, "GrabCursor");
            UIKit.Place(cursorRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 60), new Vector2(72, 72));
            var cursorRing = UIKit.Bordered(cursorRt, "Ring", new Color(1f, 0.85f, 0.2f, 0.28f), UIKit.Gold, 5f);
            cursorRing.sprite = UIKit.Circle; cursorRing.type = Image.Type.Simple; cursorRing.raycastTarget = false;
            var cf = cursorRing.transform.Find("Fill")?.GetComponent<Image>();
            if (cf != null) { cf.sprite = UIKit.Circle; cf.type = Image.Type.Simple; cf.raycastTarget = false; }
            UIKit.Stretch(cursorRing.rectTransform);
            var cursorLbl = UIKit.Label(cursorRt, "✋", 34, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)cursorLbl.transform);

            // Bottom control bar (crystal-clear dynamic glyphs!)
            string hint = $"حرّك {GameInput.Glyph("move")}  |  عبّي {GameInput.Glyph("jump")}/{GameInput.Glyph("interact")}  |  اطرد اللبان {GameInput.Glyph("special")}  |  خروج {GameInput.Glyph("cancel")}";
            var hintBar = UIKit.Bordered(stage.transform, "HintBar", UIKit.Dark, UIKit.Gold, 3f);
            UIKit.Place(hintBar.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 14), new Vector2(1540, 50));
            var hintLbl = UIKit.Label(hintBar.transform, hint, 24, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)hintLbl.transform);

            Vector2 cursorPos = items.Count > 0 ? items[0].pos : Vector2.zero;
            Vector2 lastMouse = GameInput.MousePosition;
            UIManager.ForceFreeCursor = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            int packedCount = 0;
            bool chicletsSlapped = false;
            float bagPunch = 0f;
            float timeout = 18f;
            float exitGuard = 0.28f;
            bool hasNeeded = items.Any(x => x.isNeeded);

            while (timeout > 0f && items.Count > 0)
            {
                float dt = Time.unscaledDeltaTime;
                timeout -= dt;
                if (exitGuard > 0f) exitGuard -= dt;

                // Exit early if Pause pressed or all needed items are packed (and Chiclets resolved)
                bool allNeededDone = hasNeeded && items.Where(x => x.isNeeded).All(x => x.resolved);
                bool chicletsPending = chiclets != null && !chiclets.resolved;
                if (allNeededDone && !chicletsPending)
                    break;
                if (exitGuard <= 0f && GameInput.PausePressed)
                    break;

                // Move cursor via Left Stick / WASD or Mouse
                Vector2 move = GameInput.Move;
                Vector2 curMouse = GameInput.MousePosition;
                if (move.sqrMagnitude > 0.02f)
                {
                    cursorPos += move * (dt * 920f);
                }
                else if ((curMouse - lastMouse).sqrMagnitude > 4f)
                {
                    lastMouse = curMouse;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(stage.rectTransform, curMouse, null, out var lp);
                    cursorPos = lp;
                }
                cursorPos.x = Mathf.Clamp(cursorPos.x, -760f, 760f);
                cursorPos.y = Mathf.Clamp(cursorPos.y, -380f, 320f);

                // Find nearest unresolved item within grab radius (generous 135px magnetic radius)
                CounterItem hovered = null;
                float bestDist = 140f;
                foreach (var it in items)
                {
                    if (it.resolved) continue;
                    float d = Vector2.Distance(cursorPos, it.pos);
                    if (d < bestDist) { bestDist = d; hovered = it; }
                }

                // Gentle magnet pull toward hovered item when using stick
                if (hovered != null && move.sqrMagnitude < 0.05f)
                    cursorPos = Vector2.Lerp(cursorPos, hovered.pos, dt * 6f);
                cursorRt.anchoredPosition = cursorPos;

                // Highlight hovered item & animate sneaky Chiclets sliding into the open bag!
                foreach (var it in items)
                {
                    if (it.resolved || it.rt == null) continue;
                    bool isHov = it == hovered;
                    it.rt.localScale = Vector3.Lerp(it.rt.localScale, Vector3.one * (isHov ? 1.18f : 1.0f), dt * 14f);

                    if (it.isChiclets)
                    {
                        it.pos += it.vel * dt;
                        it.rt.anchoredPosition = it.pos;
                        it.rt.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.unscaledTime * 16f) * 14f);
                        if (Vector2.Distance(it.pos, bagCenter) < 120f)
                        {
                            // Chiclets slipped into the bag!
                            it.resolved = true;
                            it.rt.gameObject.SetActive(false);
                            MoneyManager.GiveChiclets(1, shop.id);
                            bagPunch = 1f;
                            AudioManager.Play("error", 0.9f);
                        }
                    }
                }

                // Action 1: Grab & Pack into Bag ([A] / Space / [E] / Left Click)
                bool grabPressed = GameInput.JumpPressed || GameInput.InteractPressed || GameInput.MouseLeftDown;
                // Action 2: Slap Chiclets away ([RB] / [LB] / Right Click, or [B] when hovering Chiclets)
                bool slapPressed = GameInput.RightBumperPressed || GameInput.LeftBumperPressed || GameInput.MouseRightDown
                                || (GameInput.CancelPressed && hovered != null && hovered.isChiclets);

                // Controller Back [B] exits early cleanly when not slapping Chiclets!
                if (exitGuard <= 0f && GameInput.CancelPressed && (hovered == null || !hovered.isChiclets))
                    break;

                if (slapPressed && hovered != null && hovered.isChiclets)
                {
                    hovered.resolved = true;
                    chicletsSlapped = true;
                    hovered.rt.gameObject.SetActive(false);
                    AudioManager.Play("hit", 0.85f, 1.35f);
                    GameInput.Rumble(0.35f, 0.6f, 0.14f);
                    MoneyManager.AddScore(250, "لأ يا حاج! فكة!");
                }
                else if (grabPressed && hovered != null)
                {
                    if (hovered.isChiclets)
                    {
                        // Player accidentally grabbed Chiclets into the bag!
                        hovered.resolved = true;
                        hovered.rt.gameObject.SetActive(false);
                        MoneyManager.GiveChiclets(1, shop.id);
                        bagPunch = 1f;
                    }
                    else
                    {
                        bool ok = shop.BuyFromBagGame(hovered.productId, hovered.qtyToPack, suppressChiclets: true);
                        if (ok)
                        {
                            hovered.resolved = true;
                            packedCount++;
                            bagPunch = 1f;
                            AudioManager.Play("coin", 0.9f, 1.0f + packedCount * 0.08f);
                            GameInput.Rumble(0.2f, 0.45f, 0.1f);
                            moneyLbl.Set("معاك: " + MoneyManager.Balance + " جنيه");
                            if (bagRaw != null) ItemIconAtlas.ApplyBagVisual(bagRaw, true);
                            if (hovered.rt != null) hovered.rt.gameObject.SetActive(false);
                        }
                    }
                }

                // Squash & stretch animation on shopping bag
                if (bagPunch > 0f)
                {
                    bagPunch = Mathf.Max(0f, bagPunch - dt * 5f);
                    float s = 1f + Mathf.Sin(bagPunch * Mathf.PI) * 0.18f;
                    bagRt.localScale = new Vector3(s, 2f - s, 1f);
                }
                else bagRt.localScale = Vector3.one;

                yield return null;
            }

            UIManager.ForceFreeCursor = false;
            if (packedCount > 0)
            {
                if (MoneyManager.HasUnbroken200 && chicletsSlapped)
                    MoneyManager.Break200("shop_slapped_chiclets");
                AudioManager.Play("success", 0.7f);
                UIManager.ComicPop("الشنطة جاهزة! يلا!", UIKit.Green);
                yield return new WaitForSecondsRealtime(0.45f);
            }
        }

        static void SpawnCounterItemVisual(Transform parent, CounterItem it)
        {
            var rt = UIKit.Rect(parent, "Item_" + it.productId);
            UIKit.Place(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), it.pos, new Vector2(168, 168));
            it.rt = rt;

            Color haloCol = it.isChiclets ? UIKit.Red : it.isNeeded ? UIKit.Gold : new Color(0.6f, 0.6f, 0.6f, 0.5f);
            var halo = UIKit.Bordered(rt, "Halo", new Color(haloCol.r, haloCol.g, haloCol.b, 0.22f), haloCol, it.isNeeded || it.isChiclets ? 5f : 2f);
            UIKit.Stretch(halo.rectTransform);
            halo.raycastTarget = false;
            it.glow = halo;

            var artHolder = UIKit.Rect(rt, "Art");
            UIKit.Stretch(artHolder, 10, 32, 10, 10);
            ItemIconAtlas.PopulateItemVisual(artHolder, it.productId, 2f);

            string badge = it.isChiclets
                ? "لبان! اطرده!"
                : ItemIconAtlas.ShortName(it.productId) + (it.qtyToPack > 1 ? " ×" + it.qtyToPack : "") + " (" + (it.unitPrice * it.qtyToPack) + "ج)";
            var tagBg = UIKit.Panel(rt, "TagBg", it.isChiclets ? UIKit.Red : it.isNeeded ? UIKit.DeepTeal : UIKit.Dark, false);
            UIKit.Place(tagBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, -14), new Vector2(188, 34));
            it.tag = UIKit.Label(tagBg.transform, badge, 19, UIKit.Cream, TextAnchor.MiddleCenter, true, false);
            UIKit.Stretch((RectTransform)it.tag.transform);
        }
    }
}
