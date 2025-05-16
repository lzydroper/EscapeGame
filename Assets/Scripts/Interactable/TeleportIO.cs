using UnityEngine;

namespace Interactable
{
    public class TeleportIO : InteractableObject
    {
        [Header("传送面板")]
        public Transform target;
        protected override void Interact()
        {
            Res.I.playerCharacterController.enabled = false;
            Res.I.player.transform.SetPositionAndRotation(target.position, target.rotation);
            Res.I.playerCharacterController.enabled = true;
        }
    }
}