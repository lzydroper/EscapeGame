using System.Collections;
using UnityEngine;

namespace Scenario
{
    public abstract class ScenarioBase : MonoBehaviour
    {
        [Header("流程控制基础设置")]
        public bool isBeginWith = false;
        public ScenarioBase nextScenario;

        public enum ScenarioState { Idle, Running, Finished }
        public ScenarioState state { get; private set; } = ScenarioState.Idle;  // ai加的，感觉没什么用

        private void Start()
        {
            StartAddon();
            if (isBeginWith)
                Entry();
        }
        protected abstract void StartAddon();

        public void Entry()
        {
            Debug.Log($"[Scenario] 开始执行：{gameObject.name}");
            state = ScenarioState.Running;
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
            
            gameObject.SetActive(false);
        }

        protected abstract void OnEnd();
    }
}