using Quests;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace PauseMenu
{
    public class EscMenu : PauseMenuBase
    {
        public GameObject timeReview;
        public GameObject questReview;
        public TMP_Text timeReviewText;
        public TMP_Text questReviewTitle;
        public TMP_Text questReviewGoal;

        protected override void ShowPauseUI()
        {
            Res.I.HUDMain.SetActive(false);
            // 展示任务Review
            if (Res.I.questUnlock)
            {
                questReview?.SetActive(true);
                if (QuestManager.I.questsAccepted.Count > 0)
                {
                    Quest quest = QuestManager.I.questsAccepted[0];
                    questReviewTitle.text = quest.title;
                    foreach (var goal in quest.goals)
                    {
                        if (!goal.isCompleted)
                        {
                            if (goal is CollectGoal collect)
                            {
                                questReviewGoal.text = $"{goal.description} ({collect.currentAmount}/{collect.requiredAmount})";
                            }
                            else
                            {
                                questReviewGoal.text = goal.description;
                            }
                            questReviewGoal.gameObject.SetActive(true);
                            break;
                        }
                    }
                }
                else
                {
                    questReviewTitle.text = "目前没有任务";
                    questReviewGoal.gameObject.SetActive(false);
                }
            }
            else
            {
                questReview?.SetActive(false);
            }
            // 展示时间Review
            if (Res.I.timeUnlock)
            {
                timeReviewText.text = TimeManager.I.GetFormattedTime();
                timeReview.SetActive(true);
            }
            else
            {
                timeReview.SetActive(false);
            }
        }

        protected override void HidePauseUI()
        {
            Res.I.HUDMain.SetActive(true);
        }

        protected override void OnPause()
        {
            
        }

        protected override void OnResume()
        {
            
        }
    }
}