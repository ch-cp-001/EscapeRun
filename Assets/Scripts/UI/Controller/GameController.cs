using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.UI.CanvasScaler;

public class GameController : MonoBehaviour
{
    private static GameController instance;
    public static GameController Instance => instance;

    private GameView view;
    // 标识按钮显示隐藏状态
    private bool btnListShow;
    

    // 按钮移动速度
    public float btnListMoveSpeed;
    private Vector2 btnListMoveDir;
    private bool isMove;

    // 标识游戏开始时播放按钮变大动画
    private bool ani1;
    // 标识游戏开始时播放遮罩消失动画
    private bool ani3;
    // 标识开始游戏时播放按钮变小动画
    private bool ani2;
    // 标识开始游戏时播放教程消失动画
    private bool ani4;
    // 标识人物死亡时播放遮罩出现动画
    private bool ani5;
    // 标识游戏结束时播放遮罩出现动画
    private bool ani6;
    
    
    // 倒计时时间
    public int time;
    // 保存的倒计时协程对象
    Coroutine doTimeCoroutine;

    // 是否开启激励语
    private bool jiLiOpen = true;


    private void Awake()
    {
        instance = this;
        view = gameObject.GetComponent<GameView>();
    }

    void Start()
    {
        // 添加设置按钮事件监听
        view.btnSetting.onClick.AddListener(ShowBtnList);
        // 添加音效控制按钮事件监听
        view.btnMusic.onClick.AddListener(OpenMusic);
        // 添加激励语按钮事件监听
        view.btnLan.onClick.AddListener(OpenLan);
        // 添加复活按钮事件监听
        view.btnResurrection.onClick.AddListener(RoleResurrection);        
    }

    // 人物复活
    private void RoleResurrection()
    {
        // ui方面要关闭倒计时，隐藏复活按钮，遮罩消失
        if(doTimeCoroutine != null)
            StopCoroutine(doTimeCoroutine);
        view.imgDeadMask.gameObject.SetActive(false);
        view.btnResurrection.gameObject.SetActive(false);
        view.texTime.gameObject.SetActive(false);
        // 人物方面交给关卡管理器处理
        LevelMgr.Instance.RoleResurrection();
    }

    // 初始化方法，每关加载就调用
    public void Init()
    {
        BeginAnimator();

        // 初始化当前关卡
        view.texNowLevel.text = LevelMgr.Instance.GetNowLevel().ToString();
        // 初始化下一关
        view.texNextLevel.text = (LevelMgr.Instance.GetNowLevel() + 1).ToString();
        // 初始化分数
        view.texScore.text = "0";
        // 初始化当前关卡进度
        UpdateProgress(0);

        UpdateMaxProgress();
        // 隐藏激励文字
        view.texJiLi.gameObject.SetActive(false);
        // 隐藏通关文字
        view.texVictory.gameObject.SetActive(false);
    }

    // 处理UI颜色
    public void InitUIColor(Color color)
    {
        view.imgNowLevelBk.color = color;
        view.imgNextLevelBk.color = color;
        view.imgProgress.color = color;
        view.imgProgressBk.color = color;
        view.texNextLevel.color = color;
        view.imgProgressNumBk.color = color;
    }

    // 更新进度
    public void UpdateProgress(int progress)
    {
        view.imgProgress.rectTransform.sizeDelta = new Vector2(4*progress, 40);
        view.imgProgressNumBk.rectTransform.anchoredPosition = new Vector2(-150 + 4* progress, -290);
        view.texProgressNum.text = progress+"%";
    }

