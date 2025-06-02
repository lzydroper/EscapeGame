using System;
using System.Collections;
using System.Threading.Tasks;
using Interactable;
using UnityEngine;

namespace Scenario
{
    public abstract class ScenarioBase : MonoBehaviour
    {
        [Header("流程控制基础设置")] 
        public int process;
        public bool isBeginWith = false;
        public ScenarioBase nextScenario;

        public enum ScenarioState { Idle, Running, Finished }
        public ScenarioState state { get; private set; } = ScenarioState.Idle;  // ai加的，感觉没什么用

        protected virtual void Start()
        {
            if (isBeginWith)
            {
                Entry();
            }
        }

        public void Entry()
        {
            Debug.Log($"[Scenario] 开始执行：{gameObject.name}");
            state = ScenarioState.Running;
            Init();
            OnEntry();
        }

        public void Entry(float delaySeconds)
        {
            StartCoroutine(DelayedEntry(delaySeconds));
        }

        private IEnumerator DelayedEntry(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            Entry();
        }

        protected abstract void OnEntry();

        public void End()
        {
            Debug.Log($"[Scenario] 执行完成：{gameObject.name}");
            OnEnd();
            state = ScenarioState.Finished;

            if (nextScenario != null)
                nextScenario.Entry();

            enabled = false;
        }

        protected virtual void OnEnd() { }
        
        protected async Task AwaitOutline(InteractableObject io)
        {
            try
            {
                // 小等一会，防止组件还没赋值
                await AwaiterExtensions.WaitForSeconds(0.1f);
                io.ControlOutline();
                await AwaiterExtensions.WaitForEventOnce(io);
                io.BackOutline();
            }
            catch (Exception e)
            {
                print(e.StackTrace);
            }
        }
        
        protected virtual void Init() {}

        [ContextMenu("强制开始剧情")]
        public void ForceStartScenario()
        {
            Init();
            Entry();
        }
    }
}