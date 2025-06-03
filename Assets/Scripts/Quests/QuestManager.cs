using System.Collections.Generic;
using UnityEngine;
/*
 * ai写的
 */
namespace Quests
{
    public class QuestManager : MonoBehaviour
    {
        #region Singleton 单例
        public static QuestManager I;
        private void Awake()
        {
            I = this;
        }
        #endregion

        [Tooltip("任务表")]
        public List<Quest> questsList = new();
        [Tooltip("已接取的任务")]
        public List<Quest> questsAccepted = new();  // 主要用于UI查询，懒得get了
        private readonly Dictionary<string, Quest> questsDict = new();
        public Quest trackedQuest;

        public void AddQuest(Quest quest)
        {
            questsList.Add(quest);
            questsDict[quest.id] = quest;
        }

        private void Start()
        {
            foreach (var quest in questsList)
            {
                questsDict[quest.id] = quest;
            }
        }
        
        private void Update()
        {
            // 不管了，一直查就对了，可定不会出错的，卡了就是电脑不行
            foreach (var quest in questsAccepted)
            {
                quest.CheckProgress();
            }
        }
        
        public void AcceptQuest(string id)
        {
            if (questsDict.TryGetValue(id, out var quest) && 
                quest.status == QuestStatus.NotStarted &&
                !questsAccepted.Contains(quest))
            {
                quest.Accept();
                questsAccepted.Add(quest);
                // HintManager.I.ShowHint($"接取任务：{quest.title}");
            }
        }

        // 查询任务是否完成
        public bool CheckQuest(string id)
        {
            if (questsDict.TryGetValue(id, out var quest) && 
                // (quest.status != QuestStatus.NotStarted && quest.status != QuestStatus.Completed) &&     // 懒得检查了
                questsAccepted.Contains(quest))
            {
                quest.CheckProgress();
                return quest.status == QuestStatus.ReadyToComplete;
            }
            return false;
        }

        // 用于展示界面
        public void CheckAllQuests()
        {
            foreach (var quest in questsAccepted)
                quest.CheckProgress();
        }
        
        public void DeliverQuest(string id)
        {
            if (questsDict.TryGetValue(id, out var quest))
            {
                quest.Deliver();
                if (quest.status == QuestStatus.Completed)  // 有可能发瘟deliver失败
                    questsAccepted.Remove(quest);
            }
        }

        public void SetTrackedQuest(Quest quest)
        {
            if (quest != null)
            {   // 插到第一位
                questsAccepted.Remove(quest);
                questsAccepted.Insert(0, quest);
            }
            trackedQuest = quest;
        }

        [ContextMenu("接受所有任务")]
        public void AcceptAllQuests()
        {
            foreach (var quest in questsList)
                AcceptQuest(quest.id);
        }
    }
}