using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    private GameView view;
    // 标识按钮显示隐藏状态
    private bool btnListShow;
    

    // 按钮移动速度
    public float btnListMoveSpeed;
    private Vector2 btnListMoveDir;
    private bool isMove;

    void Start()
    {
        view = gameObject.GetComponent<GameView>();
        // 添加设置按钮事件监听
        view.btnSetting.onClick.AddListener(ShowBtnList);
        // 添加音效控制按钮事件监听
        view.btnMusic.onClick.AddListener(OpenMusic);
        // 添加激励语按钮事件监听
        view.btnLan.onClick.AddListener(OpenLan);
    }


    void Update()
    {
        if(isMove)
            view.btnListTran.Translate(btnListMoveDir*btnListMoveSpeed*Time.deltaTime);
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
}
