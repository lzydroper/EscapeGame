using UnityEngine;

namespace Interactable
{
    public class AnimationIO : InteractableObject
    {
        [Header("动画交互")]
        public Animator targetAnimator;
        public string triggerName = "Activate";
        public AudioClip interactionSound;
        public bool oneTimeInteraction = true;
        private bool hasInteracted = false;

        protected override void Interact()
        {

            if (oneTimeInteraction && hasInteracted) return;

            // 触发动画
            if (targetAnimator != null)
            {
                targetAnimator.SetTrigger(triggerName);
            }

            // 播放音效
            if (interactionSound != null)
            {
                AudioSource.PlayClipAtPoint(interactionSound, transform.position);
            }

            hasInteracted = true;
            ReleaseInteractionLock();

            // 如果是单次交互，禁用后续交互
            if (oneTimeInteraction)
            {
                InteractUI.SetActive(false);
                outline.enabled = false;
                inReach = false;
                // 禁用碰撞器，防止再次触发
                Collider collider = GetComponent<Collider>();
                if (collider != null)
                {
                    collider.enabled = false;
                }
                enabled = false;
            }
        }
    }
}