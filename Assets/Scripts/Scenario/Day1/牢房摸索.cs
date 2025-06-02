using System.Collections;
using Dialog;
using Interactable;
using Inventory;
using UnityEngine;

/*
 * 对应到进去地道之前，碎片什么的就不实现了，因为只有砖头
 * 1.进来瞎比比
 * 2.找东西搓个火把
 * 3.听到有人乱讲话
 * 4.去地道
 * 5.进入地道另一边开启下一段
 *
 * 砖头开始不能互动，
 * 床开始不能睡，
 * 床底下有个断木腿，床上的被子一开始可以摸出棉花
 */
namespace Scenario.Day1
{
    public class 牢房摸索 : ScenarioBase
    {
        public Dialogue awakeDialogue;      // 进来的对话
        public float waitTime1 = 2.5f;
        public Dialogue tooDarkDialogue;    // 太黑了的对话
        public AreaEnterIO underTheBed;  // 床底下有东西的检测
        public Dialogue underTheBedDialogue;
        public string InteractHint;         // 交互提示词
        public InteractableObject stickPickup;
        public Dialogue getStickDialogue;   // 获得断腿的对话
        public string QheckHint;
        public InteractableObject cottonPickup;
        public Dialogue getCottonDialogue;   // 获得棉花的对话
        public float waitTime2 = 2.5f;
        public string CraftHint;
        public Item torch;
        public string UseHint;
        public Dialogue useTorchDialogue;
        public float waitTime3 = 2.5f;
        public Dialogue LaoBiDengDialogue;  // 老毕登敲门的对话
        public string TeleportHint;
        public InteractableObject brickTeleport;    // 砖头IO
        public float waitTime4 = 2.5f;
        public Dialogue teleportDialogue;   // 进入地道的对话

        protected override void Start()
        {
            if (isBeginWith)
            {
                Res.I.timeUnlock = false;       // 开始不解锁时间、合成、检视、任务
                Res.I.craftUnlock = false;
                Res.I.qheckUnlock = false;
                Res.I.questUnlock = false;
                Res.I.playerLight.enabled = false;  // 开始时不允许开灯
                Res.I.playerTorch?.SetActive(false);
                underTheBed.enabled = false;    // 床底检测
                stickPickup.enabled = false;    // 木棍拾取
                cottonPickup.enabled = false;   // 棉花拾取
                brickTeleport.outlineControlable = false;   // 抢夺outline控制权
                brickTeleport.enabled = false;  // 开始不允许传送
            
                base.Start();
            }
        }

        protected override void OnEntry()
        {
            // 一开始进入就先瞎比比
            DialogueManager.I.SetDialogue(awakeDialogue);
            DialogueManager.I.SubscribeFinishOnce(
                () =>
                {
                    StartCoroutine(TooDark());
                });
        }

        IEnumerator TooDark()
        {
            // 先等一会在说好他妈黑啊
            yield return new WaitForSeconds(waitTime1);
            DialogueManager.I.lockMovement = false;
            DialogueManager.I.SetDialogue(tooDarkDialogue);
            underTheBed.enabled = true; // 允许检测床底
            underTheBed.onTrigger.AddListener(SearchUnderTheBed);
        }

        void SearchUnderTheBed()
        {
            // 到床边后，跳个对话，之后提示瞅瞅床底下，允许捡起木棍
            underTheBed.isFinished = true;
            stickPickup.enabled = true;
            stickPickup.onInteract.AddListener(GetStick);
            DialogueManager.I.lockMovement = false;
            DialogueManager.I.SetDialogue(underTheBedDialogue);
            DialogueManager.I.SubscribeFinishOnce(
                () =>
                {
                    HintManager.I.ShowHint(InteractHint);
                });
        }

        void GetStick()
        {
            // 捡起以后继续哔哔赖赖，然后打开检视功能，提示可以检视
            // 修改剧本逻辑，捡起木棍以后对话内提示去瞅瞅床上
            DialogueManager.I.lockMovement = false;
            DialogueManager.I.SetDialogue(getStickDialogue);
            DialogueManager.I.SubscribeFinishOnce(
                () =>
                {
                    HintManager.I.ShowHint(QheckHint);
                    Res.I.qheckUnlock = true;
                    cottonPickup.enabled = true;
                    cottonPickup.onInteract.AddListener(GetCotton);
                });
        }

        void GetCotton()
        {
            // 先哔哔赖赖，等一会后提示合成
            DialogueManager.I.lockMovement = false;
            DialogueManager.I.SetDialogue(getCottonDialogue);
            DialogueManager.I.SubscribeFinishOnce(
                () =>
                {
                    StartCoroutine(Craft());
                });
        }

        IEnumerator Craft()
        {
            // 先等一会再提示打开合成
            yield return new WaitForSeconds(waitTime2);
            Res.I.craftUnlock = true;
            HintManager.I.ShowHint(CraftHint);
            Res.I.craftMenu.onCrafted.AddListener(GetTorch);
        }

        void GetTorch()
        {
            // 获得火把后提示使用
            if (Res.I.craftMenu.recipe.result == torch)
            {
                Res.I.craftMenu.onCrafted.RemoveListener(GetTorch);
                HintManager.I.ShowHint(UseHint);
            }
        }

        public void OnUseTorch()
        {
            // 显示火把模型，提高亮度，说句掉话，准备触发老毕登讲话
            Res.I.playerLight.enabled = true;
            Res.I.playerTorch?.SetActive(true);
            DialogueManager.I.lockMovement = false;
            DialogueManager.I.SetDialogue(useTorchDialogue);
            DialogueManager.I.SubscribeFinishOnce(
                () =>
                {
                    StartCoroutine(LaoBiDeng());
                });
        }

        IEnumerator LaoBiDeng()
        {
            // 先等一会再发生逼动静
            yield return new WaitForSeconds(waitTime3);
            AudioManager.I.bgs_play(SoundBgs.laoBiDeng_knock);
            DialogueManager.I.lockMovement = false;
            DialogueManager.I.SetDialogue(LaoBiDengDialogue);
            DialogueManager.I.SubscribeFinishOnce(
                () =>
                {
                    HintManager.I.ShowHint(TeleportHint);
                    brickTeleport.enabled = true;
                    brickTeleport.onInteract.AddListener(
                        () =>
                        {
                            brickTeleport.outlineControlable = true;    // 归还控制权
                            StartCoroutine(TeleportBrick());
                        });
                });
        }

        IEnumerator TeleportBrick()
        {
            // 穿越结束，第一段剧情完结
            yield return new WaitForSeconds(waitTime4);
            DialogueManager.I.lockMovement = false;
            DialogueManager.I.SetDialogue(teleportDialogue);
            End();
        }
    }
}