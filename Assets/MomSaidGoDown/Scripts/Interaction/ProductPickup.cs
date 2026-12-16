using UnityEngine;

namespace MomGame
{
    /// <summary>A shelf slot in the supermarket. Opens the inspection panel; the supermarket director owns the basket.</summary>
    public class ProductPickup : Interactable
    {
        public string productId;
        public RtlText priceLabel;
        public bool unavailable;

        public override string Prompt => "شوف " + ContentDatabase.NameOf(productId);

        public void RefreshLabel()
        {
            if (priceLabel == null) return;
            var p = ContentDatabase.Product(productId);
            string n = p != null ? p.nameAr : productId;
            priceLabel.Set(unavailable ? n + "\nخلصان!" : n + "\n" + PriceBook.Price(productId) + " جنيه");
        }

        void Start() { RefreshLabel(); }

        public override void Interact(PlayerInteraction player)
        {
            GameEvents.Raise("product:" + productId);
            if (unavailable) return;
            UIManager.Instance.OpenInspect(productId, PriceBook.Price(productId), true, this);
        }
    }
}
