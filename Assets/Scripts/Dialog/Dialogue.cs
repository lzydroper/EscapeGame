using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
/*
 * Dialogue，
 * 存储基本信息
 */
namespace Dialog
{
    public class Dialogue : MonoBehaviour
    {
        public TextAsset textFile;
        public DialogData[] dialogs;
        public readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        [SerializeField] private SpriteMap[] spriteMaps;

        public void Awake()
        {
            LoadDialogue();

            foreach (var spriteMap in spriteMaps)
            {
                sprites.Add(spriteMap._name.Normalize().Trim(), spriteMap.sprite);
            }
        }

        private void LoadDialogue()
        {
            // 默认从textFile读入
            if (dialogs.Length == 0)
            {
                string[] lines = textFile.text
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                    .Select(line =>
                    {
                        int commentIndex = line.IndexOf('#');
                        return commentIndex >= 0 ? line.Substring(0, commentIndex) : line;
                    })
                    .Select(line => line.TrimEnd()) // 保留开头空格用于缩进识别，只移除尾部空白
                    // .Where(line => !line.TrimStart().StartsWith("#")) // 过滤掉以 # 开头的行
                    .Where(line => !string.IsNullOrWhiteSpace(line))// 过滤掉 null、空字符串 "" 或只包含空白字符的行**
                    .ToArray();
                
                // foreach (var line in lines)
                //     Debug.Log("\"" + line + "\"");
                
                var parsedDialogs = new List<DialogData>();
                string currentSpeaker = null; // 用于追踪当前行的说话人
                foreach (string line in lines)
                {
                    if (line.StartsWith("    ") || line.StartsWith("\t"))
                    {// --- 情况一：当前行是对话内容 (以 \t 开头) ---
                        if (currentSpeaker is not null)
                        {// 获取对话内容，并去除开头的 \t 以及可能的其他首尾空白
                            string content = line.Trim(); // Trim() 会移除首尾所有空白，包括 \t
                            parsedDialogs.Add(new DialogData(currentSpeaker, content));
                        }
                    } else {// --- 情况二：当前行不是以 \t 开头，假定为说话人名字 ---
                        currentSpeaker = line.Trim();
                    }
                }
                
                dialogs = parsedDialogs.ToArray();
                Debug.Log($"Loaded {dialogs.Length} dialogs");
            }
        }
    }

    [Serializable]
    public struct DialogData
    {
        public string _name;
        public string content;
        public DialogData(string name, string content)
        {
            this._name = name;
            this.content = content;
        }
    }

    [Serializable]
    public struct SpriteMap
    {
        public string _name;
        public Sprite sprite;
    }
}