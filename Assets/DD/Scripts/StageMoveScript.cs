using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageMoveScript : MonoBehaviour
{
    Vector3 originPosition;
    Vector3 targetPosition;

    //[SerializeField]
    //[Range(0, 1)]
    float moveLerp;
    //[SerializeField]
    float moveSpeed = 0.3f;
    bool isForward;

    void Start()
    {
        originPosition = transform.position;
        targetPosition = transform.GetChild(0).position;
        isForward = true;
    }

    void Update()
    {
        transform.position = Vector3.Lerp(originPosition, targetPosition, moveLerp);

        if(moveLerp >= 1)
        {
            isForward = false;
        }
        else if (moveLerp <= 0)
        {
            isForward = true;
        }

        if (isForward)
        {
            moveLerp += moveSpeed * Time.deltaTime;
        }
        else
        {
            moveLerp -= moveSpeed * Time.deltaTime;
        }
    }
}
