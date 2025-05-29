using UnityEngine;

namespace Interactable
{
    public class TeleportIO : InteractableObject
    {
        protected override void StartAddon()
        {
            isAutoRelease = true;
        }
        
        [Header("传送面板")]
        public Transform target;
        protected override void Interact()
        {
            Res.I.playerController.Teleport(target);
        }
    }
}