using System;
using System.Collections;
using System.Collections.Generic;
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
    [RequireComponent(typeof(AudioSource))]
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager I;
        public AudioSource audioSource;     // 后面换成玩家身上的audioSource
        public Animator[] Animators;
        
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
        public bool lockMovement = true;
        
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
            _dialogueBox.gameObject.SetActive(true);
            // Debug.Log("开始对话");
            NextPage();

            if(Res.I is not null)
            {
                // 限制玩家操作（但感觉直接disable更好？）
                Res.I.HUDMain.SetActive(false);
                Res.I.Toolbar.SetActive(false);
                if (lockMovement)
                    Res.I.playerController.LockAll();
            }
        }

        public void StopDialogue()
        {
            OnDialogueFinished?.Invoke();
            isPlaying = false;
            _dialogueBox.SetActive(false);
            // 停止所有活跃协程
            foreach (var coroutine in activeCoroutines)
            {
                if (coroutine != null)
                    StopCoroutine(coroutine);
            }

            if (Res.I is not null)
            {
                // 解锁玩家操作
                Res.I.HUDMain.SetActive(true);
                Res.I.Toolbar.SetActive(true);
                Res.I.playerController.UnlockAll();
                lockMovement = true;
            }
        }

        IEnumerator ShowDialogueAnimation()
        {
            // 获取当前对话
            var currentDialog = curDialogue.dialogs[curIndex];

            // 播放音效（如果有）
            if (currentDialog.soundEffect != null)
            {
                // 确保有AudioSource组件
                if (audioSource == null)
                {
                    audioSource = gameObject.GetComponent<AudioSource>();
                }
                var coroutine = StartCoroutine(FadeAndPlay(currentDialog.soundEffect, 1f));
                activeCoroutines.Add(coroutine);
                Debug.Log("正在播放: " + currentDialog.soundEffect.name);

            }

            // 触发动画（如果有）
            if (!string.IsNullOrEmpty(currentDialog.animationTrigger))
            {
                var coroutine=StartCoroutine(TriggerAnimation(currentDialog.animationTrigger));
                activeCoroutines.Add(coroutine);
                Debug.Log("触发动画: " + currentDialog.animationTrigger);
            }

            // 逐字显示当前content
            isAnimating = true;
            _content.text = "";
            string content = curDialogue.dialogs[curIndex].content;
            int i = 0;
            while (i < content.Length)
            {
                if (!isAnimating) break;

                // 如果遇到标签，直接跳到标签后第一个“字”显示
                if (content[i] == '<')
                {
                    // 复制标签
                    while (i < content.Length && content[i] != '>') 
                    {
                        _content.text += content[i];
                        i++;
                    }

                    if (i < content.Length && content[i] == '>')
                    {
                        _content.text += content[i]; // 加上 '>'
                        i++;
                    }
                }

                // 正常字符
                _content.text += content[i];
                i++;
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

        IEnumerator FadeAndPlay(AudioClip newClip, float fadeTime = 0.5f)
        {
            if (audioSource == null || newClip == null) yield break;
            // 淡出当前音频
            if (audioSource.isPlaying)
            {
                float startVolume = audioSource.volume;
                while (audioSource.volume > 0)
                {
                    audioSource.volume -= startVolume * Time.deltaTime / fadeTime;
                    yield return null;
                }
                audioSource.Stop();
                audioSource.volume = startVolume;
            }

            // 播放新音频
            audioSource.PlayOneShot(newClip);
        }
        IEnumerator TriggerAnimation(string triggerName)
        {
            foreach (var animator in Animators)
            {
                if (animator == null)
                {
                    Debug.LogWarning("动画控制器为空");
                    continue;
                }

                // 仅遍历Trigger类型的参数
                foreach (var param in animator.parameters)
                {
                    if (param.type != AnimatorControllerParameterType.Trigger) continue;
                    if (param.name == triggerName)
                    {
                        animator.SetTrigger(triggerName);
                        break; // 找到后立即停止遍历参数
                    }
                }

                yield return null;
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

            var coroutine=StartCoroutine(ShowDialogueAnimation());
            activeCoroutines.Add(coroutine);
        }

        private void Start()
        {
            //_dialogueBox.SetActive(false);
        }

        void Update()
        {
            // 如果正在暂停，拒绝交互
            if (Res.I!=null&&Res.I.menuState == MenuState.OPENING)//开始场景没有res
                return;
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
        private List<Coroutine> activeCoroutines = new List<Coroutine>();
        
        // 仅订阅一次开始
        public void SubscribePlayOnce(Action callback)
        {
            Action handler = null;
            handler = () =>
            {
                callback?.Invoke();
                OnDialoguePlayed -= handler;
            };
            OnDialoguePlayed += handler;
        }
        // 仅订阅一次结束
        public void SubscribeFinishOnce(Action callback)
        {
            Action handler = null;
            handler = () =>
            {
                callback?.Invoke();
                OnDialogueFinished -= handler;
            };
            OnDialogueFinished += handler;
        }
    }
}
