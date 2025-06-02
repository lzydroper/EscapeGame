using UnityEngine;

namespace Quests
{
    [System.Serializable]
    public class QuestGoal : MonoBehaviour
    {
        public string description;
        public bool isCompleted { get; protected set; }

        public virtual void Init() { isCompleted = false; }

        // 每帧或关键事件调用
        public virtual void CheckCondition() { }
        // 完成任务
        public virtual void Finish() { isCompleted = true; }
        // 完成任务需要交付什么
        public virtual void Deliver() { }
    }
}