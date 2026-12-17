using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeController : MonoBehaviour
{
    public SpriteRenderer body;
    // 记录玩家是否碰撞到内部
    private bool isCollision;

    // 修改怪物颜色
    public void ChangeColor(Color color)
    {
        body.color = color;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 碰撞到玩家
        if (collision.gameObject.layer == LayerMask.NameToLayer("Role"))
        {
            isCollision = true;
            // 得分
            // 还要在碰撞点处创建得分板，可能还会有激励语
            LevelMgr.Instance.GetSlime();
            // 得分板
            LevelMgr.Instance.CreateScore(transform.position + 0.3f * Vector3.up);            
            // 播放音效
            AudioMgr.Instance.PlayAudio(E_AudioType.Perfect);
        }
    }

    private void Update()
    {
        if (isCollision)
        {
            // 接触过程中判断玩家和史莱姆中心点的距离
            if (Vector3.Distance(transform.position, LevelMgr.Instance.GetRole().transform.position) < 0.1)
            {
                LevelMgr.Instance.RoleDead(); 
            }
        }
    }
}
