using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class RoleController : MonoBehaviour
{
    private Rigidbody2D rb;
    // 人物移动速度
    [Header("Speed")]
    public float shortSpeed;
    public float longSpeed;
    public float hSpeed;

    // 控制人物移动
    [Header("MoveAction")]
    public InputAction shortMove;
    public InputAction longMove;

    private int facing = 1;
    void Awake()
    {
        shortMove.Enable();
        shortMove.performed += ShortMove;
        longMove.Enable();
        longMove.performed += LongMove;

        rb = GetComponent<Rigidbody2D>();
    }

    private void LongMove(InputAction.CallbackContext context)
    {
        if (IsPointerOverUI(context)) return;
        LevelMgr.Instance.StartGame();
        Debug.Log("长按触发");
        // 需要改变任人物朝向并且需要设置一个水平速度
        ChangeFacing();
        rb.velocity = new Vector2(1 * facing * longSpeed, -1 * hSpeed);
    }

    private void ShortMove(InputAction.CallbackContext context)
    {
        if (IsPointerOverUI(context)) return;
        LevelMgr.Instance.StartGame();
        Debug.Log("短按触发");
        // 需要改变任人物朝向并且需要设置一个水平速度
        ChangeFacing();
        rb.velocity = new Vector2(1 * facing * shortSpeed, -1 * hSpeed);

    }

    /// <summary>
    /// 判断本次输入是否发生在 UI 上（触屏 + 鼠标两种都兼容）
    /// </summary>
    private bool IsPointerOverUI(InputAction.CallbackContext context)
    {
        if (EventSystem.current == null) return false;

        // 触屏场景：用 fingerId 精确判断
        if (context.control.device is Touchscreen touchscreen)
        {
            int fingerId = touchscreen.primaryTouch.touchId.ReadValue();
            return EventSystem.current.IsPointerOverGameObject(fingerId);
        }

        // 鼠标 / 其他指针设备
        return EventSystem.current.IsPointerOverGameObject();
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
}
