using System.Collections;
using PauseMenu;
using UnityEngine;

namespace Interactable
{
    public class TeleportIO : InteractableObject
    {
        [Header("传送面板")]
        public Transform target;
        protected override void Interact()
        {
            StartCoroutine(Teleport());
        }

        private IEnumerator Teleport()
        {
            Res.I.playerController.LockAll();
            AudioManager.I.bgs_play(Res.I.openTheGate);
            yield return ScreenFader.I.FadeOut();
            ReleaseInteractionLock();
            Res.I.playerController.Teleport(target);
            Res.I.playerController.UnlockAll();
            yield return ScreenFader.I.FadeIn();
        }
    }
}