using System;
using System.Collections;
using Dialog;
using PauseMenu;
using UnityEngine;
/*
 * 目前只考虑了藏到床底，其他地方可能有问题
 */
namespace Interactable
{
    public class HideIO : InteractableObject
    {
        [Header("躲藏设置")]
        public float transitTime = 1f;
        public Vector3 orinPosition;
        public Quaternion orinRotation;
        public Transform hidePosition;
        public Camera hideCamera;
        public bool canHide;
        [Tooltip("无法躲藏的反馈")]
        public Dialogue cannotHide;
        public bool isHiding;
        public string LeaveActionText;
        protected override async void Interact()
        {
            try
            {
                if (!canHide)
                {
                    DialogueManager.I.SetDialogue(cannotHide);
                    
                    ReleaseInteractionLock();
                }
                else
                {
                    bool result = await ConfirmMenu.I.ShowConfirmAsync("确认要躲藏吗？");

                    if (result)
                    {
                        isHiding = true;
                        InteractUI.SetActive(false);
                        InteractUI = Res.I.LeaveUI;
                        InteractUI.SetActive(true);
                        ActionText.text = LeaveActionText;
                        
                        // 获取原来的位置和旋转
                        orinPosition = Res.I.player.transform.position;
                        orinRotation = Res.I.player.transform.rotation;
                        // 跳跃到睡觉位置并限制移动
                        Res.I.playerController.ChangePosture(
                            hideCamera, hidePosition.parent, hideCamera.gameObject);
            
                        Res.I.playerController.LockMove();
                        Res.I.playerController.LockZoom();
                    }
                    else
                    {
                        ReleaseInteractionLock();
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
            }
        }

        protected override void Update()
        {
            base.Update();

            // 躲起来的时候随时可以出去，因为会被藏到地底下，所以不用考虑狱卒隔墙一直守着
            if (isHiding && Input.GetButtonDown("Interact"))
            {
                isHiding = false;

                StartCoroutine(Leave());
            }
        }

        private IEnumerator Leave()
        {
            ReleaseInteractionLock();
            InteractUI.SetActive(false);
            outline.enabled = false;
            inReach = false;
                
            if (ActionText is not null)
            {
                ActionText.gameObject.SetActive(false);
            }
            
            // 执行黑屏之类的效果
            yield return ScreenFader.I.FadeOut(transitTime);
            // 跳到第二天并回到原位置
            Res.I.playerController.ChangePosture(Res.I.playerCamera);
            Res.I.playerController.Teleport(orinPosition, orinRotation);
            Res.I.sleepCamera.enabled = false;
            Res.I.playerCamera.enabled = true;
            
            Res.I.playerController.UnlockAll();
            
            yield return ScreenFader.I.FadeIn(transitTime);
            
            // InteractUI.SetActive(false);
        }
    }
}