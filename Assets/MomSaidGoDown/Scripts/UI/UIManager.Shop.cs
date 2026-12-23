using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace MomGame
{
    public partial class UIManager
    {
        RectTransform Modal(string key, string title, Vector2 size, Color headColor, out RectTransform body)
        {
            OpenModal(key);
            var shade = UIKit.Panel(_modalRoot, "Modal_" + key, new Color(0, 0, 0, 0.45f), false);
            UIKit.Stretch(shade.rectTransform);
            var win = UIKit.Bordered(shade.transform, "Window", UIKit.Cream, UIKit.Dark, 5f);
            UIKit.Place(win.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
            win.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(0, -8);
            win.gameObject.AddComponent<UIPopIn>();
            var pat = UIKit.Panel(win.transform, "Pattern", new Color(0.06f, 0.37f, 0.39f, 0.07f), false);
            pat.sprite = UIKit.Pattern; pat.type = Image.Type.Tiled; pat.raycastTarget = false;
            UIKit.Stretch(pat.rectTransform, 5, 5, 5, 5);
            var head = UIKit.Panel(win.transform, "Head", headColor);
            UIKit.Place(head.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(size.x - 24, 70));
            var ht = UIKit.Label(head.transform, title, 38, UIKit.Cream, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)ht.transform);
            body = UIKit.Rect(win.transform, "Body");
            UIKit.Stretch(body, 24, 24, 24, 96);
            return (RectTransform)shade.transform;
        }

        void CloseModalObject(string key)
        {
            var t = _modalRoot.Find("Modal_" + key);
            if (t != null) Destroy(t.gameObject);
            CloseModal(key);
        }

        // ------------------------------------------------------------- shop (pay at counter)
        ShopCounter _shop;
        RectTransform _shopList;
        RtlText _shopMoney, _shopDesc;

        public void OpenShop(ShopCounter shop)
        {
            if (_modals.Contains("shop")) return;
            _shop = shop;
            Modal("shop", shop.shopNameAr, new Vector2(1100, 760), UIKit.DeepTeal, out var body);
            var greet = UIKit.Label(body, (string.IsNullOrEmpty(shop.sellerName) ? "" : shop.sellerName + ": ") + shop.greeting, 28, UIKit.Ink, TextAnchor.MiddleRight);
            UIKit.Place((RectTransform)greet.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, 0), new Vector2(1040, 46));
            _shopList = UIKit.Rect(body, "List");
            UIKit.Stretch(_shopList, 0, 190, 0, 56);
            UIKit.VList(_shopList.gameObject, 10, 0, TextAnchor.UpperCenter);
            _shopDesc = UIKit.Label(body, "", 24, UIKit.Brown, TextAnchor.UpperRight, false);
            UIKit.Place((RectTransform)_shopDesc.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 100), new Vector2(1040, 80));
            _shopMoney = UIKit.Label(body, "", 30, UIKit.Green, TextAnchor.MiddleRight);
            UIKit.Place((RectTransform)_shopMoney.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0, 18), new Vector2(500, 60));
            var close = UIKit.Btn(body, "خلاص كده (خروج)", UIKit.Red, Color.white, 28, CloseShop);
            UIKit.Place((RectTransform)close.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 14), new Vector2(320, 68));
            RefreshShop();
        }

        void RefreshShop()
        {
            if (_shop == null || _shopList == null) return;
            UIKit.Clear(_shopList);
            foreach (var id in _shop.products)
            {
                var p = ContentDatabase.Product(id);
                if (p == null) continue;
                bool oos = _shop.outOfStock.Contains(id);
                var row = UIKit.Bordered(_shopList, "Row", oos ? new Color(0.85f, 0.8f, 0.75f) : UIKit.Sand, UIKit.Brown, 2f);
                UIKit.Size(row, 74);
                var swatch = UIKit.Panel(row.transform, "Swatch", p.color);
                UIKit.Place(swatch.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(54, 54));
                var acc = UIKit.Panel(swatch.transform, "Accent", p.accent);
                UIKit.Place(acc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(54, 16));
                var name = UIKit.Label(row.transform, p.nameAr + (oos ? "  (خلصان)" : ""), 28, UIKit.Ink, TextAnchor.MiddleRight);
                UIKit.Place((RectTransform)name.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-80, 0), new Vector2(470, 60));
                var price = UIKit.Label(row.transform, _shop.PriceOf(id) + " جنيه", 28, UIKit.DeepTeal, TextAnchor.MiddleCenter);
                UIKit.Place((RectTransform)price.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(330, 0), new Vector2(160, 60));
                string pid = id;
                var info = UIKit.Btn(row.transform, "افحص", UIKit.Brown, Color.white, 22, () => _shopDesc.Set(p.nameAr + ": " + p.descriptionAr));
                UIKit.Place((RectTransform)info.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(200, 0), new Vector2(110, 54));
                var buy = UIKit.Btn(row.transform, "اشتري", oos ? Color.gray : UIKit.Green, Color.white, 24, () => { _shop.Buy(pid, 1); RefreshShop(); });
                UIKit.Place((RectTransform)buy.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(170, 54));
                buy.interactable = !oos;
                int have = InventoryManager.Count(id);
                if (have > 0)
                {
                    var hv = UIKit.Label(row.transform, "معاك " + have, 20, UIKit.Green, TextAnchor.MiddleCenter);
                    UIKit.Place((RectTransform)hv.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(490, 0), new Vector2(100, 40));
                }
            }
            _shopMoney.Set("معاك: " + MoneyManager.Balance + " جنيه");
            UIKit.SelectFirst(_shopList);
        }

        public void CloseShop()
        {
            var shop = _shop;
            _shop = null;
            CloseModalObject("shop");
            if (shop != null) GameEvents.Raise("shop_closed:" + shop.id);
        }

        /// <summary>For automated tests: buy through the open shop UI path.</summary>
        public bool ShopBuy(string productId, int qty)
        {
            if (_shop == null) return false;
            bool ok = true;
            for (int i = 0; i < qty && ok; i++) ok = _shop.Buy(productId, 1);
            RefreshShop();
            return ok;
        }

        // ------------------------------------------------------------- product inspection (supermarket)
        string _inspectId;
        ProductPickup _inspectSource;
        RtlText _inspectInfo;

        public void OpenInspect(string productId, int price, bool basketMode, ProductPickup source)
        {
            if (_modals.Contains("inspect")) return;
            var p = ContentDatabase.Product(productId);
            if (p == null) return;
            _inspectId = productId; _inspectSource = source;
            Modal("inspect", p.nameAr, new Vector2(900, 620), UIKit.Brown, out var body);
            // product "photo"
            var photo = UIKit.Bordered(body, "Photo", Color.white, UIKit.Brown, 3f);
            UIKit.Place(photo.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(0, 0), new Vector2(240, 300));
            var pc = UIKit.Panel(photo.transform, "Pack", p.color);
            UIKit.Place(pc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 220));
            var pa = UIKit.Panel(pc.transform, "Band", p.accent);
            UIKit.Place(pa.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(150, 60));
            var brand = UIKit.Label(pa.transform, p.nameAr.Split('-')[0].Trim(), 18, Color.white, TextAnchor.MiddleCenter, true, true);
            UIKit.Stretch((RectTransform)brand.transform, 4, 0, 4, 0);

            _inspectInfo = UIKit.Label(body, "", 28, UIKit.Ink, TextAnchor.UpperRight, false);
            UIKit.Place((RectTransform)_inspectInfo.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 0), new Vector2(580, 300));
            RefreshInspect();

            var add = UIKit.Btn(body, "حطه في السلة", UIKit.Green, Color.white, 28, () => { GameEvents.Raise("basket_add:" + _inspectId); RefreshInspect(); });
            UIKit.Place((RectTransform)add.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0, 10), new Vector2(270, 70));
            var rem = UIKit.Btn(body, "رجّع واحد", UIKit.Brown, Color.white, 28, () => { GameEvents.Raise("basket_remove:" + _inspectId); RefreshInspect(); });
            UIKit.Place((RectTransform)rem.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(240, 70));
            var close = UIKit.Btn(body, "سيبه", UIKit.Red, Color.white, 28, CloseInspect);
            UIKit.Place((RectTransform)close.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 10), new Vector2(200, 70));
        }

        void RefreshInspect()
        {
            if (_inspectInfo == null || _inspectId == null) return;
            var p = ContentDatabase.Product(_inspectId);
            int inBasket = SupermarketBasket.Count(_inspectId);
            bool onList = ShoppingListManager.Contains(_inspectId);
            _inspectInfo.Set(p.descriptionAr + "\n\nالسعر: " + PriceBook.Price(_inspectId) + " جنيه\nفي السلة: " + inBasket +
                             "\n" + (onList ? "<color=#3FA34D>موجود في قائمة ماما</color>" : "<color=#D64533>مش في قائمة ماما</color>") +
                             "\nإجمالي السلة: " + SupermarketBasket.Total + " جنيه");
            if (_inspectSource != null) _inspectSource.RefreshLabel();
        }

        public void CloseInspect()
        {
            _inspectId = null; _inspectSource = null;
            CloseModalObject("inspect");
        }

        // ------------------------------------------------------------- checkout
        RectTransform _coList, _coFooter;
        Action _onCheckoutDone;

        public void OpenCheckout(Action onDone)
        {
            if (_modals.Contains("checkout")) return;
            _onCheckoutDone = onDone;
            Modal("checkout", "الكاشير - المعلم سيد", new Vector2(1100, 800), UIKit.Red, out var body);
            _coList = UIKit.Rect(body, "List");
            UIKit.Stretch(_coList, 0, 220, 0, 0);
            UIKit.VList(_coList.gameObject, 8, 0, TextAnchor.UpperCenter);
            _coFooter = UIKit.Rect(body, "Footer");
            UIKit.Stretch(_coFooter, 0, 0, 0, 470);
            RefreshCheckout();
        }

        void RefreshCheckout()
        {
            UIKit.Clear(_coList);
            UIKit.Clear(_coFooter);
            foreach (var kv in SupermarketBasket.Items.ToList())
            {
                var p = ContentDatabase.Product(kv.Key);
                var row = UIKit.Bordered(_coList, "Row", UIKit.Sand, UIKit.Brown, 2f);
                UIKit.Size(row, 62);
                bool onList = ShoppingListManager.Contains(kv.Key);
                var name = UIKit.Label(row.transform, p.nameAr + " ×" + kv.Value + (onList ? "" : "  (مش في القائمة!)"), 26, onList ? UIKit.Ink : UIKit.Red, TextAnchor.MiddleRight);
                UIKit.Place((RectTransform)name.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(640, 56));
                var price = UIKit.Label(row.transform, (PriceBook.Price(kv.Key) * kv.Value) + " جنيه", 26, UIKit.DeepTeal, TextAnchor.MiddleCenter);
                UIKit.Place((RectTransform)price.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(200, 0), new Vector2(180, 56));
                string id = kv.Key;
                var rm = UIKit.Btn(row.transform, "شيل واحد", UIKit.Brown, Color.white, 22, () => { SupermarketBasket.Remove(id); RefreshCheckout(); });
                UIKit.Place((RectTransform)rm.transform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(170, 50));
            }
            int total = SupermarketBasket.Total;
            var tl = UIKit.Label(_coFooter, "الحساب: " + total + " جنيه     |     معاك: " + MoneyManager.Balance + " جنيه", 32, UIKit.Ink, TextAnchor.MiddleCenter);
            UIKit.Place((RectTransform)tl.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(1040, 50));
            var pay = UIKit.Btn(_coFooter, "ادفع", UIKit.Green, Color.white, 32, PayCheckout);
            UIKit.Place((RectTransform)pay.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0, 10), new Vector2(300, 76));
            pay.interactable = total > 0;
            var back = UIKit.Btn(_coFooter, "استنى، لسه هلف", UIKit.Red, Color.white, 28, CloseCheckout);
            UIKit.Place((RectTransform)back.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 10), new Vector2(300, 76));
        }

        void PayCheckout()
        {
            var r = SupermarketBasket.Checkout();
            if (!r.ok)
            {
                UIManager.Toast("الفلوس مش مكفية! شيل حاجة من السلة.", UIKit.Red);
                AudioManager.Play("error");
                return;
            }
            AudioManager.Play("coin");
            UIKit.Clear(_coList);
            UIKit.Clear(_coFooter);
            var msg = UIKit.Label(_coList, "دفعت " + r.paid + " جنيه، والحساب " + r.total + " جنيه.\nالمعلم سيد: اتفضل الباقي يا باشا... " + r.given + " جنيه.\n\nعدّ الباقي كويس قبل ما تمشي!", 32, UIKit.Ink, TextAnchor.MiddleCenter, false);
            UIKit.Size(msg, 260);
            var ok = UIKit.Btn(_coFooter, "تمام، شكراً", UIKit.Teal, Color.white, 30, () => { SupermarketBasket.ResolveChange(false); FinishCheckout(); });
            UIKit.Place((RectTransform)ok.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0, 10), new Vector2(380, 76));
            var complain = UIKit.Btn(_coFooter, "يا معلم الباقي ناقص!", UIKit.Red, Color.white, 30, () => { SupermarketBasket.ResolveChange(true); FinishCheckout(); });
            UIKit.Place((RectTransform)complain.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 10), new Vector2(380, 76));
        }

        void FinishCheckout()
        {
            CloseModalObject("checkout");
            var cb = _onCheckoutDone; _onCheckoutDone = null;
            cb?.Invoke();
        }

        public void CloseCheckout()
        {
            CloseModalObject("checkout");
            _onCheckoutDone = null;
        }

        /// <summary>AutoPilot helpers.</summary>
        public void AutoPayCheckout(bool complain)
        {
            if (!_modals.Contains("checkout")) return;
            var r = SupermarketBasket.Checkout();
            if (!r.ok) return;
            SupermarketBasket.ResolveChange(complain);
            FinishCheckout();
        }

        // ------------------------------------------------------------- inventory
        RtlText _invDesc;

        public void OpenInventory()
        {
            Modal("inventory", "الشنطة والقائمة", new Vector2(1200, 780), UIKit.Brown, out var body);
            var list = UIKit.Rect(body, "Items");
            UIKit.Place(list, new Vector2(1, 1), new Vector2(1, 1), Vector2.zero, new Vector2(560, 520));
            UIKit.VList(list.gameObject, 8, 0, TextAnchor.UpperCenter);
            var items = InventoryManager.Items.ToList();
            if (items.Count == 0)
            {
                var e = UIKit.Label(list, "الشنطة فاضية... لسه ماشترتش حاجة.", 28, UIKit.Brown, TextAnchor.MiddleCenter);
                UIKit.Size(e, 60);
            }
            foreach (var s in items)
            {
                var p = ContentDatabase.Product(s.id);
                if (p == null) continue;
                var b = UIKit.Btn(list, p.nameAr + "  ×" + s.qty, ShoppingListManager.Contains(s.id) ? UIKit.Teal : UIKit.Red, Color.white, 26,
                    () => _invDesc.Set(p.nameAr + "\n" + p.descriptionAr + "\nالسعر: " + p.price + " جنيه" + (ShoppingListManager.Contains(s.id) ? "\n<color=#3FA34D>ماما طالباه</color>" : "\n<color=#D64533>ماما ماطلبتهوش!</color>")));
                UIKit.Size(b, 58);
            }
            _invDesc = UIKit.Label(body, "اختار حاجة عشان تفحصها.", 26, UIKit.Ink, TextAnchor.UpperRight, false);
            UIKit.Place((RectTransform)_invDesc.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 0), new Vector2(560, 300));
            var run = GameManager.Instance.Run;
            var stats = UIKit.Label(body, "الفلوس: " + run.money + " جنيه\nمكالمات اترد عليها: " + run.answeredCalls + "  |  فايتة: " + run.missedCalls + "\nأخطاء: " + run.mistakes, 24, UIKit.Brown, TextAnchor.UpperRight, false);
            UIKit.Place((RectTransform)stats.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -320), new Vector2(560, 160));
            var close = UIKit.Btn(body, "اقفل", UIKit.Red, Color.white, 28, CloseInventory);
            UIKit.Place((RectTransform)close.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 0), new Vector2(300, 70));
            UIKit.SelectFirst(body);
        }

        public void CloseInventory() => CloseModalObject("inventory");
    }
}
