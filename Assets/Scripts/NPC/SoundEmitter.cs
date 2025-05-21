using System;
using UnityEngine;

namespace NPC
{
    public class SoundEmitter : MonoBehaviour
    {
        public float soundRange = 5f;
        public float soundDuration = 0.5f;
        public string soundSource;

        private Rigidbody rb;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
        }

        void OnCollisionEnter(Collision collision)
        {
            // 速度太小就不要过多实例化误踢了
            if (rb.velocity.magnitude < 5f) return;
            
            Vector3 contactPoint = collision.contacts[0].point;

            GameObject soundTrigger = Instantiate(Res.I.SoundTriggerPrefab, contactPoint, Quaternion.identity);
        
            // 设置声音范围和持续时间
            SoundTrigger trigger = soundTrigger.GetComponent<SoundTrigger>();
            if (trigger != null)
            {
                trigger.SetRange(soundRange);
                trigger.SetDuration(soundDuration);
                // 默认使用GameObject的name，但是以防万一
                trigger.SetSource(String.IsNullOrEmpty(soundSource) ? gameObject.name : soundSource);
            }
        }

    }
}