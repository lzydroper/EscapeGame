using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using System.Text.RegularExpressions;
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
        public Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        [SerializeField] private SpriteMap[] spriteMaps;

        public void Awake()
        {
            LoadDialogue();

            if (spriteMaps.Length == 0)
            {
                sprites = Res.I.sprites;
            }
            else
            {
                foreach (var spriteMap in spriteMaps)
                {
                    sprites[spriteMap._name.Normalize().Trim()] = spriteMap.sprite;
                }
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
                    // 允许的格式，开头为空格，开头为\t，开头为-，被“”或""包围
                    bool startWithSpace = this.startWithSpace(line);
                    bool startWithHyphen = this.startWithHyphen(line);
                    bool isQuoted = this.isQuoted(line);
                    if (startWithSpace || startWithHyphen || isQuoted)
                    {
                        if (currentSpeaker is not null)
                        {
                            // 获取对话内容，并去除开头的 \t 以及可能的其他首尾空白
                            string rawContent = "";
                            if (startWithSpace)
                            {
                                rawContent = line.Trim(); // Trim() 会移除首尾所有空白，包括 \t
                                if (this.isQuoted(rawContent))
                                    rawContent = rawContent.Substring(1, rawContent.Length - 2).Trim();
                            }
                            else if (startWithHyphen)
                            {
                                rawContent = line.Substring(1).Trim();
                                if (this.isQuoted(rawContent))
                                    rawContent = rawContent.Substring(1, rawContent.Length - 2).Trim();
                            }
                            else
                            {
                                rawContent = line.Substring(1, line.Length - 2).Trim();
                            }

                            DialogData dialog;

                            //特殊处理旁白的情况
                            if (currentSpeaker == "旁白")
                            {
                               dialog= new DialogData("", rawContent);
                            }
                            else
                            {
                                dialog = new DialogData(currentSpeaker, rawContent);
                            }

                            // 解析音效标记 [sound:文件名]
                            var soundMatch = Regex.Match(rawContent, @"\[sound:([^\]]+)\]");
                            if (soundMatch.Success)
                            {
                                string soundName = soundMatch.Groups[1].Value;
                                dialog.soundEffect = Resources.Load<AudioClip>("Sounds/" + soundName);
                                dialog.content = dialog.content.Replace(soundMatch.Value, "").Trim();//删除音效标记
                            }

                            // 解析动画标记 [anim:触发器名]
                            var animMatch = Regex.Match(rawContent, @"\[anim:([^\]]+)\]");
                            if (animMatch.Success)
                            {
                                dialog.animationTrigger = animMatch.Groups[1].Value;
                                dialog.content = dialog.content.Replace(animMatch.Value, "").Trim();//删除动画标记
                            }
                            parsedDialogs.Add(dialog);
                        }
                    } else {// --- 情况二：当前行不是以 \t 开头，假定为说话人名字或者旁白 ---
                        // 自动去除句尾的“：”
                        currentSpeaker = line.Trim().TrimEnd(':', '：');
                    }
                }
                
                dialogs = parsedDialogs.ToArray();
                // Debug.Log($"Loaded {dialogs.Length} dialogs");
            }
        }
        
        private bool startWithSpace(string line)
        {
            return line.StartsWith(" ") || line.StartsWith("\t");
        }
        private bool startWithHyphen(string line)
        {
            return line.StartsWith("-");
        }
        private bool isQuoted(string line)
        {
            return (line.StartsWith("“") && line.EndsWith("”")) || (line.StartsWith("\"") && line.EndsWith("\""));
        }
    }

    [Serializable]
    public struct DialogData
    {
        public string _name;
        public string content;

        // 解析后的临时数据（不需要序列化）
        [NonSerialized] public AudioClip soundEffect;
        [NonSerialized] public string animationTrigger;

        public DialogData(string name, string content)
        {
            this._name = name;
            this.content = content;
            this.soundEffect = null;
            this.animationTrigger = null;
        }
    }

    [Serializable]
    public struct SpriteMap
    {
        public string _name;
        public Sprite sprite;
    }
}