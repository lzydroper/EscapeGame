using UnityEngine;

namespace Interactable
{
    [RequireComponent(typeof(Rigidbody))]
    public class MovableIO : InteractableObject
    {
        [Header("移动交互")]
        public float moveSmoothSpeed = 15f; // 平滑移动速度
        public Transform holdPosition; // 玩家身上的保持点
        public float maxHoldDistance = 3f; // 最大保持距离
        public float distanceCheckInterval = 0.2f; // 距离检查间隔(秒)
        public float rotationSmoothSpeed = 10f; // 旋转平滑速度
        public float holdDistance = 1f; // 物体与holdPosition的保持距离

        private Rigidbody rb;
        private bool isHeld = false;
        private Transform originalParent;
        private float nextDistanceCheckTime;
        private Quaternion originalRotation; // 保存物体原始旋转


        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            originalParent = transform.parent;
            originalRotation = transform.rotation; // 保存初始旋转
        }

        protected override void Interact()
        {
            isHeld = true;
            Debug.Log("开始移动物体");
            StartHolding();   
        }


        private void StartHolding()
        {
            // 检查距离是否在允许范围内
            float distance = Vector3.Distance(transform.position, holdPosition.position);
            if (distance > maxHoldDistance * 1.5f)
            {
                Debug.Log("物体太远，无法抓取");
                isHeld = false;
                StopHolding();            
                return;
            }
            rb.useGravity = false;
            rb.drag = 10f;
            rb.angularDrag = 5f;
            rb.constraints = RigidbodyConstraints.FreezeRotation;

            //计算物体在holdPosition正前方的位置
            Vector3 targetPosition = holdPosition.position + holdPosition.forward * holdDistance;

            // 立即将物体移动到目标位置
            transform.position = targetPosition;
            // 保持物体原有旋转
            transform.rotation = originalRotation;


            // 取消父级关系，改用物理移动
            transform.SetParent(null);

            // 禁用UI和轮廓
            InteractUI.SetActive(false);
            outline.enabled = false;

            // 设置第一次距离检查时间
            nextDistanceCheckTime = Time.time + distanceCheckInterval;
        }

        private void StopHolding()
        {
            rb.useGravity = true;
            rb.drag = 1f;
            rb.angularDrag = 0.05f;
            rb.constraints = RigidbodyConstraints.None;
            // 清零速度防止掉出去
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.SetParent(originalParent);

            ReleaseInteractionLock();
        }

        private void FixedUpdate()
        {
            if (isHeld && Input.GetButtonDown("Interact"))
            {
                isHeld = false;
                StopHolding();
                Debug.Log("停止移动物体");
            }
            if (isHeld)
            {
                // 定期检查距离
                if (Time.time >= nextDistanceCheckTime)
                {
                    CheckHoldDistance();
                    nextDistanceCheckTime = Time.time + distanceCheckInterval;
                }

                Vector3 targetPosition = holdPosition.position + holdPosition.forward * holdDistance;
                Vector3 direction = (targetPosition - transform.position).normalized;
                float distance = Vector3.Distance(targetPosition, transform.position);

                // 直接使用 moveSmoothSpeed 作为速度上限
                rb.velocity = direction * Mathf.Min(distance * moveSmoothSpeed, moveSmoothSpeed);

                // 保持旋转
                rb.MoveRotation(originalRotation);
            }
        }

        private void CheckHoldDistance()
        {
            float currentDistance = Vector3.Distance(transform.position, holdPosition.position);

            if (currentDistance > maxHoldDistance)
            {
                Debug.Log($"物体距离过远({currentDistance:F1}m)，自动释放");
                isHeld = false;
                StopHolding();
                ReleaseInteractionLock();

                // 添加一个小的推力，防止物体卡在墙角
                Vector3 pushDirection = (transform.position - holdPosition.position).normalized;
                rb.AddForce(pushDirection * 2f, ForceMode.Impulse);
            }
        }

       

        private void OnDrawGizmosSelected()
        {
            if (holdPosition != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(holdPosition.position, maxHoldDistance);
            }
        }
    }
}