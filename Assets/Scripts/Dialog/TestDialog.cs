using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dialog;
public class TestDialog : MonoBehaviour
{
    // 在任何需要的地方调用
    public Dialogue testDialogue; // 在Inspector中拖入你的Dialogue资源

    void Start()
    {
        // 启动对话
        DialogueManager.I.SetDialogue(testDialogue);
    }
}
