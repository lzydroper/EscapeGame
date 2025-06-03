using System;
using Dialog;
using NPC;
using Quests;
using UnityEngine;
using ae = AwaiterExtensions;
using io = Interactable.InteractableObject;
/*
 * 醒来哔哔赖赖
 * 见到神甫哔哔赖赖
 * 接取任务
 */
namespace Scenario.Day3
{
    public class 问号剧情 : ScenarioBase
    {
        public float waitTimeAfterSleep = 6.5f;
        public Dialogue awakeDialogue;
        public string toFHint = "去见见神甫吧。";
        public io DtoFWallIO;
        public Dialogue helloDialogue;
        public Dialogue drinkDialogue;
        public Quest yellowBookQuest;
        public string questHint = "你接取到了一个任务，按[Tab]可查看已接取的任务";
        public string jailorHint = "<color=red>狱卒</color>已开始在监狱走廊巡逻。进入他们的视野将会被追捕。被狱卒抓到将被打昏，直接进入下一天。";
        public io FtoOutBrickIO;

        public Dialogue finishQuestDialogue;

        public Npc father;      // 记得开始把他给关了
        public Dialogue repeatGoWorkDialogue;
        public Dialogue repeatGoHomeDialogue;
        public GameObject Jailor;         // 记得开始把他给关了

        protected override async void OnEntry()
        {
            try
            {
                // 等待睡醒
                process++;
                await ae.WaitForSeconds(waitTimeAfterSleep);
                Jailor.SetActive(true);     // 狱卒开始游荡
                DialogueManager.I.SetDialogue(awakeDialogue);
                // 提示去那边
                process++;
                await ae.WaitForDialogueFinished();
                HintManager.I.ShowHint(toFHint);
                // 见面对话
                process++;
                await ae.WaitForEventOnce(DtoFWallIO);
                await ae.WaitForSeconds(2.5f);
                DialogueManager.I.SetDialogue(helloDialogue);
                await ae.WaitForSeconds(2.5f);
                DialogueManager.I.SetDialogue(drinkDialogue);
                // 领取任务
                process++;
                Res.I.questUnlock = true;
                await ae.WaitForDialogueFinished();
                QuestManager.I.AddQuest(yellowBookQuest);
                QuestManager.I.AcceptQuest(yellowBookQuest.id);
                HintManager.I.ShowHint(questHint);
                HintManager.I.ShowHint(jailorHint);
                FtoOutBrickIO.enabled = true;
                process++;
                await AwaitOutline(FtoOutBrickIO);
                father.enabled = true;
                father.SetRepeatDialogue(repeatGoWorkDialogue);
                // 等待完成任务
                process++;
                await ae.WaitUntil(() => yellowBookQuest.goals[1].isCompleted);
                // 等待与神父对话
                father.repeat = false;
                process++;
                await ae.WaitForEventOnce(father.OnEvent);
                DialogueManager.I.SetDialogue(finishQuestDialogue);
                yellowBookQuest.goals[2].Finish();  // 对上话了
                if (QuestManager.I.CheckQuest(yellowBookQuest.id))  // 交付任务
                    QuestManager.I.DeliverQuest(yellowBookQuest.id);
                else
                    Debug.LogError("任务没成功！？");
                // 对话结束
                process++;
                await ae.WaitForDialogueFinished();
                father.SetRepeatDialogue(repeatGoHomeDialogue);
                father.repeat = true;
                process++;
                End();
            }
            catch (Exception e)
            {
                print(e.StackTrace);
            }
        }
    }
}