using Dialog;
using Inventory;
using PauseMenu;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Interactable
{
    public class UseKeyIO : InteractableObject
    {
        [Header("和抽屉的交互组件")]
        public Dialogue whereKey;
        public Item itemKey;
        public Animator targetAnimator;
        public string triggerName = "Activate";
        public AudioClip interactionSound;
        protected override async void Interact()
        {
            try
            {
                if (InventoryManager.I.HadItem(itemKey) != 0) //没有钥匙提示找钥匙
                {
                    DialogueManager.I.SetDialogue(whereKey);return;
                }
                else
                {
                    bool result = await ConfirmMenu.I.ShowConfirmAsync("确认使用钥匙吗？");
                    if (result)
                    {
                        //禁用交互
                        Collider collider = GetComponent<Collider>();
                        if (collider != null) collider.enabled = false;
                        // 触发动画
                        if (targetAnimator != null) targetAnimator.SetTrigger(triggerName);
                        // 播放音效
                        if (interactionSound != null) AudioSource.PlayClipAtPoint(interactionSound, transform.position);
                        InventoryManager.I.UseItem(itemKey);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
            }
        }
    }
}
