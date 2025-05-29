using System;
using System.Collections;
using Dialog;
using PauseMenu;
using UnityEngine;

namespace Interactable
{
    public class SleepIO : InteractableObject
    {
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
                }
                else
                {
                    bool result = await ConfirmMenu.I.ShowConfirmAsync("确认要睡觉吗？");

                    if (result)
                    {
                        // 打算睡觉
                        StartCoroutine(Sleep());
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
            // 获取原来的位置和旋转
            orinPosition = Res.I.player.transform.position;
            orinRotation = Res.I.player.transform.rotation;
            // 跳跃到睡觉位置并限制移动
            Res.I.playerController.Teleport(sleepPosition);
            Res.I.playerController.LockAll();       // 让他乱动太麻烦了，直接锁住吧
            // 执行黑屏之类的效果
            yield return ScreenFader.I.FadeOut(2.5f);
            // 跳到第二天并回到原位置
            TimeManager.I.SkipToNextDay();
            Res.I.playerController.Teleport(orinPosition, orinRotation);
            Res.I.playerController.UnlockAll();
            
            yield return ScreenFader.I.FadeIn();
        }
    }
}