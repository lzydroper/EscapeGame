using Inventory;
using UnityEngine;
using UnityEngine.Events;

/*
 * 合成菜单/界面
 * 有两个放入槽位slot，一个显示合成物品的槽位，一个确认合成的按钮
 * 开始时合成结果槽位不显示，当另两个槽位放入物品时，若能合成，显示被合成的物品，否则显示X（WrongRecipe）
 * 按下确认合成，消耗这里的InventoryItem
 * 按退出菜单返回位于合成槽位的剩余物品
 * 点击槽位中的Item可以在两边移动物品，每次移动调用这里的函数，并检测是否可以合成，显示对应那个
 */
namespace PauseMenu
{
    public class CraftMenu : PauseMenuBase
    {
        [Header("合成菜单")]
        public CraftDatabase db;
        public InventoryItem[] craftingItems;
        public InventoryItem resultItem;
        public Item wrongRecipe;
        
        public bool canCraft;
        public CraftRecipe recipe;
        public UnityEvent onCrafted;

        protected override void Update()
        {
            if (Res.I.craftUnlock)
            {
                base.Update();
            }
        }

        public bool ChangeItemPos(Item item, InventoryItem.POSITION pos)
        {
            bool result;
            if (pos == InventoryItem.POSITION.CRAFT_TABLE)
            {
                result = InventoryManager.I.AddItem(item) == 0;
            }
            else
            {
                result = AddItem(item);
            }
            
            return result;
        }

        private bool AddItem(Item item)
        {
            // 第一步：先填充已有的相同物品槽
            foreach (InventoryItem itemInSlot in craftingItems)
            {
                if (itemInSlot is not null && itemInSlot.item == item)
                {
                    int canAdd = item.maxStacked - itemInSlot.count;
                    if (canAdd >= 1)
                    {
                        itemInSlot.ChangeItemCount(1);
                        return true;
                    }
                }
            }

            // 第二步：将剩余数量放到空槽中，逐个生成新物品
            foreach (InventoryItem itemInSlot in craftingItems)
            {
                if (itemInSlot is not null && itemInSlot.item == InventoryManager.I.emptyItem)
                {
                    int added = itemInSlot.InitializeItem(item);
                    if (added == 1)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // 更新结果，因为没算好更新顺序，被迫开放
        public void updateResultItem()
        {
            recipe = db.GetRecipe(craftingItems[0].item, craftingItems[1].item);

            if (recipe != null)
            {
                canCraft = true;
                resultItem.InitializeItem(recipe.result, recipe.amountResult);
                resultItem.nameDescribe.SetActive(true);
            }
            else
            {
                canCraft = false;
                resultItem.InitializeItem(wrongRecipe, 0);
                resultItem.nameDescribe.SetActive(false);
            }
        }

        public void OnConfirm()
        {
            if (canCraft)
            {
                Item[] items = { recipe.itemA, recipe.itemB, recipe.result };
                int[] amounts =
                {
                    craftingItems[0].count - recipe.amountA, 
                    craftingItems[1].count - recipe.amountB,
                    recipe.amountResult
                };
                if (InventoryManager.I.TestAddItems(items, amounts, 3))
                {
                    if (recipe.result.itemName == "蛋挞")
                        AudioManager.I.bgs_play(SoundBgs.baba_crafted);
                    
                    onCrafted.Invoke(); // 先告知合成了，通过recipe去查询合成了什么
                    
                    // 测试成功，有空余位置，生成
                    craftingItems[0].ChangeItemCount(-recipe.amountA);
                    craftingItems[1].ChangeItemCount(-recipe.amountB);
                    InventoryManager.I.AddItem(recipe.result, recipe.amountResult);
                    resultItem.InitializeItem(InventoryManager.I.emptyItem, 0);

                    // 更新状态
                    updateResultItem();
                }
                else
                {
                    // 测试失败，位置不够，发出提示
                    Debug.Log("No enough space !");
                }
            }
        }
        
        protected override void ShowPauseUI()
        {
        }

        protected override void HidePauseUI()
        {
        }

        protected override void OnPause()
        {
            // 清除所有状态，恢复默认
            foreach (InventoryItem itemInSlot in craftingItems)
            {
                itemInSlot.InitializeItem(InventoryManager.I.emptyItem, 0);
            }
            resultItem.InitializeItem(InventoryManager.I.emptyItem, 0);
        }

        protected override void OnResume()
        {
            // 关闭界面时，尝试将内容物返回背包
            foreach (InventoryItem itemInSlot in craftingItems)
            {
                InventoryManager.I.AddItem(itemInSlot.item, itemInSlot.count);
            }
        }
    }
}