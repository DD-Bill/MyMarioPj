using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

//掛載於選單場景(開始畫面)的Manager
public class MenuManagerScript : MonoBehaviour
{
    public Text txtSystemState;
    public Button btnPlay;
    public Button btnExit;
    public Button btnNewGame;
    public Button btnLoadGame;
    public Button btnReturn;
    public Text txtLoadingProcess;
    public GameObject objLoadingPanel;

    void Start()
    {
        btnPlay.onClick.AddListener(delegate ()
        {
            btnNewGame.transform.parent.gameObject.SetActive(true);
            btnPlay.transform.parent.gameObject.SetActive(false);
        });

        btnExit.onClick.AddListener(delegate ()
        {
            txtSystemState.text = "Leaving game ...";
            Application.Quit();
        });

        btnNewGame.onClick.AddListener(() => {
            asyncLoadLevel(1);
        });

        btnLoadGame.onClick.AddListener(() => {
            if (PlayerPrefs.HasKey("Level"))
            {
                int level = PlayerPrefs.GetInt("Level");
                asyncLoadLevel(level);
            }
        });

        btnReturn.onClick.AddListener(() => {
            btnNewGame.transform.parent.gameObject.SetActive(false);
            btnPlay.transform.parent.gameObject.SetActive(true);
        });
    }

    void asyncLoadLevel(int level)
    {
        txtSystemState.text = "Loading game ...";
        objLoadingPanel.SetActive(true);

        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(level);//異步加載場景
        //asyncOperation.allowSceneActivation = false;//加載完成後是否直接跳轉 , 預設true
        StartCoroutine(coLoadScene(asyncOperation));
    }


    /// <summary>
    /// 持續更新加載進度於txtLoadingProcess
    /// </summary>
    /// <param name="_asyncOperation"></param>
    /// <returns></returns>
    IEnumerator coLoadScene(AsyncOperation _asyncOperation)
    {
        while (!_asyncOperation.isDone)
        {
            txtLoadingProcess.text = string.Format("載入中...  {0}%", _asyncOperation.progress * 100);
            yield return null;
        }

    }

}
