using System.Collections;
using System.Collections.Generic;
using System.Security;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public LevelGenerator levelGenerator;
    private Camera currentCamera;
    void Start()
    {
        currentCamera = GetComponent<Camera>();
    }

    void Update()
    {
        if(target.position.y > transform.position.y)
        {
            Vector3 newPos = new Vector3(transform.position.x,target.position.y,transform.position.z);
            transform.position = newPos;
            levelGenerator.RefreshPlatform(transform.position.y - currentCamera.orthographicSize);
        }
    }
}
