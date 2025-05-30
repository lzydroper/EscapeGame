using Inventory;
using UnityEngine;

namespace Quests
{
    [CreateAssetMenu(fileName = "CollectGoal", menuName = "CollectGoal", order = 0)]
    public class CollectGoal : QuestGoal
    {
        public Item item;
        public int currentAmount;
        public int requiredAmount;

        public override void Init()
        {
            base.Init();
            currentAmount = 0;
        }

        public override void CheckCondition()
        {
            int lack = InventoryManager.I.HadItem(item, requiredAmount);
            currentAmount = requiredAmount - lack;
            isCompleted = lack == 0;
        }

        public override void Deliver()
        {
            if (!isCompleted) return;

            int lack = InventoryManager.I.UseItem(item, requiredAmount);
            if (lack > 0)
                Debug.LogError($"任务目标「{description}」交付出错，数量不足");
        }
    }
}