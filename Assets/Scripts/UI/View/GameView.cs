using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameView : MonoBehaviour
{
    // 设置按钮
    public Button btnSetting;
    // 音乐按钮
    public Button btnMusic;
    // 音乐按钮背景
    public Image imgMusicBk;
    // 激励语按钮
    public Button btnLan;
    // 激励按钮背景
    public Image imgLanBk;
    // 音乐和激励语按钮整体
    public Transform btnListTran;

    // 当前关卡文本
    public TextMeshProUGUI texNowLevel;
    // 下一关卡文本
    public TextMeshProUGUI texNextLevel;
    // 进度条背景
    public Image imgProgressBk;
    // 当前关卡进度条
    public Image imgProgress;
    // 最好成绩进度条
    public Image imgMaxProgress;
    
    // 进度标注背景
    public Image imgProgressNumBk;
    // 进度标注数字
    public TextMeshProUGUI texProgressNum;
    
    // 最好进度标注背景
    public Image imgMaxProgressNumBk;
    // 最好进度标注数字
    public TextMeshProUGUI texMaxProgressNum;

    // 得分
    public TextMeshProUGUI texScore;
    
    // 短按文本
    public TextMeshProUGUI texShort;
    // 长按文本
    public TextMeshProUGUI texLong;
    // 短按图片
    public Image imgShort;
    // 长按图片
    public Image imgLong;

    // 教程部分
    public CanvasGroup teachGroup;

    // 开始遮罩
    public Image imgBeginMask;
    // 死亡遮罩
    public Image imgDeadMask;
    // 复活按钮
    public Button btnResurrection;
    // 倒计时
    public TextMeshProUGUI texTime;

    // 通关文本
    public TextMeshProUGUI texVictory;
    // 激励语
    public TextMeshProUGUI texJiLi;

    // 当前关卡数字背景
    public Image imgNowLevelBk;
    // 下一关数字背景
    public Image imgNextLevelBk;

}
