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

        protected virtual void Start()
        {
            if (isBeginWith)
                Entry();
        }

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

            enabled = false;
        }

        protected virtual void OnEnd() { }
    }
}