using UnityEngine;

namespace Quests
{
    public class QuestGoal : ScriptableObject
    {
        public string description;
        public bool isCompleted { get; protected set; }

        public virtual void Init() { isCompleted = false; }

        // 每帧或关键事件调用
        public virtual void CheckCondition() { }
        // 完成任务需要交付什么
        public virtual void Deliver() { }
    }
}