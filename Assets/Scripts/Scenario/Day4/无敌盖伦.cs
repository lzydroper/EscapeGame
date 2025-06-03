using System;
using Dialog;
using Inventory;
using NPC;
using Quests;
using UnityEngine;
using ae = AwaiterExtensions;
using io = Interactable.InteractableObject;
/*
 * 
 */
namespace Scenario.Day4
{
    public class 无敌盖伦 : ScenarioBase
    {
        public Npc father;
        public Dialogue 盐瘾犯了;
        public Quest 我要抽盐;
        public string GalenHint;
        public Npc Galen;   // 默认关闭交互
        public Dialogue 酒瘾犯了;
        public Quest 我要喝酒;
        public Dialogue 喝酒爽;
        public Item 盐;
        public Dialogue 抽盐爽;
        
        public Dialogue 我就是要抽盐;
        public Dialogue 我要抽盐你快回去;
        public Dialogue 我就是要喝酒;
        public Dialogue 我要喝酒你快回去;
        
        protected override async void OnEntry()
        {
            try
            {
                process++;
                father.repeat = false;
                await ae.WaitForEventOnce(father.OnEvent);
                DialogueManager.I.SetDialogue(盐瘾犯了);

                process++;
                await ae.WaitForDialogueFinished();
                father.repeat = true;
                father.SetRepeatDialogue(我就是要抽盐);
                QuestManager.I.AddQuest(我要抽盐);
                QuestManager.I.AcceptQuest(我要抽盐.id);
                HintManager.I.ShowHint(GalenHint);
                
                process++;
                Galen.enabled = true;
                Galen.repeat = false;
                await ae.WaitForEventOnce(Galen.OnEvent);
                DialogueManager.I.SetDialogue(酒瘾犯了);
                
                process++;
                await ae.WaitForDialogueFinished();
                Galen.repeat = true;
                Galen.SetRepeatDialogue(我就是要喝酒);
                QuestManager.I.AddQuest(我要喝酒);
                QuestManager.I.AcceptQuest(我要喝酒.id);
                
                process++;
                await ae.WaitUntil(() => 我要喝酒.status == QuestStatus.ReadyToComplete);
                
                process++;
                Galen.repeat = false;
                await ae.WaitForEventOnce(Galen.OnEvent);
                DialogueManager.I.SetDialogue(喝酒爽);
                if (QuestManager.I.CheckQuest(我要喝酒.id))  // 交付任务
                    QuestManager.I.DeliverQuest(我要喝酒.id);
                else
                    Debug.LogError("任务没成功！？");
                InventoryManager.I.AddItem(盐);

                process++;
                await ae.WaitForDialogueFinished();
                Galen.repeat = true;
                Galen.SetRepeatDialogue(我要喝酒你快回去);
                
                process++;
                await ae.WaitUntil(() => 我要抽盐.status == QuestStatus.ReadyToComplete);

                process++;
                father.repeat = false;
                await ae.WaitForEventOnce(father.OnEvent);
                DialogueManager.I.SetDialogue(抽盐爽);
                if (QuestManager.I.CheckQuest(我要抽盐.id))  // 交付任务
                    QuestManager.I.DeliverQuest(我要抽盐.id);
                else
                    Debug.LogError("任务没成功！？");
                
                process++;
                await ae.WaitForDialogueFinished();
                father.repeat = true;
                father.SetRepeatDialogue(我要抽盐你快回去);
                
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