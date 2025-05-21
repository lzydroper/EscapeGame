using UnityEngine;
/*
 * 声音球，发出声音时实例化，存在一段时候自动消失，会去检测区域内是否存在
 */
namespace NPC
{
    public class SoundTrigger : MonoBehaviour
    {
        public bool isTemp = true;     // 非临时会一直挂载在主角身上，不会销毁，而是开关enable
        public float range = 5f;
        public float duration = 0.5f;  // 声音存在时间
        public string source;          // 声音来源，根据这个来播放音效

        public void SetRange(float soundRange)
        {
            range = soundRange;
        }
        public void SetDuration(float soundDuration)
        {
            duration = soundDuration;
        }
        public void SetSource(string soundSource)
        {
            source = soundSource;
        }

        private void Start()
        {
            SphereCollider col = gameObject.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = range;
            
            if (isTemp)
            {
                // 临时声音持续一段时间后自动销毁
                Destroy(gameObject, duration);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.TryGetComponent<Jailor>(out var jailor))
            {
                jailor.OnHeard(transform.position);
            }
        }
    }
}