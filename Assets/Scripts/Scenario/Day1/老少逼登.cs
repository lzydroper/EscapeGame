using System;
using Dialog;
using Interactable;
using Inventory;
using NPC;
using ae = AwaiterExtensions;
using io = Interactable.InteractableObject;
/*
 * 靠近另一边的入口时说话
 * 提示给老子进去
 * 一进去就说话
 * 毛掉怀表
 * 解锁时间，提示
 * 谢谢再见
 *
 * 不准用另一块砖头跑出去
 */
namespace Scenario.Day1
{
    public class 老少逼登 : ScenarioBase
    {
        public AreaEnterIO ApproachEntryIO;
        public Dialogue ApproachEntryDialogue;
        public string ComingHint = "去交互前面的墙壁，看看到底是谁在说话";
        public io WallIO;           // 唐到神的墙
        public Dialogue InsideDialogue;
        public Item WatchItem;
        public string UnlockTimeHint = "UI解锁：游戏界面左上角将显示当前游戏内时间，也可在Esc界面中看到。请注意合理安排行动。";
        public Dialogue GoodbyeDialogue;
        public string BackHint = "现在快回到自己的牢房睡觉吧！";
        public io FtoDBrickIO;      // 神甫到唐的砖头

        public io BackWallIO;       // 不准回去
        public io OutBrickIO;       // 不准跑去那边
        public io BedIO;            // 开始不准睡觉
        public Npc father;      // 记得开始把他给关了
        public Dialogue repeatGoHomeDialogue;

        protected override void Init()
        {
            BackWallIO.enabled = false;
            OutBrickIO.enabled = false;
            BedIO.enabled = false;
            BedIO.gameObject.SetActive(false);
            father.enabled = false;
        }

        protected override void Start()
        {
            Init();
            base.Start();
        }

        protected override async void OnEntry()
        {
            try
            {
                process++;
                BedIO.gameObject.SetActive(true);
                ApproachEntryIO.isFinished = true;                      // 只触发一次
                await ae.WaitForEventOnce(ApproachEntryIO.onTrigger);   // 等待靠近
                DialogueManager.I.SetDialogue(ApproachEntryDialogue);   // 靠近对话
                
                process++;
                await ae.WaitForDialogueFinished();                     // 等待对话结束
                HintManager.I.ShowHint(ComingHint, true);       // 显示提示
                
                process++;
                await AwaitOutline(WallIO);     // 等待进入
                await ae.WaitForSeconds(2.5f);
                HintManager.I.StopRemain();                             // 关闭提示
                DialogueManager.I.SetDialogue(InsideDialogue);          // 进入对话
                
                process++;
                await ae.WaitForDialogueFinished();                     // 等待对话结束
                InventoryManager.I.AddItem(WatchItem);                  // 给予物品并显示提示
                HintManager.I.ShowHint(UnlockTimeHint, false, WatchItem.sprite);
                Res.I.timeUnlock = true;                                // 解锁时间
                TimeManager.I.SkipDay(TimePeriod.Night);                // 光速跳时间到晚上
                await ae.WaitForSeconds(1f);
                // Debug.Log("1");
                DialogueManager.I.SetDialogue(GoodbyeDialogue);         // 再见对话
                // Debug.Log("2");
                
                process++;
                await ae.WaitForDialogueFinished();                     // 等待对话结束
                HintManager.I.ShowHint(BackHint, true);
                BackWallIO.enabled = true;
                BedIO.enabled = true;
                father.enabled = true;  // 再交互神父就一直说屁话
                father.SetRepeatDialogue(repeatGoHomeDialogue);
                // 强迫滚回自己的牢房
                // 出去
                process++;
                WallIO.enabled = false; // 不准回去
                await AwaitOutline(FtoDBrickIO);
                // 回老房
                process++;
                await AwaitOutline(BackWallIO);
                WallIO.enabled = true;
                // 高亮睡觉
                process++;
                await AwaitOutline(BedIO);
                HintManager.I.StopRemain();

                // 等待醒来
                process++;
                await ae.WaitForEventOnce(BedIO.OnInteractFinished);
                End();
                process++;
            }
            catch (Exception e)
            {
                print(e.StackTrace);
            }
        }
    }
}