using UnityEngine;
using UnityEngine.Events;

namespace Inventory
{
    [CreateAssetMenu(fileName = "Item", menuName = "Item", order = 0)]
    public class Item : ScriptableObject
    {
        public string itemName;
        [TextArea(3,3)]public string itemDescribe;
        public Sprite sprite;
        public int maxStacked = 1;
        
        public bool throwable = false;
        public GameObject throwPrefab;
        
        public bool usable = false;
        public UnityEvent onUse;
    }
}