using UnityEngine;

namespace Inventory
{
    [CreateAssetMenu(fileName = "Item", menuName = "Scriptable Object", order = 0)]
    public class Item : ScriptableObject
    {
        public string itemName;
        [TextArea(3,3)]public string itemDescribe;
        public Sprite sprite;
        public int maxStacked = 1;
        
        public bool throwable = false;
        public GameObject throwPrefab;
    }
}