    public void UpdateMaxProgress()
    {
        // 初始化当前关卡最好成绩进度
        int maxProgress = LevelMgr.Instance.GetNowLevelMaxProgress();
        if (maxProgress > 0)
        {
            view.imgMaxProgress.gameObject.SetActive(true);
            view.texMaxProgressNum.gameObject.SetActive(true);
            view.imgMaxProgressNumBk.gameObject.SetActive(true);
            view.imgMaxProgress.rectTransform.sizeDelta = new Vector2(maxProgress * 4, 40);
            view.texMaxProgressNum.text = maxProgress + "%";
            view.imgMaxProgressNumBk.rectTransform.anchoredPosition = new Vector2(-150 + 4 * maxProgress, -290);
        }
        else
        {
            view.imgMaxProgress.gameObject.SetActive(false);
            view.texMaxProgressNum.gameObject.SetActive(false);
            view.imgMaxProgressNumBk.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (LevelMgr.Instance.GetGameState())
        {
            // 更新分数
            view.texScore.text = LevelMgr.Instance.GetAllScore().ToString();
            // 更新进度
            UpdateProgress(LevelMgr.Instance.GetProgress());
        }

        if (ani1)
        {
            view.btnSetting.transform.localScale = Vector3.Lerp(view.btnSetting.transform.localScale, Vector3.one, Time.deltaTime*10);
            if (view.btnSetting.transform.localScale == Vector3.one)
            {
                ani1 = false;
            }
        }
        if (ani3)
        {
            Color color = view.imgBeginMask.color;
            color.a = Mathf.Lerp(color.a, 0, Time.deltaTime*10);
            view.imgBeginMask.color = color;
            if (view.imgBeginMask.color.a <= 0.01)
            {
                view.imgBeginMask.gameObject.SetActive(false);
                ani3 = false;
            }
        }
        if (ani2)
        {
            view.btnSetting.transform.localScale = Vector3.Lerp(view.btnSetting.transform.localScale, Vector3.zero, Time.deltaTime*10);
            if (view.btnSetting.transform.localScale == Vector3.zero)
            {
                view.btnSetting.gameObject.SetActive(false);
                ani2 = false;
            }
        }
        if (ani4)
        {
            view.teachGroup.alpha = Mathf.Lerp(view.teachGroup.alpha,0,Time.deltaTime * 10);
            if (view.teachGroup.alpha <= 0.01)
            {
                view.teachGroup.alpha = 0;
                ani4 = false;
            }
        }
        if (ani5)
        {
            Color color = view.imgDeadMask.color;
            color.a = Mathf.Lerp(color.a, 0.5f, Time.deltaTime);
            view.imgDeadMask.color = color;
            if (view.imgDeadMask.color.a >= 0.5f)
            {
                ani5 = false;
            }
        }
        if (ani6)
        {
            Color color = view.imgDeadMask.color;
            color.a = Mathf.Lerp(color.a, 0.5f, Time.deltaTime*10);
            view.imgDeadMask.color = color;
            if (view.imgDeadMask.color.a >= 0.45f)
            {
                ani6 = false;
                // 遮罩动画结束，加下来需要重置关卡，这里处理UI部分，其他交给LevelMgr
                view.imgDeadMask.gameObject.SetActive(false);
                // 更新最好成绩进度，等levelmgr修改好后再执行
                //UpdateMaxProgress();
                LevelMgr.Instance.InitLevel();
            }
        }
        
        if (isMove)
            view.btnListTran.Translate(btnListMoveDir * btnListMoveSpeed * Time.deltaTime);
    }

    // 控制按钮下拉框的显示隐藏 
    private void ShowBtnList()
    {
        // 如果当前是显示的则隐藏
        if (btnListShow)
            // 先让整体上移，然后再隐藏            
            StartCoroutine(DoBtnHide());
        else
            StartCoroutine(DoBtnShow());
    }
    // 协程控制按钮列表显示
    IEnumerator DoBtnHide()
    {
        view.btnSetting.GetComponent<Image>().raycastTarget = false;
        btnListMoveDir = Vector2.up;
        isMove = true;
        yield return new WaitForSeconds(0.1f);
        isMove = false;
        view.btnListTran.gameObject.SetActive(false);
        btnListShow = false;
        view.btnSetting.GetComponent<Image>().raycastTarget = true;
    }
    // 协程控制按钮列表隐藏
    IEnumerator DoBtnShow()
    {
        view.btnListTran.gameObject.SetActive(true);
        view.btnSetting.GetComponent<Image>().raycastTarget = false;
        btnListMoveDir = Vector2.down;
        isMove = true;
        yield return new WaitForSeconds(0.1f);
        isMove = false;        
        btnListShow = true;
        view.btnSetting.GetComponent<Image>().raycastTarget = true;
    }

    // 初始化激励和音效按钮状态
    public void InitSettingBtnState()
    {
        if (AudioMgr.Instance.GetState())
        {
            view.btnMusic.GetComponent<Image>().sprite = Resources.Load<Sprite>("ArtRes/UI/MusicOn");
            view.imgMusicBk.sprite = Resources.Load<Sprite>("ArtRes/UI/BkOn");
        }
        else
        {
            view.btnMusic.GetComponent<Image>().sprite = Resources.Load<Sprite>("ArtRes/UI/MusicOff");
            view.imgMusicBk.sprite = Resources.Load<Sprite>("ArtRes/UI/BkOff");
        }

        if (jiLiOpen)
        {
            view.btnLan.GetComponent<Image>().sprite = Resources.Load<Sprite>("ArtRes/UI/YeahOn");
            view.imgLanBk.sprite = Resources.Load<Sprite>("ArtRes/UI/BkOn");
        }
        else
        {
            view.btnLan.GetComponent<Image>().sprite = Resources.Load<Sprite>("ArtRes/UI/YeahOff");
            view.imgLanBk.sprite = Resources.Load<Sprite>("ArtRes/UI/BkOff");
        }
    }

    // 控制音效按钮状态
    private void OpenMusic()
    {
        // 此处需要根据音效管理中心的状态决定
        if (AudioMgr.Instance.GetState())
        {
            // 当前正在播放，调整为不播放
            view.btnMusic.GetComponent<Image>().sprite = Resources.Load<Sprite>("ArtRes/UI/MusicOff");
            view.imgMusicBk.sprite = Resources.Load<Sprite>("ArtRes/UI/BkOff");
            AudioMgr.Instance.ChangeMusic();
        }
        else
        {
            // 当前处于不播放音效状态，改为播放
            view.btnMusic.GetComponent<Image>().sprite = Resources.Load<Sprite>("ArtRes/UI/MusicOn");
            view.imgMusicBk.sprite = Resources.Load<Sprite>("ArtRes/UI/BkOn");
            AudioMgr.Instance.ChangeMusic();
        }
    }

    // 设置激励语开关
    public void SetJiLiOpen(bool value)
    {
        if (jiLiOpen == value) return;
        jiLiOpen = value;
    }

    // 控制激励语开关
    private void OpenLan()
    {
        if (jiLiOpen)
        {
            jiLiOpen = false;
            view.btnLan.GetComponent<Image>().sprite = Resources.Load<Sprite>("ArtRes/UI/YeahOff");
            view.imgLanBk.sprite = Resources.Load<Sprite>("ArtRes/UI/BkOff");
        }
        else
        {
            jiLiOpen = true;
            view.btnLan.GetComponent<Image>().sprite = Resources.Load<Sprite>("ArtRes/UI/YeahOn");
            view.imgLanBk.sprite = Resources.Load<Sprite>("ArtRes/UI/BkOn");
        }
    }

    // 获取激励开关状态
    public bool GetJiLiState()
    {
        return jiLiOpen;
    }
    

    // 每关开始加载时的动画：
    public void BeginAnimator()
    {
        // 设置按钮大小从0到1
        ani1 = true;
        view.btnSetting.gameObject.SetActive(true);
        view.btnSetting.transform.localScale = Vector3.zero;
        //view.btnSetting.transform.localScale = Vector3.Lerp(view.btnSetting.transform.localScale,Vector3.one,Time.deltaTime);
        // 遮罩的A通道从1到0，然后隐藏
        view.imgBeginMask.gameObject.SetActive(true);
        Color color = view.imgBeginMask.color;
        color.a = 1;
        view.imgBeginMask.color = color;
        ani3 = true;
        // 隐藏的教程图片和文字直接显示出来
        view.teachGroup.alpha = 1;
    }

    // 游戏开始时的动画
    public void GameStartAnimator()
    {
        // 隐藏设置按钮 Scale从1到0
        ani2 = true;
        view.btnSetting.transform.localScale = Vector3.one;

        // 隐藏教程图片和文字
        ani4 = true;
        view.teachGroup.alpha = 1;

        // 如果设置按钮列表页打开了则需要隐藏
        if(btnListShow)
            StartCoroutine(DoBtnHide());
    }

    // 人物死亡后UI动画
    public void RoleDeadAnimator()
    {
        // 遮罩透明度从0到0.5
        ani5 = true;
        view.imgDeadMask.gameObject.SetActive(true);
        Color color = Color.black;
        color.a = 0;
        view.imgDeadMask.color = color;

        // 显示复活按钮和倒计时数字
        view.btnResurrection.gameObject.SetActive(true);
        view.texTime.gameObject.SetActive(true);
        doTimeCoroutine = StartCoroutine(DoTime());
    }

    // 倒计时
    IEnumerator DoTime()
    {
        for(int i = time; i >= 0; i--)
        {
            view.texTime.text = i.ToString();
            yield return new WaitForSeconds(1);
        }
        // 结束之后说明没有点击复活按钮，那就重新加载并初始化关卡
        // 隐藏倒计时和复活按钮
        view.btnResurrection.gameObject.SetActive(false);
        view.texTime.gameObject.SetActive(false);
        // 然后遮罩透明度从0到0.8，  
        GameOverAnimator();        
    }

    // 播放动画时如果玩家点击了界面就直接结束动画
    public bool CloseAnimator()
    {
        bool res = false;
        if (ani1)
        {
            view.btnSetting.transform.localScale = Vector3.one;
            ani1 = false;
            res = true;
        }
        if (ani2)
        {
            view.btnSetting.transform.localScale = Vector3.zero;            
            view.btnSetting.gameObject.SetActive(false);
            ani2 = false;
        }
        if (ani3)
        {
            view.imgBeginMask.gameObject.SetActive(false);
            ani3 = false;
            res = true;
        }
        if (ani4)
        {
            view.teachGroup.alpha = 0;
            ani4 = false;
        }
        return res;
    }

    // 播放GameOver动画
    public void GameOverAnimator()
    {
        // 遮罩透明度从0到0.8
        ani6 = true;
        view.imgDeadMask.gameObject.SetActive(true);
        Color color = Color.white;
        color.a = 0;
        view.imgDeadMask.color = color;
    }

    // 显示关卡通关文本
    public void ShowVictory(int levelNum)
    {
        view.texVictory.gameObject.SetActive(true);
        view.texVictory.text = "关卡"+levelNum+"完成！";
    }

    // 显示激励文本
    public void ShowJiLi(string tex)
    {
        if (!jiLiOpen) return;
        view.texJiLi.gameObject.SetActive(true);
        view.texJiLi.text = tex;
    }

    // 隐藏激励语
    public void HideJiLi()
    {
        view.texJiLi.gameObject.SetActive(false);
    }
}
