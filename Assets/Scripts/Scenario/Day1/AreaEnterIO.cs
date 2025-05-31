using UnityEngine;
using UnityEngine.Events;

/*
 * 这个是特殊的交互，当进入某片区域时触发
 * isFinished是有时候可能要触发很多次，在OnTrigger里累加啥的，到达一定数目设置isFinished为true再销毁
 * 总之isFinished应该在OnTrigger中调用
 */
namespace Interactable
{
    public class AreaEnterIO : MonoBehaviour
    {
        public bool isFinished;
        public UnityEvent onTrigger;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                onTrigger.Invoke();
                
                if (isFinished)
                    Destroy(gameObject);
            }
        }
    }
}