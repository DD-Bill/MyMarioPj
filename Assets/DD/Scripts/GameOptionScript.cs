using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

//掛載於Canvas_gameOption
public class GameOptionScript : MonoBehaviour
{
    public static GameOptionScript inst;

    public Button btnGameOption;
    public GameObject objOptionPanel;
    public Toggle tglBtnLevel;
    public Button[] btnsLevelLoad;
    public Button btnSave;
    public Button btnLoad;
    public Button btnRT2Menu;
    public Button btnExit;

    void Awake()
    {//只在Level執行一次，如果透過選單選擇Level1關卡，場景上會有多於一個選單物件，所以在物件生成時遍歷所有屬於選單Tag的物件 
     //(★★Level的物件盡量越少越好，或是新增一個讀取場景，在那個場景建立DontDestroyOnLoad物件)
     //GameObject[] objs = GameObject.FindGameObjectsWithTag("GameOption");

        //if (objs.Length > 1)
        //{
        //    Destroy(this.gameObject);
        //}

        //DontDestroyOnLoad(gameObject);

        //改成單例模式 , 替代 FindGameObjects
        if (inst != null)
        {
            Destroy(gameObject);
            return;
        }

        inst = this;
        DontDestroyOnLoad(gameObject);

    }
    void OnEnable()
    {
        SceneManager.activeSceneChanged += OnSceneChanged;
    }

    void OnDestroy()
    {
        SceneManager.activeSceneChanged -= OnSceneChanged;
    }
    void Start()
    {
        btnGameOption.onClick.AddListener(delegate (){//選單按鈕
            if (StaticScript.staticThing.isTimePalse)
            {
                Time.timeScale = 1;
                StaticScript.staticThing.isTimePalse = false;
                objOptionPanel.SetActive(false);
            }
            else
            {
                Time.timeScale = 0;
                StaticScript.staticThing.isTimePalse = true;
                objOptionPanel.SetActive(true);
            }
        });

        btnSave.onClick.AddListener(() => {
            PlayerPrefs.SetInt("Level",SceneManager.GetActiveScene().buildIndex);
            PlayerPrefs.Save();
        });

        btnLoad.onClick.AddListener(() => {
            if (PlayerPrefs.HasKey("Level"))
            {
                objOptionPanel.SetActive(false);
                Time.timeScale = 1;
                int level = PlayerPrefs.GetInt("Level");
                SceneManager.LoadScene(level);
            }
        });

        btnRT2Menu.onClick.AddListener(() =>
        {
            StaticScript.staticThing.isTimePalse = false;
            Time.timeScale = 1;
            objOptionPanel.SetActive(false);
            SceneManager.LoadScene(0);
        });

        for(int i=0; i < btnsLevelLoad.Length; i++)//關卡選擇按鈕
        {
            int temp = i;
            btnsLevelLoad[temp].onClick.AddListener(delegate (){
                objOptionPanel.SetActive(false);
                Time.timeScale = 1;
                SceneManager.LoadScene(temp + 1);
            });
        }

        btnExit.onClick.AddListener(delegate (){//離開遊戲按鈕
            Application.Quit();
        });

        tglBtnLevel.onValueChanged.AddListener(b =>
        {
            if (b)
                btnsLevelLoad[0].transform.parent.gameObject.SetActive(true);
            else
                btnsLevelLoad[0].transform.parent.gameObject.SetActive(false);
        });
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (StaticScript.staticThing.isTimePalse)
            {
                Time.timeScale = 1;
                StaticScript.staticThing.isTimePalse = false;
                objOptionPanel.SetActive(false);
            }
            else
            {
                Time.timeScale = 0;
                StaticScript.staticThing.isTimePalse = true;
                objOptionPanel.SetActive(true);
            }
        }
    }

    void OnSceneChanged(Scene oldScene, Scene newScene)
    {
        Debug.Log($"[Scene Changed] {oldScene.name} → {newScene.name}");
        if (newScene.name == "MenuScene")
        {
            gameObject.SetActive(false);
        }
        else if(!string.IsNullOrEmpty(newScene.name))
        {
            gameObject.SetActive(true);
        }
    }

}
