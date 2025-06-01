using System;
using UnityEngine;
using Dialog;

namespace Interactable
{
    public class LetterPickUpIO : DialogueIO
    {
        public static event Action OnLetterClick;

        protected override void Interact()
        {
            base.Interact();
            OnLetterClick?.Invoke();
            Debug.Log("信封被点击事件已触发");
            transform.parent.gameObject.SetActive(false);
        }
    }
}
