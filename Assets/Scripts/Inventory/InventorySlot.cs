using UnityEngine;
using UnityEngine.UI;

namespace Inventory
{
    public class InventorySlot : MonoBehaviour
    {
        public Image image;
        public Color selectedColor, unselectedColor;

        void Awake()
        {
            Deselect();
        }

        public void Select()
        {
            image.color = selectedColor;
        }

        public void Deselect()
        {
            image.color = unselectedColor;
        }
    }
}