using PauseMenu;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Quests
{
    public class QuestMenu : PauseMenuBase
    {
        [Header("任务界面UI")]
        public Transform questListParent;              // 用于生成任务列表项的父物体
        public GameObject questItemPrefab;             // 任务项Prefab（含标题按钮）
        public MyToggleBtnGroup myToggleBtnGroup;
        public TextMeshProUGUI questTitleText;         // 显示选中任务标题
        public TextMeshProUGUI questDescriptionText;   // 显示选中任务描述
        // public Color completedQuestColor = Color.gray;
        // public Color normalQuestColor = Color.white;
        public MySelectedButton trackToggleButton;               // 任务详情面板上的追踪/取消按钮
        public TextMeshProUGUI trackButtonText;        // 按钮文字：追踪/取消追踪
        public Transform goalListParent;               // 显示目标的父物体
        public GameObject goalItemPrefab;              // 目标项Prefab（显示勾选、描述、进度）
        public Quest selectedQuest = null;

        void Start()
        {
            myToggleBtnGroup = new();
        }

        protected override void Update()
        {
            if (Res.I.questUnlock)
            {
                base.Update();
            }
        }

        protected override void ShowPauseUI()
        {
            QuestManager.I.CheckAllQuests();
            RefreshQuestListUI();
        }

        protected override void HidePauseUI()
        {
            ClearQuestUI();
            selectedQuest = null;
        }

        protected override void OnPause() { }
        protected override void OnResume() { }

        void RefreshQuestListUI()
        {
            ClearQuestUI();
            if (QuestManager.I.questsAccepted.Count > 0)
            {
                MySelectedButton _default = null;
                foreach (var quest in QuestManager.I.questsAccepted)
                {
                    // Debug.Log("显示："+quest.title);
                    QuestItem item = Instantiate(questItemPrefab, questListParent).GetComponent<QuestItem>();
                    item.title.text = quest.title;

                    MySelectedButton btn = item.button;
                    Quest capturedQuest = quest; // 本地引用避免闭包错误
                    btn.onClick.AddListener(() => ShowQuestDetail(capturedQuest));
                    
                    myToggleBtnGroup.AddButton(btn);

                    if (quest == QuestManager.I.questsAccepted[0])
                    {
                        _default = btn;
                    }
                }
                trackToggleButton.gameObject.SetActive(true);
                myToggleBtnGroup.SelectButton(_default); // 默认选中第一个任务
                ShowQuestDetail(QuestManager.I.questsAccepted[0]);
            }
            else
            {
                trackToggleButton.gameObject.SetActive(false);
            }
        }

        void ShowQuestDetail(Quest quest)
        {
            selectedQuest = quest;
            questTitleText.text = quest.title;
            questDescriptionText.text = quest.description;
            
            // 追踪按钮显示状态
            trackButtonText.text = QuestManager.I.trackedQuest == quest ? "取消追踪" : "追踪任务";

            trackToggleButton.onClick.RemoveAllListeners();
            trackToggleButton.onClick.AddListener(() =>
            {
                if (QuestManager.I.trackedQuest == quest)
                    QuestManager.I.SetTrackedQuest(null);
                else
                    QuestManager.I.SetTrackedQuest(quest);
                
                // 刷新状态
                trackButtonText.text = QuestManager.I.trackedQuest == quest ? "取消追踪" : "追踪任务"; 
            });

            // 清空旧的目标项
            foreach (Transform child in goalListParent)
                Destroy(child.gameObject);

            foreach (var goal in quest.goals)
            {
                GoalItem goalItem = Instantiate(goalItemPrefab, goalListParent).GetComponent<GoalItem>();
                var text = goalItem.goalText;
                var toggle = goalItem.toggle;

                // 勾选框显示是否完成
                toggle.isOn = goal.isCompleted;
                toggle.interactable = false;

                // 构造目标描述文本（带进度）
                if (goal is CollectGoal collect)
                {
                    text.text = $"{goal.description} ({collect.currentAmount}/{collect.requiredAmount})";
                }
                else
                {
                    text.text = goal.description;
                }
            }
        }

        void ClearQuestUI()
        {
            foreach (Transform child in questListParent)
                Destroy(child.gameObject);

            foreach (Transform child in goalListParent)
                Destroy(child.gameObject);

            questTitleText.text = "你还没有任务";
            questDescriptionText.text = "";
            
            myToggleBtnGroup.RemoveAllButtons();
        }
    }
}
