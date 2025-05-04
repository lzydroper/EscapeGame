using UnityEngine;
using UnityEngine.UI;

namespace Inventory
{
    public class InventoryItem : MonoBehaviour
    {
        public Image image;
        public Text countText;
        public Item item;
        public int count = 1;
        
        void Awake()
        {
            RefreshCount();
        }
        
        public int InitializeItem(Item newItem, int amount = 1)
        {   // 返回成功生成的数量
            this.item = newItem;
            image.sprite = item.sprite;
            if (amount <= item.maxStacked)
                count = amount;
            else
                count = item.maxStacked;
            RefreshCount();
            return count;
        }

        public bool ChangeItemCount(int amount)
        {
            if (count + amount <= item.maxStacked)
            {
                count += amount;
                if (count > 0)
                {
                    RefreshCount();
                }else {
                    Destroy(gameObject);
                }
                return true;
            }
            return false;
        }

        void RefreshCount()
        {
            countText.text = count.ToString();
            countText.gameObject.SetActive(count > 1);
        }
    }
}