using UnityEngine;

namespace MomGame
{
    /// <summary>Shows shopping bags (or the supermarket basket / gas cylinder) in the player's hands.</summary>
    public class CarryVisual : MonoBehaviour
    {
        public CharacterRig rig;
        GameObject _bagL, _bagR, _bread, _basket, _cylinder;
        int _lastCount = -1;
        public static bool ShowBasket;
        public static bool ShowCylinder;

        void Start()
        {
            if (rig == null) rig = GetComponentInChildren<CharacterRig>();
            if (rig == null || rig.handL == null || rig.handR == null) { enabled = false; return; }
            _bagL = PropBuilder.ShoppingBag(rig.handL, Pal.H("#2E7D32"));
            _bagR = PropBuilder.ShoppingBag(rig.handR, Pal.H("#1565C0"));
            _bread = WorldKit.Group(rig.handR, "BreadBag").gameObject;
            WorldKit.Box(_bread.transform, "Paper", new Vector3(0, -0.2f, 0.1f), new Vector3(0.3f, 0.06f, 0.3f), MaterialLibrary.Get(Pal.H("#C98A4B")), false);
            _basket = PropBuilder.Basket(rig.handL);
            _cylinder = PropBuilder.GasCylinder(rig.torso, new Vector3(0.0f, 0.3f, -0.35f));
            _cylinder.transform.localScale = Vector3.one * 0.9f;
            ShowBasket = false; ShowCylinder = false;
            Refresh(true);
        }

        void Update() { Refresh(false); }

        void Refresh(bool force)
        {
            int n = InventoryManager.TotalItems;
            if (_basket.activeSelf != ShowBasket) _basket.SetActive(ShowBasket);
            if (_cylinder.activeSelf != ShowCylinder) _cylinder.SetActive(ShowCylinder);
            if (!force && n == _lastCount) return;
            _lastCount = n;
            bool hasBread = InventoryManager.Count("bread_baladi") + InventoryManager.Count("bread_fino") > 0;
            int other = n - InventoryManager.Count("bread_baladi") - InventoryManager.Count("bread_fino");
            _bagR.SetActive(other > 0);
            _bagL.SetActive(other > 3 && !ShowBasket);
            _bread.SetActive(hasBread && other == 0);
        }
    }
}
