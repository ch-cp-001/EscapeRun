using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 控制角色脸部表情和颜色
public class RoleBodyController : MonoBehaviour
{
    public SpriteRenderer head; // 头
    public SpriteRenderer face; // 脸
    public SpriteRenderer hat;  // 帽子
    public SpriteRenderer hand; // 手
    public SpriteRenderer feet; // 脚

    // 修改表情
    public void ChangeFace(int index)
    {
        if (index < 1 || index > 3)
        {
            Debug.Log("表情缺失，请检查");
            return;
        }
        else
        {
            face.sprite = Resources.Load<Sprite>("ArtRes/Role/Face/face" + index);
            // 切换为其他表情后经过3秒恢复到face1
            if(index >1)
                StartCoroutine(DoReverseFace());
        }
    }

    IEnumerator DoReverseFace()
    {
        yield return new WaitForSeconds(3f);
        ChangeFace(1);
    }

    /// <summary>
    /// 修改颜色 头、手、脚是一个颜色，帽子是另一个颜色
    /// </summary>
    /// <param name="color1">头、手、脚 颜色</param>
    /// <param name="color2">帽子颜色</param>
    public void ChangeColor(Color color1,Color color2)
    {
        head.color= color1;
        hand.color = color1;
        feet.color = color1;
        hat.color = color2;
    }
}
