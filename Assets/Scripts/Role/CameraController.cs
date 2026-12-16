using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Transform roleTrans;

    private Vector3 dir;
    private Vector3 newTrans;
    private float x;
    private float z;
    
    void Start()
    {
        if(roleTrans == null)
            roleTrans = LevelMgr.Instance.GetRole().transform;

        dir = transform.position - roleTrans.position;
        x = transform.position.x;
        z = transform.position.z;
    }

   
    void LateUpdate()
    {
        newTrans = roleTrans.position + dir;
        newTrans.x = x;
        newTrans.z = z;
        transform.position = newTrans;
    }
}
