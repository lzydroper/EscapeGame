using UnityEngine;
/*
 * 新手教程
 */
namespace Scenario
{
    public class BeginTutorial : ScenarioBase
    {
        protected override void StartAddon()
        {
            
        }

        protected override void OnEntry()
        {
            Movement();
        }

        protected override void OnEnd()
        {
            
        }

        [Header("新手教程相关")] 
        [SerializeField] private bool isFinishMovement;
        [SerializeField] private bool isFinishShift;
        [SerializeField] private bool isFinishJump;
        [SerializeField] private bool isFinishInteract;
        [SerializeField] private bool isFinishQheck;
        
        void Update()
        {
            if (!isFinishMovement)
            {
                if ((Input.GetAxis("Vertical") != 0) || (Input.GetAxis("Horizontal") != 0))
                {
                    isFinishMovement = true;
                    Shift();
                }
            }
            else if (!isFinishShift)
            {
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    isFinishShift = true;
                    Jump();
                }
            }
            else if (!isFinishJump)
            {
                if (Input.GetButton("Jump"))
                {
                    isFinishJump = true;
                    Interact();
                }
            }
            else if (isFinishInteract && !isFinishQheck)
            {
                if (Input.GetKeyDown(KeyCode.Q))
                {
                    isFinishQheck = true;
                }
            }
        }

        public void FinishInteract()
        {
            isFinishInteract = true;
            Qheck();
        }

        private void Movement()
        {
            HintManager.I.ShowHint("按下“W”，“S”，“A”，“D”进行移动", true);
        }
        private void Shift()
        {
            HintManager.I.StopRemain();
            HintManager.I.ShowHint("移动的同时，按下“Shift”可以进行跑步", true);
        }
        private void Jump()
        {
            HintManager.I.StopRemain();
            HintManager.I.ShowHint("按下“空格”进行跳跃", true);
        }
        private void Interact()
        {
            HintManager.I.StopRemain();
            HintManager.I.ShowHint("靠近可交互物体时，按下“E”可与其进行交互，尝试去交互地上的骷髅头吧", true);
        }
        private void Qheck()
        {
            HintManager.I.StopRemain();
            HintManager.I.ShowHint("鼠标滚动到想要检视的物体，按下“Q”可检视该物体", true);
        }
    }
}