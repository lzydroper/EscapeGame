using System;
using UnityEngine;
using Dialog;
namespace Interactable
{
    public class DialogueIO : InteractableObject
    {
        [Header("对话交互")]
        public bool disableAfterInteraction = true;
        public Dialogue dialogue;

        private void Awake()
        {
            // if (Res.I.Toolbar!=null) Res.I.Toolbar.SetActive(false);
            // 自动获取Dialogue组件
            if (dialogue == null)
            {
                dialogue = GetComponent<Dialogue>();
            }
            
        }
        protected override void Interact()
        {
            if (DialogueManager.I == null)
            {
                Debug.LogError("DialogueManager 实例未找到!", this);
                return;
            }
            DialogueManager.I.SetDialogue(dialogue);
            Debug.Log("触发交互对话");

            // 监听对话结束事件
            // 添加取消订阅，防止跨场景问题
            /*
            Action handler = null;
            handler = () =>
            {
                ReleaseInteractionLock();
                if (Res.I.Toolbar != null) Res.I.Toolbar.SetActive(true);
                if (disableAfterInteraction)
                {
                    InteractUI.SetActive(false);
                    outline.enabled = false;
                    inReach = false;
                    enabled = false;

                    DialogueManager.OnDialogueFinished -= handler;
                }
            };
            DialogueManager.OnDialogueFinished += handler;
            */
            //这个事件可以不订阅？因为对话管理中已经处理显示了？我想在对话过程中让物体消失（如果同时有事件可能会冲突我先注释了233
            ReleaseInteractionLock();
            if (disableAfterInteraction)
            {
                interactCollider.enabled = false;//停止后面其他交互检测
            }
        }
    }
}