using UnityEngine;

namespace Inventory
{
    public class OnUseEffect : MonoBehaviour
    {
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