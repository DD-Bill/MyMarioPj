using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//掛載於所有Enemy預製物
public class EnemyParamScript : MonoBehaviour
{
    /// <summary>
    /// 左:0  右:1
    /// </summary>
    public bool bRightOrLeft = false;
    public int iMoveStep = 0;
    public Vector3 v3Direction = Vector3.left;

    void Start()
    {
        StaticScript.staticThing.objEnemys.Add(gameObject);
    }

}
