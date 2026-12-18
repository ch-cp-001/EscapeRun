using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// 数据持久化存储中心
public class SaveMgr : MonoBehaviour
{
    private SaveData data;
    // 需要存储的数据有哪些
    // 当前关卡，关卡最好进度（分数），设置（音效和激励语开关状态）
    private void Awake()
    {
        data = SerializerTool.Instance.DeSerialize<SaveData>();
        if (data == null) return;
        // 设置音效
        AudioMgr.Instance.SetState(data.audioOpen);
        // 设置激励语
        GameController.Instance.SetJiLiOpen(data.jiLiOpen);
        GameController.Instance.InitSettingBtnState();
        // 设置关卡和进度
        LevelMgr.Instance.ReadLocalDate(data.nowLevel, data.nowLevelMaxScore);
    }

    public void OnDestroy()
    {
        // 读取当前数据
        if(data == null)
        {
            data = new SaveData();
        }
        data.audioOpen = AudioMgr.Instance.GetState();
        data.jiLiOpen = GameController.Instance.GetJiLiState();
        data.nowLevel = LevelMgr.Instance.GetNowLevel();
        data.nowLevelMaxScore = LevelMgr.Instance.GetNowLevelMaxScore();
        SerializerTool.Instance.Serialize(data);
    }

    // 手机端存储用
    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            // 读取当前数据
            if (data == null)
            {
                data = new SaveData();
            }
            data.audioOpen = AudioMgr.Instance.GetState();
            data.jiLiOpen = GameController.Instance.GetJiLiState();
            data.nowLevel = LevelMgr.Instance.GetNowLevel();
            data.nowLevelMaxScore = LevelMgr.Instance.GetNowLevelMaxScore();
            SerializerTool.Instance.Serialize(data);
        }
    }

}

[Serializable]
public class SaveData
{
    // 当前关卡
    public int nowLevel;
    // 关卡最好成绩进度
    public int nowLevelMaxScore;
    // 音效
    public bool audioOpen;
    // 激励语
    public bool jiLiOpen;
}