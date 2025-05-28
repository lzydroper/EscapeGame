using UnityEngine;

namespace Interactable
{
    public abstract class InteractableObject : MonoBehaviour
    {
        [Header("基本")]
        public GameObject InteractUI;
        public Outline outline;
        [HideInInspector]//防止乱点
        public bool inReach;
        [HideInInspector]
        public static bool isAnyInteractionInProgress = false; // 添加静态锁变量

        void Start()
        {
            if (InteractUI == null)
            {
                InteractUI = Res.I.GrabUI;
            }

            if (outline == null)
            {
                outline = gameObject.AddComponent<Outline>();
                outline.OutlineMode = Outline.Mode.OutlineAll;
                outline.OutlineColor = Color.yellow;
                outline.OutlineWidth = 5f;
            }
            outline.enabled = false;
            inReach = false;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Reach"))
            {
                InteractUI.SetActive(true);
                outline.enabled = true;
                inReach = true;
            }
        }
        void OnTriggerExit(Collider other)
        {
            if (other.gameObject.CompareTag("Reach"))
            {
                InteractUI.SetActive(false);
                outline.enabled = false;
                inReach = false;
            }
        }
        
        void Update()
        {
            if (inReach && Input.GetButtonDown("Interact"))
            {
                InteractUI.SetActive(false);
                
                StartInteract();
            }
        }

        protected void StartInteract()//改为设置交互锁确保每次只和一个对象交互
        {
            if (isAnyInteractionInProgress) return;

            isAnyInteractionInProgress = true;

            try
            {
                // 实际的交互逻辑
                Interact();
            }
            finally
            {
                // 确保锁一定会被释放
                isAnyInteractionInProgress = false;
            }
        }

        protected abstract void Interact();

        // 添加一个方法允许子类手动释放锁
        protected void ReleaseInteractionLock()
        {
            isAnyInteractionInProgress = false;
        }
    }
}