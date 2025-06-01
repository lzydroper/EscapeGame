using UnityEngine;
/*
 * 这个是使用bool的Animation，会在两个动画间往复，理论autoRelease为True
 */
namespace Interactable
{
    public class AnimationReIO : InteractableObject
    {
        [Header("动画交互")]
        public Animator targetAnimator;
        public AudioClip interactionSound;
        public string boolName;
        public bool boolValue;

        void Reset()
        {
            isAutoRelease = true;
            targetAnimator = GetComponent<Animator>();
        }
        
        protected override void Interact()
        {
            // 触发动画
            if (targetAnimator)
            {
                targetAnimator.SetBool(boolName, boolValue);
                boolValue = !boolValue;
            }

            // 播放音效
            if (interactionSound)
            {
                AudioSource.PlayClipAtPoint(interactionSound, transform.position);
            }
        }
    }
}