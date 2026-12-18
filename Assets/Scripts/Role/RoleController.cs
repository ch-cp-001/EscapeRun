using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class RoleController : MonoBehaviour
{
    public TrailRenderer trail;
    [HideInInspector]
    public Rigidbody2D rb;
    [HideInInspector]
    public Animator ani;
    // 身体控制脚本
    [HideInInspector]
    public RoleBodyController rbc;


    // 人物移动速度
    [Header("Speed")]
    public float shortSpeed;
    public float longSpeed;
    public float hSpeed;

    // 控制人物移动
    [Header("MoveAction")]
    public InputAction shortMove;
    public InputAction longMove;
    [HideInInspector]
    public int facing = 1;

    //private int nowFingerId = -1;

    private FSMSystem<RoleController> fsm;

    public bool isDead;
    private Coroutine victoryCoroutine;

    void Awake()
    {
        shortMove.Enable();
        shortMove.performed += ShortMove;
        longMove.Enable();
        longMove.performed += LongMove;

        rb = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
        rbc = GetComponent<RoleBodyController>();
    }

    // 初始化人物
    public void Init()
    {
        if(fsm == null)
        {
            fsm = new FSMSystem<RoleController>(this);
            fsm.AddState("IdleState", new IdleState());
            //fsm.AddState("ShortClickState", new ShortClickState());
            fsm.AddState("ShortMoveState", new ShortMoveState());
            //fsm.AddState("LongClickState", new LongClickState());
            fsm.AddState("LongMoveState", new LongMoveState());
            fsm.AddState("DeadState", new DeadState());
        }

        // 如果禁用了需要重新启用
        gameObject.SetActive(true);
        // 没执行结束就停止
        if (victoryCoroutine != null)
            StopCoroutine(victoryCoroutine);
        
        // 处理彩带
        trail.emitting = false; // 让trail本帧不采样
        trail.Clear();  // 清空之前的采样点
        // 禁用彩带（开始后再重启用）
        trail.enabled = false;

        // 重置位置
        transform.position = Vector3.zero;
        // 重置状态
        if (fsm.currentStateId != "IdleState")
            fsm.ChangeState("IdleState");


    }

    public void ChangeColor(Color color1, Color color2)
    {
        rbc.ChangeColor(color1,color2);
        // 彩带颜色修改
        trail.startColor = color2;
    }

    private void LongMove(InputAction.CallbackContext context)
    {
        // 如果界面动画没有播放完成就先去结束动画
        //if (GameController.Instance.CloseAnimator()) return;

        //if (context.control.device is Touchscreen touchscreen)
        //{
        //    nowFingerId = touchscreen.primaryTouch.touchId.ReadValue();
        //}
        if (IsPointerOverUI()) return;

        fsm.ChangeState("LongMoveState");

    }

    private void ShortMove(InputAction.CallbackContext context)
    {
        // 如果界面动画没有播放完成就先去结束动画
        //if (GameController.Instance.CloseAnimator()) return;
        //if (context.control.device is Touchscreen touchscreen)
        //{
        //    nowFingerId = touchscreen.primaryTouch.touchId.ReadValue();
        //}
        if (IsPointerOverUI()) return;        
        fsm.ChangeState("ShortMoveState");

    }

    private void LateUpdate()
    {
        IsPointerOverUI();
    }

    /// <summary>
    /// 判断本次输入是否发生在 UI 上（触屏 + 鼠标两种都兼容）
    /// </summary>
    private bool IsPointerOverUI()
    {
        Vector2 screenPos = Pointer.current.position.ReadValue();

        var eventData = new PointerEventData(EventSystem.current)
        {
            position = screenPos
        };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        return results.Count > 0;        
    }

    // 改变人物朝向
    public void ChangeFacing()
    {
        if(facing == 1)
        {
            facing = -1;
            transform.rotation = Quaternion.AngleAxis(180,Vector3.up) * transform.rotation;
        }
        else
        {
            facing = 1;
            transform.rotation = Quaternion.identity;
        }
    }

    // 人物死亡方法
    public void Dead()
    {
        // 处理彩带
        trail.emitting = false; // 让trail不采样
        trail.Clear();  // 清空之前的采样点
        // 隐藏人物
        fsm.ChangeState("DeadState");
    }

    // 复活方法
    public void Resurrection()
    {
        fsm.ChangeState("IdleState");
        // 重置人物位置
        transform.position = new Vector3(0,transform.position.y,0);
        trail.emitting = true;
    }

    // 胜利
    public void Victory()
    {
        // 切换表情
        rbc.ChangeFace(2);
        victoryCoroutine = StartCoroutine(DoVictory());
    }

    IEnumerator DoVictory()
    {
        // 5次，间隔0.5秒切换方向移动
        for(int i = 0; i < 5; i++)
        {
            ChangeFacing();
            rb.velocity = new Vector2(1 * facing * shortSpeed, -1 * hSpeed);
            yield return new WaitForSeconds(0.5f); ;
        }

        GameController.Instance.GameOverAnimator();
    }
}

class IdleState : State<RoleController>
{
    public override void OnEnter()
    {
        P.ani.SetBool("Run",false);
        P.rb.velocity = Vector3.zero;
    }

    public override void OnLeave()
    {
        P.ani.SetBool("Run", true);
    }    
}

// 表示触发短按的状态
//class ShortClickState : State<RoleController>
//{

//}
// 表示短按后移动
class ShortMoveState : State<RoleController>
{
    public override void OnEnter()
    {
        LevelMgr.Instance.StartGame();
        // 需要改变任人物朝向并且需要设置一个水平速度
        P.ChangeFacing();
        P.rb.velocity = new Vector2(1 * P.facing * P.shortSpeed, -1 * P.hSpeed);
        AudioMgr.Instance.PlayAudio(E_AudioType.Ski);

        if(P.trail.enabled == false)
        {
            P.trail.enabled = true;
            P.trail.emitting = true;
        }
    }
}
// 表示触发长按的状态
//class LongClickState : State<RoleController>
//{

//}
// 表示长按后移动
class LongMoveState : State<RoleController>
{
    public override void OnEnter()
    {
        LevelMgr.Instance.StartGame();
        // 需要改变任人物朝向并且需要设置一个水平速度
        P.ChangeFacing();
        P.rb.velocity = new Vector2(1 * P.facing * P.longSpeed, -1 * P.hSpeed);
        // 播放滑雪音效
        AudioMgr.Instance.PlayAudio(E_AudioType.Ski);
        if (P.trail.enabled == false)
        {
            P.trail.enabled = true;
            P.trail.emitting = true;
        }
    }
}
// 表示死亡的状态
class DeadState : State<RoleController>
{
    public override void OnEnter()
    {
        P.isDead = true;
        P.gameObject.SetActive(false);
    }

    public override void OnLeave()
    {
        P.isDead = false;
        P.gameObject.SetActive(true);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
    }
}