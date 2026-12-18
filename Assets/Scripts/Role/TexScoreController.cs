using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TexScoreController : MonoBehaviour
{
    private TextMeshPro texScore;

    // 存在时间
    public float duration;
    // 存在时间计时器
    private float timer;

    private void OnEnable()
    {
        timer = duration;
    }

    void Update()
    {
        if (timer>0)
            timer -= Time.deltaTime;
        else
            PoolMgr.Instance.PushObj(gameObject);

    }

    public void SetTexScore(int num)
    {
        if(texScore == null)
            texScore = GetComponent<TextMeshPro>();
        texScore.text = num.ToString();
    }

    public void ChangeColor(Color color)
    {
        texScore.color = color;
    }
}
