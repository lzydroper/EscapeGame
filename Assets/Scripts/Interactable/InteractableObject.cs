using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Interactable
{
    public abstract class InteractableObject : MonoBehaviour
    {
        // public static InteractableObject I;
        // void Awake()
        // {
        //     I = this;
        //     Init();
        // }
        [Header("基本")]
        public GameObject InteractUI;
        public Outline outline;
        public bool outlineControlable = true;
        public TMP_Text ActionText;
        public string actionText;
        [HideInInspector]//防止乱点
        public bool inReach;
        [HideInInspector]
        public static bool isAnyInteractionInProgress = false; // 添加静态锁变量
        public static bool isOvered = true;//避免提前释放锁
        [SerializeField] protected bool isAutoRelease = false;
        
        [Header("射线交互")]
        public Camera InteractCamera; // ✅ 新增：用于设置当前使用的摄像机
        protected Collider interactCollider;//用于控制只进行一次交互
        [SerializeField] private float interactDistance = 3f; // ✅ 射线交互距离
        [SerializeField] float sphereRadius = 0.1f;//方便调整

        [HideInInspector]
        public static Action OnInteractAction;//交互开始时的触达事件，不在inspector窗口显示，只是为了写代码方便添加的
        public static bool lockAllInteract=false;//新增暂停所有交互的功能
        [Header("剧情流程")]
        [Tooltip("每次调用Interact前会调用这个，每次触发后会清除所有listener")] public UnityEvent onInteract;
        [Tooltip("每次调用Interact前会调用这个，适用Awaiter")] public UnityEvent OnInteractPlayed;
        [Tooltip("每次调用Interact后会调用这个，适用Awaiter")] public UnityEvent OnInteractFinished;
        // 添加是否可交互的判断
        public bool CanInteract = true;
        
        void Awake()
        {
            interactCollider =GetComponent<Collider>();
            if (InteractUI == null)
            {
                InteractUI = Res.I.GrabUI;
            }

            if (ActionText == null && Res.I != null)
            {
                ActionText = Res.I.ActionText;
            }
            if (outline == null)
            {
                outline = GetComponent<Outline>();
                if (outline == null)
                    outline = gameObject.AddComponent<Outline>();
                Debug.Log($"{gameObject.name} 的 Outline 状态：{outline != null}");
                outline.OutlineMode = Outline.Mode.OutlineAll;
                outline.OutlineColor = Color.yellow;
                outline.OutlineWidth = 5f;
            }
            outline.enabled = false;
            inReach = false;

            if (InteractCamera == null)
            {
                InteractCamera = Res.I.playerCamera;
            }

            StartAddon();
        }
        
        protected virtual void StartAddon() {}
        
        // ✅ 新增/重构：处理射线检测逻辑
        private void HandleRaycastCheck()
        {
            bool prevInReach = inReach; // 记录之前的状态
            
            // 无论如何，先假设不在范围内，后续检测到再改为true
            // 这样可以确保当射线不再指向该物体时，inReach能正确变为false
            bool currentObjectHit = false;

            if (InteractCamera == null)
            {
                // 如果没有相机，则无法进行射线检测，直接尝试关闭UI（如果之前是开的）
                if (inReach) // 如果之前在范围内，现在因为相机丢失，则认为不在范围内了
                {
                    DeactivateInteractionCue();
                }
                inReach = false;
                return;
            }

            // 可选：在Scene视图中绘制射线，方便调试
            Debug.DrawRay(InteractCamera.transform.position, InteractCamera.transform.forward * interactDistance, Color.red);

            // ✅ 定义球体的半径，根据你的物体大小和交互感觉调整
            Ray ray = new Ray(InteractCamera.transform.position, InteractCamera.transform.forward);
            if (Physics.SphereCast(ray, sphereRadius, out RaycastHit hit, interactDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            {
                if (hit.collider.gameObject == gameObject) // 射线击中了当前物体
                {
                    currentObjectHit = true; // 标记当前物体被击中
                    
                    if (CanInteract && !isAnyInteractionInProgress)
                    {
                        if (!inReach) // 如果之前不在范围内，现在进入了
                        {
                            // Debug.Log($"[{Time.frameCount}] {gameObject.name}: Ray HIT, CanInteract={canCurrentlyInteract}, NoOtherInteraction={noOtherInteraction}, WAS NOT inReach. Activating.");
                            ActivateInteractionCue();
                        }
                        inReach = true;
                    }
                    else // 击中了，但不可交互或已有其他交互进行中
                    {
                        if (inReach) // 如果之前显示了UI，现在关闭它
                        {
                            // Debug.LogWarning($"[{Time.frameCount}] {gameObject.name}: Ray HIT, BUT (CanInteract={canCurrentlyInteract} OR isAnyInteractionInProgress={isAnyInteractionInProgress}). WAS inReach. Deactivating.");
                            DeactivateInteractionCue();
                        }
                        inReach = false;
                    }
                }
            }

            // 如果射线没有击中当前物体 (currentObjectHit 为 false)
            // 或者射线击中了其他物体 (上面的 if (hit.collider.gameObject == gameObject) 不成立)
            // 并且之前这个物体是在交互范围内的 (inReach为true)，则需要关闭其UI
            if (!currentObjectHit && prevInReach) // 注意这里使用 prevInReach
            {
                // 只有当之前在范围内，并且现在射线没有击中当前物体时，才停用
                // Debug.LogWarning($"[{Time.frameCount}] {gameObject.name}: Ray NOT hit current object (or hit nothing/other), WAS inReach (prevInReach={prevInReach}). Deactivating.");
                DeactivateInteractionCue();
                inReach = false;
            }
            // if (!currentObjectHit && inReach)
            // {
            //     DeactivateInteractionCue();
            //     inReach = false;
            // }
        }

        // ✅ 新增：用于激活交互提示的辅助方法
        private void ActivateInteractionCue()
        {
            // Debug.Log($"[{Time.frameCount}] ActivateInteractionCue for {gameObject.name}. Was inReach: {!inReach}");
            
            if (InteractUI != null && !InteractUI.activeSelf)
            {
                InteractUI.SetActive(true);
            }
            if (outline != null & outlineControlable)
            {
                outline.enabled = true;
            }

            if (ActionText != null && !string.IsNullOrEmpty(actionText))
            {
                ActionText.text = actionText;
                ActionText.gameObject.SetActive(true);
            }
        }

        // ✅ 新增：用于取消激活交互提示的辅助方法
        private void DeactivateInteractionCue()
        {
            // Debug.LogWarning($"[{Time.frameCount}] DeactivateInteractionCue for {gameObject.name}. Was inReach: {inReach}");
            
            if (InteractUI != null && InteractUI.activeSelf)
            {
                InteractUI.SetActive(false);
            }
            if (outline != null && outlineControlable)
            {
                outline.enabled = false;
            }
            if (ActionText != null && ActionText.gameObject.activeSelf) // ✅ 修改：只在 ActionText 激活时才隐藏
            {
                ActionText.gameObject.SetActive(false);
            }
        }

        // void OnTriggerEnter(Collider other)
        // {
        //     if (other.gameObject.CompareTag("Reach") && CanInteract() && !isAnyInteractionInProgress)
        //     {
        //         InteractUI.SetActive(true);
        //         outline.enabled = true;
        //         inReach = true;
        //
        //         if (ActionText != null && actionText != "")
        //         {
        //             ActionText.text = actionText;
        //             ActionText.gameObject.SetActive(true);
        //         }
        //     }
        // }
        // void OnTriggerExit(Collider other)
        // {
        //     if (other.gameObject.CompareTag("Reach") && !isAnyInteractionInProgress)
        //     {
        //         InteractUI.SetActive(false);
        //         outline.enabled = false;
        //         inReach = false;
        //         
        //         if (ActionText != null)
        //         {
        //             ActionText.gameObject.SetActive(false);
        //         }
        //     }
        // }

        protected virtual void Update()
        {
            if (lockAllInteract)
            {
                // 锁定期间强制关闭所有交互提示
                if (inReach) DeactivateInteractionCue();
                inReach = false;
                return;
            }

            HandleRaycastCheck();

            if (inReach && Input.GetButtonDown("Interact") && !isAnyInteractionInProgress)
            {
                // InteractUI.SetActive(false); // ✅ 移除：交互提示的关闭现在由 HandleRaycastCheck 和 StartInteract/ReleaseInteractionLock 管理
                // outline.enabled = false;     // ✅ 移除
                // if (ActionText != null) ActionText.gameObject.SetActive(false); // ✅ 移除

                StartInteract();
            }
            
        }

        protected void StartInteract()//改为设置交互锁确保每次只和一个对象交互
        {
            if (isAnyInteractionInProgress) return;

            isAnyInteractionInProgress = true;
            
            // 当开始交互时，通常会隐藏交互提示，因为玩家已经“选择”了这个物体
            DeactivateInteractionCue(); // ✅ 新增：开始交互时隐藏提示
            inReach = false; // ✅ 新增：一旦开始交互，就认为不再是“仅仅在范围内”，而是“正在交互”
            // Debug.Log("交互对象：" + gameObject.name);   // 调试

            try
            {
                isOvered = false;
                OnInteractAction?.Invoke();
                // 告知发生交互，但仅告知一次，需要反复告知的建议走update一直检测
                onInteract.Invoke();
                onInteract.RemoveAllListeners();
                
                OnInteractPlayed.Invoke();
                
                // 实际的交互逻辑
                Interact();
            }
            finally
            {
                // 确保锁一定会被释放
                if(isOvered) isAnyInteractionInProgress = false;
                // 添加可选自动释放锁
                if (isAutoRelease) ReleaseInteractionLock();
            }
        }

        protected abstract void Interact();

        // 添加一个方法允许子类手动释放锁
        protected void ReleaseInteractionLock()
        {
            isOvered = true;
            isAnyInteractionInProgress = false;
            
            OnInteractFinished.Invoke();
        }
        
        // 夺取Outline并强迫开启
        public void ControlOutline()
        {
            outlineControlable = false;
            outline.enabled = true;
        }
        // 还原Outline
        public void BackOutline()
        {
            outlineControlable = true;
            outline.enabled = false;
        }
    }
}