using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

//掛載於Canvas_LevelPop
public class LevelPopScript : MonoBehaviour
{
    
    void Start()
    {
        Text txt = GetComponentInChildren<Text>();
        int i = SceneManager.GetActiveScene().buildIndex;//取得目前場景編號

        txt.text = "Level  " + i;
    }

    /// <summary>
    /// 用於物件上的Animator動畫事件執行
    /// </summary>
    void XDDdestroy()
    {
        Destroy(gameObject);
    }

}
