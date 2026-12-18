using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioMgr:MonoBehaviour
{
    private static AudioMgr instance;
    public static AudioMgr Instance => instance;
    // 背景音乐的播放组件
    private AudioSource audioSource;
    private AudioSource skiAudio;
    // 标识音乐音效的开关状态
    private bool isPlaying = true;

    // 用于管理其他音效组件
    private List<AudioSource> audioList = new List<AudioSource>();
    // 存放播放完毕的 音效组件
    private List<AudioSource> audioOverList = new List<AudioSource>();
    // 用于清理audioList中播放结束的音效
    private List<AudioSource> audioCleanList;
    // 设置同时存在的最大音效组件数量
    private int listMaxNum = 10;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            Debug.Log("音乐源组件缺失");
        else
            audioSource.volume = 0.5f;

    }

    // 提供给外部使用的获取音乐音效状态方法
    public bool GetState()
    {
        return isPlaying;
    }

    public void SetState(bool value)
    {
        if (isPlaying == value) return;
        ChangeMusic();
    }

    // 改变音乐播放状态
    public void ChangeMusic()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        // 当前正常播放，切换为静音
        if (isPlaying)
        {
            
            audioSource.mute = true;
            isPlaying = false;
        }
        else
        {
            audioSource.mute = false;
            isPlaying = true;
        }
    }

    // 清理audioList中播放结束的组件
    private void AudioClean()
    {
        if (audioList.Count > 0)
        {
            audioCleanList = new List<AudioSource>();
            for (int i=0;i<audioList.Count;i++)
            {
                if (!audioList[i].isPlaying)
                    audioCleanList.Add(audioList[i]);
            }

            if(audioCleanList.Count > 0)
            {
                for(int i=0;i<audioCleanList.Count;i++)
                {
                    if (audioList.Contains(audioCleanList[i]))
                    {
                        audioOverList.Add(audioCleanList[i]);
                        audioList.Remove(audioCleanList[i]);
                    }
                }
            }
            audioCleanList.Clear();
        }
    }

    // 获取可用的音效组件
    private AudioSource GetUserfulAudio()
    {
        AudioSource newAudio;
        // 创建的音效组件数量小于最大数量则可直接创建新的
        if (audioOverList.Count + audioList.Count < listMaxNum)
        {
            // 当前没有可用的
            if(audioOverList.Count == 0)
            {
                //先执行清理程序尝试释放之前的Audio组件
                AudioClean();
                // 依然没有可用组件就重新创建
                if (audioOverList.Count == 0)
                {
                    newAudio = gameObject.AddComponent<AudioSource>();
                    // 取消播放循环
                    newAudio.loop = false;
                    newAudio.volume = 0.3f;
                    audioList.Add(newAudio);

                    return newAudio;
                }
                else
                {
                    newAudio = audioOverList[0];
                    audioOverList.RemoveAt(0);
                    audioList.Add(newAudio);
                    return newAudio;
                } 
            }
            else
            {
                newAudio = audioOverList[0];
                audioOverList.RemoveAt(0);
                audioList.Add(newAudio);
                return newAudio;
            }
        }
        // 创建的音效组件数量大于最大数量则不可创建新的，直接找旧的来用
        else
        {
            newAudio = audioList[0];
            audioList.RemoveAt(0);
            audioList.Add(newAudio);
            return newAudio;
        }
        
    }

    // 播放音效
    public void PlayAudio(E_AudioType audioType)
    {
        // 整体设置为不播放音效，则不需要执行下面的逻辑
        if (!isPlaying) return;
        switch (audioType)
        {
            case E_AudioType.Dead:
            case E_AudioType.Fever:
            case E_AudioType.LevelUp:
            case E_AudioType.Perfect:
                AudioSource newAudio = GetUserfulAudio();
                newAudio.clip = Resources.Load<AudioClip>("Music/"+audioType.ToString());
                
                newAudio.Play();
                break;
            case E_AudioType.Ski:
                // 第一次调用滑雪音效时加载音效并附加到创建的组件中
                if(skiAudio == null)
                {
                    skiAudio = gameObject.AddComponent<AudioSource>();
                    // 从Resources文件夹中加载对应音效文件
                    skiAudio.clip = Resources.Load<AudioClip>("Music/Ski");
                    // 取消播放循环
                    skiAudio.loop = false;
                    skiAudio.volume = 0.02f;
                }
                // 每次点击滑雪会重新播放
                skiAudio.Play();
                break;
            
        }
    }
}

public enum E_AudioType
{
    Dead,
    Fever,
    LevelUp,
    Perfect,
    Ski
}
