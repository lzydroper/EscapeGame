using UnityEngine;
using System.Collections;

namespace Interactable
{
    [RequireComponent(typeof(Rigidbody),typeof(Collider))]
    public class MovableIO : InteractableObject
    {
        [Header("移动交互")]
        public Transform holdPosition; // 玩家身上的保持点
        public float maxHoldDistance = 3f; // 最大保持距离
        public float holdDistance = 1f; // 物体与holdPosition的保持距离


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
            Collider.enabled = false;//停止触发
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
            rb.useGravity = false;
            rb.isKinematic = true;

            //计算物体在holdPosition正前方的位置
            Vector3 targetPosition = holdPosition.position + holdPosition.forward * holdDistance;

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
            rb.isKinematic = false;
            Collider.enabled = true;
            ReleaseInteractionLock();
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
       
    }
}