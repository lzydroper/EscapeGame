using System.Collections.Generic;
using UnityEngine;
/*
 * 改为用空物体占位
 */
namespace Inventory
{
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager I;
        void Awake()
        {
            I = this;
        }

        public InventorySlot[] slots;
        public InventoryItem[] itemInSlots;
        public Item emptyItem;
        public InventoryItem inventoryItemPrefab;
        public int maxSelectedSlots = 7;
        public int selectedSlotIndex = -1;
        void ChangeSelectedSlot(int slotIndex)
        {
            if (slotIndex >= 0)
            {
                if (selectedSlotIndex >= 0) slots[selectedSlotIndex].Deselect();
                selectedSlotIndex = slotIndex;
                slots[selectedSlotIndex].Select();
            }
        }

        void Start()
        {
            maxSelectedSlots = slots.Length;
            ChangeSelectedSlot(0);
        }

        void Update()
        {
            if (Input.inputString is not null &&
                int.TryParse(Input.inputString, out int number) &&
                number >= 1 && number <= maxSelectedSlots &&
                Res.I.menuState == MenuState.CLOSED)
            {
                ChangeSelectedSlot(number - 1);
            }
            
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0f) // 仅在滚轮滚动时执行
            {
                int direction = scroll > 0 ? -1 : 1;
                int newIndex = (selectedSlotIndex + direction + maxSelectedSlots) % maxSelectedSlots;
        
                if (newIndex != selectedSlotIndex) // 避免无意义调用
                {
                    ChangeSelectedSlot(newIndex);
                }
            }
        }
        
        public int AddItem(Item item, int amount = 1)
        {
            // 第一步：先填充已有的相同物品槽
            foreach (InventoryItem itemInSlot in itemInSlots)
            {
                if (itemInSlot is not null && itemInSlot.item == item)
                {
                    int canAdd = item.maxStacked - itemInSlot.count;
                    if (canAdd > 0)
                    {
                        int toAdd = Mathf.Min(canAdd, amount);
                        itemInSlot.ChangeItemCount(toAdd);
                        amount -= toAdd;
                        if (amount == 0) return 0;
                    }
                }
            }
            // foreach (InventorySlot slot in slots)
            // {
            //     InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            //     if (itemInSlot is not null && itemInSlot.item == item)
            //     {
            //         int canAdd = item.maxStacked - itemInSlot.count;
            //         if (canAdd > 0)
            //         {
            //             int toAdd = Mathf.Min(canAdd, amount);
            //             itemInSlot.ChangeItemCount(toAdd);
            //             amount -= toAdd;
            //             if (amount == 0) return 0;
            //         }
            //     }
            // }

            // 第二步：将剩余数量放到空槽中，逐个生成新物品
            foreach (InventoryItem itemInSlot in itemInSlots)
            {
                if (itemInSlot is not null && itemInSlot.item == emptyItem)
                {
                    int toAdd = Mathf.Min(item.maxStacked, amount);
                    amount -= itemInSlot.InitializeItem(item, toAdd);
                    if (amount == 0) return 0;
                }
            }
            // foreach (InventorySlot slot in slots)
            // {
            //     InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            //     if (itemInSlot == null)
            //     {
            //         int toAdd = Mathf.Min(item.maxStacked, amount);
            //         SpawnItem(item, slot, toAdd);
            //         amount -= toAdd;
            //         if (amount == 0) return 0;
            //     }
            // }

            // 第三步：返回剩余数量（说明已经没有空间了）
            return amount;
        }

        // 返回缺少的数目
        public int UseItem(Item item, int amount = 1)
        {
            foreach (InventoryItem itemInSlot in itemInSlots)
            {
                if (itemInSlot is not null && itemInSlot.item == item)
                {
                    int toUse = Mathf.Min(itemInSlot.count, amount);
                    itemInSlot.ChangeItemCount(-toUse);
                    amount -= toUse;
                }
            }
            return amount;
        }

        // 是否持有某样物品，返回缺少的数目
        public int HadItem(Item item, int amount = 1)
        {
            foreach (InventoryItem itemInSlot in itemInSlots)
            {
                if (itemInSlot is not null && itemInSlot.item == item)
                {
                    amount -= itemInSlot.count;
                    if (amount <= 0)    // 一点不缺
                        return 0;
                }
            }
            return amount;
        }
        
        public bool TestAddItems(Item[] items, int[] amounts, int n)
        {
            // 该方法会尝试放入所有，并取消放入
            // 尝试放入
            bool result = true;
            List<int> hadAdd = new List<int>(n);
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                int left = AddItem(items[i], amounts[i]);
                hadAdd.Add(amounts[i] - left);
                count++;
                if (left != 0)
                {
                    result = false;
                    break;
                }
            }
            // 取消放入
            for (int i = 0; i < count; i++)
            {
                UseItem(items[i], hadAdd[i]);
            }
            return result;
        }
        
        // int SpawnItem(Item item, InventorySlot slot, int amount = 1)
        // {
        //     InventoryItem newItem = Instantiate(inventoryItemPrefab, slot.transform);
        //     return newItem.InitializeItem(item, amount);
        // }

        public Item GetSelectedItem()
        {
            // InventoryItem itemInSlot = slots[selectedSlotIndex].GetComponentInChildren<InventoryItem>();
            // return itemInSlot?.item;
            return itemInSlots[selectedSlotIndex].item;
        }

        public InventoryItem GetSelectedIItem()
        {
            return itemInSlots[selectedSlotIndex];
        }

        public int GetSelectedItemCount()
        {
            return itemInSlots[selectedSlotIndex].count;
        }
        
        public bool UseSelectedItem(int amount = 1)
        {
            InventoryItem itemInSlot = itemInSlots[selectedSlotIndex];
            Item itemToUse = itemInSlot?.item;
            if (itemInSlot is not null && itemToUse != emptyItem)
            {
                if (itemToUse.itemName == "蛋挞")
                    AudioManager.I.bgs_play(SoundBgs.baba_used);

                if (itemToUse.usable)
                {
                    itemToUse.onUse.Invoke();
                }
                
                return itemInSlot.ChangeItemCount(-amount);
            }
            return false;
        }
    }
}