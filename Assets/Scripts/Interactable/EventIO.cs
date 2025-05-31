using System;
using UnityEngine;
using UnityEngine.Events;

namespace Interactable
{
    public class EventIO : InteractableObject
    {
        protected override void StartAddon()
        {
            isAutoRelease = true;
        }
        
        [Header("事件面板")]
        public UnityEvent OnInteract;

        protected override void Interact()
        {
            OnInteract.Invoke();
        }
    }
}