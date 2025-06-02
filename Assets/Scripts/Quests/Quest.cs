using System.Collections.Generic;
using UnityEngine;

namespace Quests
{
    public enum QuestStatus { NotStarted, InProgress, ReadyToComplete, Completed }

    [System.Serializable]
    public class Quest : MonoBehaviour
    {
        public string id;
        public string title;
        [TextArea(3, 10)] public string description;
        public List<QuestGoal> goals = new();
        public QuestStatus status = QuestStatus.NotStarted;

        public void Accept()
        {
            status = QuestStatus.InProgress;
            foreach (var goal in goals)
                goal.Init();
            Debug.Log($"开始任务【{title}】");
            HintManager.I.ShowHint($"接取任务【{title}】");
        }

        // 需要在Tab任务菜单，交互前进行检查（或者邪道一点一直检查）
        public void CheckProgress()
        {
            // 尚未开始或已经完成的任务不需要检查（感觉用不上）
            if (status == QuestStatus.NotStarted ||
                status == QuestStatus.Completed)
                return;

            foreach (var goal in goals)
            {
                goal.CheckCondition();
                if (!goal.isCompleted)
                {
                    status = QuestStatus.InProgress;    // 后续如果发现任务又没完成（物品数量不够），就退化到任务中
                    // 因为是按顺序来的，所以应该不会前一个没完成后一个成功的问题，吧大概
                    return;
                }
            }

            status = QuestStatus.ReadyToComplete;
            // Debug.Log($"任务【{title}】已完成，等待交付");  // rider喜欢提示开销较大方法调用，但是不管了
        }

        public void Deliver()
        {
            if (status == QuestStatus.ReadyToComplete)
            {
                status = QuestStatus.Completed;
                foreach (var goal in goals)
                    goal.Deliver();
                HintManager.I.ShowHint($"任务【{title}】交付成功");
            }
        }
    }
}