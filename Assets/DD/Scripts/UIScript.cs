using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIScript : MonoBehaviour
{
    public static UIScript inst;

    public Text txtGameTime;

    public float gameTime;

    void Awake()
    {
        if (inst != null)
        {
            Destroy(gameObject);
            return;
        }
        inst = this;

        DontDestroyOnLoad(this);
    }

    void OnEnable()
    {
        SceneManager.activeSceneChanged += onSceneChanged;
    }

    void OnDestroy()
    {
        SceneManager.activeSceneChanged -= onSceneChanged;
    }

    void Start()
    {
        gameTime = 0;
    }

    void Update()
    {
        gameTime += Time.deltaTime;
        txtGameTime.text = string.Format("{0} : {1}", (int)(gameTime / 60), (int)(gameTime % 60));
    }

    void onSceneChanged(Scene oldScene, Scene newScene)
    {
        if (newScene.name == "MenuScene")
        {
            gameObject.SetActive(false);
        }
        else if (!string.IsNullOrEmpty(newScene.name))
        {
            gameObject.SetActive(true);
        }
    }

}
