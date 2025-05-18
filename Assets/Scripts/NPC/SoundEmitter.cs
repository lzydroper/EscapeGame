using UnityEngine;

namespace NPC
{
    public class SoundEmitter : MonoBehaviour
    {
        public float soundRange = 5f;
        public float soundDuration = 0.5f;

        void OnCollisionEnter(Collision collision)
        {
            Vector3 contactPoint = collision.contacts[0].point;

            GameObject soundTrigger = Instantiate(Res.I.SoundTriggerPrefab, contactPoint, Quaternion.identity);
        
            // 设置声音范围和持续时间
            SoundTrigger trigger = soundTrigger.GetComponent<SoundTrigger>();
            if (trigger != null)
            {
                trigger.SetRange(soundRange);
                trigger.SetDuration(soundDuration);
            }
        }

    }
}