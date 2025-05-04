using System;
using System.Collections;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
/*
 * Manager，
 * 单例
 * 管理文字的显示，
 * 由其他方法调用显示哪段对话（即具体剧情流程交由其他脚本控制，本脚本只负责管理和显示）
 */
namespace Dialog
{
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager I;
        void Awake()
        {
            I = this;
            I.isPlaying = false;
        }

        [Header("对话框组件")] 
        public GameObject _dialogueBox;
        public Image _avatar;
        public TMP_Text _name;
        public TMP_Text _content;
        public Dialogue curDialogue;
        [Header("对话参数")]
        public float wordWaitingTime = 0.1f;
        public float pageWaitingTime = 1f;
        public int curIndex;
        public bool isAnimating;
        public bool autoPlay;
        
        public void SetDialogue(Dialogue dialogue, bool auto = false, bool play = true)
        {
            curDialogue = dialogue;
            curIndex = -1;
            autoPlay = auto;
            if (play)
            {
                PlayDialogue();
                // Debug.Log("Start Play" + dialogue.name);
            }
        }

        public static event Action OnDialoguePlayed;
        public static event Action OnDialogueFinished;
        public bool isPlaying;
        public void PlayDialogue()
        {
            OnDialoguePlayed?.Invoke();
            isPlaying = true;
            _dialogueBox.SetActive(true);
            NextPage();
        }

        public void StopDialogue()
        {
            OnDialogueFinished?.Invoke();
            isPlaying = false;
            _dialogueBox.SetActive(false);
            StopCoroutine(ShowDialogueAnimation());
        }

        IEnumerator ShowDialogueAnimation()
        {
            // 逐字显示当前content
            isAnimating = true;
            _content.text = "";
            string content = curDialogue.dialogs[curIndex].content;
            foreach (char c in content)
            {
                if (!isAnimating) break;
                _content.text += c;
                yield return new WaitForSeconds(wordWaitingTime);
            }
            if (autoPlay)
                yield return new WaitForSeconds(pageWaitingTime);
            isAnimating = false;

            if (autoPlay)
            {   // 自动播放自动进入下一页
                NextPage();
            }
        }

        void NextPage()
        {
            curIndex++;
            if (curIndex >= curDialogue.dialogs.Length)
            {// 播放完成，结束播放
                StopDialogue();
                return;
            }
            // 设置名字和头像
            string _name_ = curDialogue.dialogs[curIndex]._name;
            _name.text = Regex.Replace(_name_, "（.*?）", "");
            if (curDialogue.sprites.TryGetValue(_name_, out Sprite _sprite_))
            {
                _avatar.gameObject.SetActive(true);
                _avatar.sprite = _sprite_;
            }
            else
            {
                _avatar.gameObject.SetActive(false);
            }

            StartCoroutine(ShowDialogueAnimation());
        }

        private void Start()
        {
            _dialogueBox.SetActive(false);
        }

        void Update()
        {
            // 当正在播放时，
            // 如果正在显示动画，打断动画并立即显示全部文字；
            // 如果没有在显示动画，则说明播放完成，进入下一段播放
            // 如果启用自动播放，禁止操作
            if (!autoPlay && isPlaying &&
                Input.GetMouseButtonDown(0))
            {
                if (isAnimating)
                {
                    StopCoroutine(ShowDialogueAnimation());
                    isAnimating = false;
                    _content.text = curDialogue.dialogs[curIndex].content;
                }
                else
                {
                    NextPage();
                }
            }
            
            if (isDebugMode)
                StopDialogue();
        }

        [SerializeField] private bool isDebugMode;
    }
}
