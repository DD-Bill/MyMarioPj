using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//掛載於所有關卡場景的Manager
public class StaticScript : MonoBehaviour
{
    public static StaticScript staticThing;

    public List<GameObject> objEnemys;
    public bool isGoal;
    public bool isTimePalse;
    public Vector3 v3StartPosition;

    private void Awake()
    {
        objEnemys = new List<GameObject>();
        staticThing = this;
        v3StartPosition = new Vector3(-6, 1, 0);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
