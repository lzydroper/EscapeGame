using System;
using Dialog;
using Interactable;
using UnityEngine.Events;
using ae = AwaiterExtensions;

/*
 * 主要有重复对话功能
 */
namespace NPC
{
    public class Npc : InteractableObject
    {
        public Dialogue repeatDialogue;
        public bool repeat = true;
        public UnityEvent OnEvent;
        protected override async void Interact()
        {
            try
            {
                if (repeat)
                {
                    DialogueManager.I.SetDialogue(repeatDialogue);
                    await ae.WaitForDialogueFinished();
                    ReleaseInteractionLock();
                }
                else
                {
                    OnEvent.Invoke();
                    ReleaseInteractionLock();
                }
            }
            catch (Exception e)
            {
                print(e.Message);
            }
        }

        public void SetRepeatDialogue(Dialogue dialogue)
        {
            repeatDialogue = dialogue;
        }
    }
}