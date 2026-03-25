using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

//掛載於所有關卡場景的Manager
public class GameManagerScript : MonoBehaviour
{
    public float fEnemySpeed;

    

    /// <summary>
    /// 預設null，只有最後一關會取得Canvas_GG參考
    /// </summary>
    public GameObject objGG;

    void Start()
    {
        fEnemySpeed = 0.01f;
        AudioManager.inst.PlayBGM("BGM");
    }

    void FixedUpdate()
    {
        Enemycontrol();//控制敵人移動
    }

    void Update()
    {
        if (StaticScript.staticThing.isGoal)
        {
            int i = SceneManager.GetActiveScene().buildIndex;
            switch (i)
            {
                case 1:
                    SceneManager.LoadScene(2);
                    StaticScript.staticThing.isGoal = false;
                    break;
                case 2:
                    SceneManager.LoadScene(3);
                    StaticScript.staticThing.isGoal = false;
                    break;
                case 3:
                    SceneManager.LoadScene(4);
                    StaticScript.staticThing.isGoal = false;
                    break;
                case 4:
                    if (!objGG.activeInHierarchy)
                    {
                        StartCoroutine(GameFinish_GG_Pop());
                        AudioManager.inst.ADDPlaySFX("Applause");
                    }
                    StaticScript.staticThing.isGoal = false;
                    break;
                default:
                    break;
            }
        }

        //移動GameOptionScript控制
        //if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))//時間暫停，FixedUpdate及物理系統()所有功能暫停，依循物理的動畫也會暫停
        //{
        //    if (StaticScript.staticThing.isTimePalse)
        //    {
        //        Time.timeScale = 1;
        //        StaticScript.staticThing.isTimePalse = !StaticScript.staticThing.isTimePalse;
        //    }
        //    else
        //    {
        //        Time.timeScale = 0;
        //        StaticScript.staticThing.isTimePalse = !StaticScript.staticThing.isTimePalse;
        //    }
        //}
    }

    void Enemycontrol()
    {
        for(int i=0; i< StaticScript.staticThing.objEnemys.Count; i++)
        {
            EnemyParamScript enemyparam = StaticScript.staticThing.objEnemys[i].GetComponent<EnemyParamScript>();//取得敵人物件的參數腳本
            enemyparam.iMoveStep++;
            if (enemyparam.iMoveStep > 100)
            {
                enemyparam.iMoveStep = 0;
                enemyparam.bRightOrLeft = !enemyparam.bRightOrLeft;
                if (enemyparam.bRightOrLeft)
                {
                    enemyparam.v3Direction = Vector3.right;
                    StaticScript.staticThing.objEnemys[i].transform.eulerAngles = new Vector3(0, 90, 0);
                }
                else
                {
                    enemyparam.v3Direction = Vector3.left;
                    StaticScript.staticThing.objEnemys[i].transform.eulerAngles = new Vector3(0, -90, 0);
                }
            }
            StaticScript.staticThing.objEnemys[i].transform.position += enemyparam.v3Direction * fEnemySpeed;
        }
    }


    /// <summary>
    /// 用於最後一關，通關後的動畫物件
    /// </summary>
    /// <returns></returns>
    IEnumerator GameFinish_GG_Pop()
    {
        objGG.SetActive(true);

        Text _text = objGG.GetComponentInChildren<Text>();
        string sTemp = _text.text;
        _text.text += string.Format("<color=red>{0}</color>",UIScript.inst.txtGameTime.text);
        yield return new WaitForSeconds(5.5f);
        _text.text = sTemp;
        objGG.SetActive(false);
    }
}
