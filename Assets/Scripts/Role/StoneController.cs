using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 控制石头移动方向和旋转
public class StoneController : MonoBehaviour
{
    public TrailRenderer trail;
    private Rigidbody2D rb;
    private int facing=0;
    private float vx=1;

    private float rotateNum;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();        
    }

    // 设置速度  facing表示左右方向
    public void SetVelocity(int facing)
    {
        this.facing = facing;
        rb.velocity = new Vector3(vx*facing,-1,0);
        if (facing == -1) rotateNum = 5;
        else rotateNum = -5;
    }

    private void OnEnable()
    {
        trail.emitting = true; 
    }

    void Update()
    {
        // 水平方向速度逐渐从2--》3
        if(vx <1.5f)
        {
            vx = Mathf.Lerp(vx, 1.5f, Time.deltaTime);
            if (vx >= 1.45f) vx = 3;

            rb.velocity = new Vector3(vx * facing, -1, 0);
        }
        

        // 离开屏幕范围后回收
        if ((facing == 1 && transform.position.x >= LevelMgr.Instance.GetWidth() / 2) ||
            (facing == -1 && transform.position.x <= -LevelMgr.Instance.GetWidth() / 2))
        {
            // 处理彩带
            trail.emitting = false; // 让trail不采样
            trail.Clear();  // 清空之前的采样点
            PoolMgr.Instance.PushObj(gameObject);
        }
        // 不停旋转
        transform.rotation = Quaternion.AngleAxis(rotateNum, Vector3.forward) * transform.rotation;
    }

    // 碰撞到玩家则玩家死亡
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Role"))
        {
            LevelMgr.Instance.RoleDead();
        }
    }

    public void ChangeColor(Color color)
    {
        // 彩带颜色修改
        trail.startColor = color;
    }
}
