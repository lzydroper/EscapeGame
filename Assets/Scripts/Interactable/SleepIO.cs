using System;
using System.Collections;
using Dialog;
using PauseMenu;
using UnityEngine;

namespace Interactable
{
    public class SleepIO : InteractableObject
    {
        [Header("睡觉设置")]
        public float sleepTime = 5f;
        public Vector3 orinPosition;
        public Quaternion orinRotation;
        public Transform sleepPosition;
        [Tooltip("太早了睡不了的反馈")]
        public Dialogue tooEarlyToSleep;
        protected override async void Interact()
        {
            try
            {
                if (TimeManager.I.timePeriod == TimeManager.TimePeriod.Day)
                {
                    DialogueManager.I.SetDialogue(tooEarlyToSleep);
                    
                    ReleaseInteractionLock();
                }
                else
                {
                    bool result = await ConfirmMenu.I.ShowConfirmAsync("确认要睡觉吗？");

                    if (result)
                    {
                        // 打算睡觉
                        StartCoroutine(Sleep());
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

        private IEnumerator Sleep()
        {
            ReleaseInteractionLock();
            InteractUI.SetActive(false);
            outline.enabled = false;
            inReach = false;
                
            if (ActionText is not null)
            {
                ActionText.gameObject.SetActive(false);
            }
            
            // 获取原来的位置和旋转
            orinPosition = Res.I.player.transform.position;
            orinRotation = Res.I.player.transform.rotation;
            // 跳跃到睡觉位置并限制移动
            Res.I.playerController.ChangePosture(
                Res.I.sleepCamera, sleepPosition.parent, Res.I.sleepCamera.gameObject);
            
            Res.I.playerController.LockMove();
            Res.I.playerController.LockZoom();
            // 执行黑屏之类的效果
            yield return ScreenFader.I.FadeOut(sleepTime);
            // 跳到第二天并回到原位置
            TimeManager.I.SkipToNextDay();
            Res.I.playerController.ChangePosture(Res.I.playerCamera);
            Res.I.playerController.Teleport(orinPosition, orinRotation);
            Res.I.sleepCamera.enabled = false;
            Res.I.playerCamera.enabled = true;
            
            Res.I.playerController.UnlockAll();
            
            yield return ScreenFader.I.FadeIn();
        }
    }
}