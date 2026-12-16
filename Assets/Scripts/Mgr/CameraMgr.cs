using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 持有场景中的Camera对象，方便获取（camera.maink不用，主要是人物摄像机）
public class CameraMgr : MonoBehaviour
{
    private static CameraMgr instance;
    public static CameraMgr Instance => instance;
    // 玩家摄像机
    public Camera roleCamera;
    private void Awake()
    {
        instance = this;
    }
}
