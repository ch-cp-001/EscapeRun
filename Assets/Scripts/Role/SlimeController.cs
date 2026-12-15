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

    // 人物接触到外侧并且没有碰撞到内部则得分，否则死亡    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Role") && !isCollision)
        {
            // 得分
            Debug.Log("得分");
            // 还要在碰撞点处创建得分板，可能还会有激励语
            LevelMgr.Instance.GetSlime();
            // 播放音效
            AudioMgr.Instance.PlayAudio(E_AudioType.Fever);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 碰撞到玩家则本次接触不得分并且死亡
        if(collision.collider.gameObject.layer == LayerMask.NameToLayer("Role"))
        {
            isCollision = true;
            // 调用玩家死亡事件
            Debug.Log("死亡");
        }
    }
}
