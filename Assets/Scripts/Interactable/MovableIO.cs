using UnityEngine;
using System.Collections;
using Interactable;
namespace Interactable
{
    [RequireComponent(typeof(Rigidbody),typeof(Collider))]
    public class MovableIO : InteractableObject
    {
        [Header("移动交互")]
        public Transform holdPosition; // 玩家身上的保持点
        public float maxHoldDistance = 3f; // 最大保持距离
        public float holdDistance = 1f; // 物体与holdPosition的保持距离
        private Vector3 targetPosition;//物体被移动时保持的位置

        private Rigidbody rb;
        private bool isHeld = false;
        private Transform originalParent;
        private Quaternion originalRotation; // 保存物体原始旋转
        private float lastInteractTime;
        private float interactCooldown = 1f;//添加冷却时间避免按下和释放同时执行
        private Collider Collider;

        private void Awake()
        {
            Collider = GetComponent<Collider>(); 
            rb = GetComponent<Rigidbody>();
            originalParent = transform.parent;
            originalRotation = transform.rotation; // 保存初始旋转
        }

        protected override void Interact()
        {
            Collider.isTrigger = false;
            //Collider.enabled = false;碰撞体要始终打开才能避免穿模
            isHeld = true;
            Debug.Log("开始移动物体");
            StartHolding();   
        }


        private void StartHolding()
        {
            lastInteractTime = Time.time;
            // 检查距离是否在允许范围内
            float distance = Vector3.Distance(transform.position, holdPosition.position);
            if (distance > maxHoldDistance * 1.5f)
            {
                Debug.Log("物体太远，无法抓取");
                isHeld = false;
                StopHolding();            
                return;
            }

            InteractableObject.lockAllInteract = true;//移动期间停止其他交互防止误触
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;//避免延迟检测抓的物体飞老远了
            rb.useGravity = false;
            rb.isKinematic = false;

            //计算物体在holdPosition正前方的位置
            targetPosition = holdPosition.position + holdPosition.forward * holdDistance;
            //targetPosition = InteractCamera.transform.position +InteractCamera.transform.forward * holdDistance;//改为相机正前方

            // 立即将物体移动到目标位置
            transform.position = targetPosition;
            // 保持物体原有旋转
            transform.rotation = originalRotation;


            // 取消父级关系，改用物理移动
            transform.SetParent(holdPosition);

            // 禁用UI和轮廓
            InteractUI.SetActive(false);
            outline.enabled = false;

        }

        private void StopHolding()
        {
            transform.SetParent(originalParent);
            rb.useGravity = true;
            InteractableObject.lockAllInteract = false;
            ReleaseInteractionLock();
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;//改回默认的
        }


        protected override void Update()
        {
            base.Update();
            if (Time.time < lastInteractTime + interactCooldown) return;

            if (isHeld && Input.GetButtonDown("Interact"))
            {
                isHeld = false;
                StopHolding();
                Debug.Log("停止移动物体");
            }
        }

        private void FixedUpdate() // 发生碰撞偏移时移动回去
        {
            if (!isHeld) return;

            //targetPosition = InteractCamera.transform.position +
            //               InteractCamera.transform.forward * holdDistance;
            targetPosition = holdPosition.position + holdPosition.forward * holdDistance;

            // 计算与目标的距离
            float distance = Vector3.Distance(rb.position, targetPosition);

            if (distance > 0.1f)
            {
                // 使用更平滑的力计算方式
                Vector3 direction = (targetPosition - rb.position).normalized;

                // 计算所需速度（距离越远速度越快，但限制最大速度）
                float targetSpeed = Mathf.Min(distance * 8f, 10f);
                Vector3 targetVelocity = direction * targetSpeed;

                // 计算需要施加的力（考虑当前速度）
                Vector3 force = (targetVelocity - rb.velocity) * 5f;
                rb.AddForce(force, ForceMode.Acceleration);
            }
            else
            {
                // 当距离接近时，减速停止
                rb.velocity *= 0.9f;
            }
        }

    }
}