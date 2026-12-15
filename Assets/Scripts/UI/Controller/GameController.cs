using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        view = gameObject.GetComponent<GameView>();
        // 添加设置按钮事件监听
        view.btnSetting.onClick.AddListener(ShowBtnList);
        // 添加音效控制按钮事件监听
        view.btnMusic.onClick.AddListener(OpenMusic);
        // 添加激励语按钮事件监听
        view.btnLan.onClick.AddListener(OpenLan);

        Init();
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

        // 初始化当前关卡最好成绩进度
        int maxProgress = LevelMgr.Instance.GetNowLevelMaxProgress();
        if(maxProgress > 0)
        {
            view.imgMaxProgress.rectTransform.sizeDelta = new Vector2(maxProgress, 40);
            view.texMaxProgressNum.text = maxProgress + "%";
            view.imgMaxProgressNumBk.rectTransform.anchoredPosition = new Vector2(-150 + 4*maxProgress, 0);
        }
        
    }

    // 更新进度
    public void UpdateProgress(int progress)
    {
        view.imgProgress.rectTransform.sizeDelta = new Vector2(4*progress, 40);
        view.imgProgressNumBk.rectTransform.anchoredPosition = new Vector2(-150 + 4* progress, 0);
        view.texProgressNum.text = progress+"%";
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
            view.btnSetting.transform.localScale = Vector3.Lerp(view.btnSetting.transform.localScale, Vector3.one, Time.deltaTime);
            if (view.btnSetting.transform.localScale == Vector3.one)
            {
                ani1 = false;
            }
        }
        if (ani3)
        {
            Color color = view.imgBeginMask.color;
            color.a = Mathf.Lerp(color.a, 0, Time.deltaTime);
            view.imgBeginMask.color = color;
            if (view.imgBeginMask.color.a <= 0.01)
            {
                view.imgBeginMask.gameObject.SetActive(false);
                ani3 = false;
            }
        }
        if (ani2)
        {
            view.btnSetting.transform.localScale = Vector3.Lerp(view.btnSetting.transform.localScale, Vector3.zero, Time.deltaTime);
            if (view.btnSetting.transform.localScale == Vector3.zero)
            {
                view.btnSetting.gameObject.SetActive(false);
                ani2 = false;
            }
        }
        if (ani4)
        {
            view.teachGroup.alpha = Mathf.Lerp(view.teachGroup.alpha,0,Time.deltaTime);
            if(view.teachGroup.alpha <= 0.01) ani4 = false;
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

    // 控制激励语开关
    private void OpenLan()
    {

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
    }
}
