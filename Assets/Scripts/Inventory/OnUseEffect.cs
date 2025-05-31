using Scenario;
using Scenario.Day1;
using UnityEngine;

namespace Inventory
{
    public class OnUseEffect : MonoBehaviour
    {
        public void useTorch()
        {
            牢房摸索 s = Res.I.牢房摸索 as 牢房摸索;  // 太震撼的中文编程
            s?.OnUseTorch();
        }
        [Header("粑粑使用效果")]
        public GameObject DantaEffect;
        public float backwardOffset = 0.5f;
        public void useDanta()
        {
            // 在主角身后的脚下生成一个粑粑
            Transform playerTransform = Res.I.player.transform;
            Vector3 spawnOffset = -playerTransform.forward * backwardOffset;
            Vector3 spawnPosition = playerTransform.position + spawnOffset;

            // 3. 生成粑粑
            Instantiate(DantaEffect, spawnPosition, Quaternion.identity);
        }
    }
}