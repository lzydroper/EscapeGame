using UnityEngine;
using System.Collections;
using Dialog;
using Interactable;
using PauseMenu;
using UnityEngine.SceneManagement;

namespace Scenario
{
    /*
     * 办公室场景的线性流程控制(不使用scenario因为菜。。）
     * 流程为：入场对话=》移动教学=》玩家找钥匙=》找到钥匙捡起放到物品栏时开启物品栏教程=》打开柜子与信封交互开启结束对话=》跳转到下一场景
     */
    public class OfficeSceneController:MonoBehaviour
    {
        [Header("入场对话设置")]
        public Dialogue startDialogue;

        private bool hasInteracted=false;
        private void Start()//场景被加载后执行
        {
            if (DialogueManager.I == null || HintManager.I == null)
            {
                Debug.LogError("管理组件缺失");
                return;
            }
            InteractableObject.lockAllInteract = true;//先暂停交互
            // 注册事件监听
            DialogueManager.OnDialogueFinished += OnFirstDialogueFinished;
            InteractableObject.OnInteractAction += OnFirstInteract;//第一次按下e键交互的响应事件
            KeyPickUpIO.OnKeyPickedUp += OnKeyPickedUp;
            LetterPickUpIO.OnLetterClick += OnLetterClick;
            StartCoroutine(OnEntry());
        }

        private IEnumerator OnEntry()
        {
            StartCoroutine(ScreenFader.I.FadeIn(1));//淡入
            yield return new WaitForSeconds(1);
            DialogueManager.I.SetDialogue(startDialogue);//入场对话播放
        }
        private void OnFirstDialogueFinished()
        {
            
            //提示寻找信的任务，还没加

            StartBasicTraining();//开始新手教学
            DialogueManager.OnDialogueFinished -= OnFirstDialogueFinished;//结束第一次对话结束事件订阅
        }
        private void StartBasicTraining()
        {
            // 开始移动教学
            StartCoroutine(BasicMovementTraining());
        }
        private IEnumerator BasicMovementTraining()
        {
            HintManager.I.ShowHint(HintManager.HintType.Info, "提示", "使用WASD键移动角色", true);
            yield return new WaitUntil(() => Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0);
            HintManager.I.StopRemain();

            HintManager.I.ShowHint(HintManager.HintType.Info, "提示", "按住Shift键奔跑", true);
            yield return new WaitUntil(() => (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)&& Input.GetKey(KeyCode.LeftShift));
            HintManager.I.StopRemain();


            HintManager.I.ShowHint(HintManager.HintType.Info, "提示", "按空格键跳跃", true);
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));
            HintManager.I.StopRemain();
            InteractableObject.lockAllInteract = false;//恢复交互

            HintManager.I.ShowHint(HintManager.HintType.Info, "提示", "当物品高亮时，按E键交互", true);
            yield return new WaitUntil(() => hasInteracted);
            HintManager.I.StopRemain();
        }
        private void OnFirstInteract()
        {
            hasInteracted = true;
            InteractableObject.OnInteractAction -= OnFirstInteract;
        }
        private void OnLetterClick()
        {
            // 淡出并加载下一场景
            StartCoroutine(TransitionToNextScene());
           
        }
        private void OnKeyPickedUp()
        {
            // 关于物品栏的教学
            StartCoroutine(AdvancedInteractionTraining());
        }
        private IEnumerator AdvancedInteractionTraining()
        {

            HintManager.I.ShowHint(HintManager.HintType.Info, "提示", "使用鼠标滚轮选择物品，按Q键检视", true);
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Q));
            HintManager.I.StopRemain();
            KeyPickUpIO.OnKeyPickedUp -= OnKeyPickedUp;
        }

        private IEnumerator TransitionToNextScene()
        {
            StartCoroutine(ScreenFader.I.FadeOut(1));
            yield return new WaitForSeconds(1);
            LetterPickUpIO.OnLetterClick -= OnLetterClick;
            SceneManager.LoadScene("Dungeon");
        }
    }
}