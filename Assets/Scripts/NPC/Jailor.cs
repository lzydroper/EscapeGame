using UnityEngine;
/*
 * 狱卒，基本框架是ai写的
 */
namespace NPC
{
    public class Jailor : MonoBehaviour
    {
        [Header("视觉设置")]
        public float viewRadius = 10f;
        [Range(0, 360)] public float viewAngle = 120f;
        public LayerMask obstacleMask;

        [Header("感知冷却")]
        public float detectionCooldown = 2f;
        private float lastDetectionTime = -Mathf.Infinity;
        
        [Header("听觉冷却")]
        public float hearingCooldown = 1.5f;
        private float lastHeardTime = -Mathf.Infinity;
        
        void Update()
        {
            if (IsInFieldOfView(Res.I.player.transform))
            {
                if (Time.time >= lastDetectionTime + detectionCooldown)
                {
                    lastDetectionTime = Time.time;
                    OnDetect();
                }
            }
        }
        
        bool IsInFieldOfView(Transform target)
        {
            Vector3 dirToTarget = (target.position - transform.position).normalized;
            float distanceToTarget = Vector3.Distance(transform.position, target.position);

            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2 && distanceToTarget <= viewRadius)
            {
                if (!Physics.Raycast(transform.position, dirToTarget, distanceToTarget, obstacleMask))
                    return true;
            }
            return false;
        }

        // 观测到主角
        private void OnDetect()
        {
            Debug.Log($"{gameObject.name}：发现了主角");
            
        }
        // 听到异常声音
        public void OnHeard(Vector3 position)
        {
            if (Time.time < lastHeardTime + hearingCooldown) return; // 冷却中，忽略

            lastHeardTime = Time.time;

            Debug.Log($"{gameObject.name}：发现了异常，目标位于：{position}");
        }

        // 在视图显示可视区域
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, viewRadius);

            Vector3 left = DirFromAngle(-viewAngle / 2);
            Vector3 right = DirFromAngle(viewAngle / 2);

            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + left * viewRadius);
            Gizmos.DrawLine(transform.position, transform.position + right * viewRadius);
        }

        private Vector3 DirFromAngle(float angleInDegrees)
        {
            angleInDegrees += transform.eulerAngles.y;
            return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
        }
    }
}