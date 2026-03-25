using UnityEngine;
using System.Collections;

//改寫自素材附加的腳本，掛載於WFX特效預製物
[RequireComponent(typeof(ParticleSystem))]
public class MyCFX_AutoDestructShuriken : MonoBehaviour
{
	public bool OnlyDeactivate;
    float timer;
    float time;
    
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > time)
        {
            if (OnlyDeactivate)
            {
                #if UNITY_3_5
					this.gameObject.SetActiveRecursively(false);
                #else
                    gameObject.SetActive(false);
                #endif
            }
            else
                Destroy(gameObject);
        }
    }

}
