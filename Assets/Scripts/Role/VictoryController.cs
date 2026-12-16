using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VictoryController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Role"))
        {
            Debug.Log("胜利");
            // 触发胜利事件
            // 摄像机停止移动（脚本禁用，进入下一关后还要打开），人物继续向下移动并且不断切换左右方向（调用短按方法），进入下一关
            LevelMgr.Instance.Victory(); 


        }
    }
}
