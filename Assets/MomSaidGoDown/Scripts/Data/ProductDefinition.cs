using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomGame
{
    [CreateAssetMenu(menuName = "Mom Said Go Down/Product", fileName = "Product")]
    public class ProductDefinition : ScriptableObject
    {
        public string id;
        public string nameAr;
        public string nameEn;
        [TextArea] public string descriptionAr;
        public int price;
        public ProductShape shape;
        public Color color = Color.white;
        public Color accent = Color.blue;
        public Vector3 size = new Vector3(0.25f, 0.3f, 0.15f);
    }
}
