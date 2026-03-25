using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

//掛載於Player預製物
public class PlayerScript : MonoBehaviour
{
    public Rigidbody rgbPlayer;
    public GameObject objModel;
    public Animator aniPlayer;

    public GameObject objGoalFX;
    public Transform trsFireCensor;
    public Transform trsGunfire;
    public GameObject objGunFireFX;
    public GameObject objTargethitFX;
    public LineRenderer _lineRenderer;

    #region Post-Processing 後期處理_變數
    public PostProcessVolume PPvolume;
    public ChromaticAberration PP_CA;
    public DepthOfField PP_DoF;
    #endregion


    public float fMoveSpeed;
    public float fJumpForce;

    
    void Start()
    {
        transform.position = StaticScript.staticThing.v3StartPosition;
        PPvolume.profile.TryGetSettings(out PP_CA);
        PPvolume.profile.TryGetSettings(out PP_DoF);
    }

    void Update()
    {
        if (!StaticScript.staticThing.isTimePalse)
        {
            PlayerControl();
            //Debug.DrawLine(transform.position + Vector3.up, transform.position, Color.red);
            //Debug.Log(transform.position);
            Aim();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Trap" || collision.gameObject.tag == "Enemy")
        {
            transform.position = StaticScript.staticThing.v3StartPosition;

            AudioManager.inst.ADDPlaySFX("Teleport");

            StopAllCoroutines();
            StartCoroutine(coHurtPP(2f));
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Goal")
        {
            StaticScript.staticThing.isGoal = true;
            //Time.timeScale = 0;
        }

        if(objGoalFX != null)
        {
            objGoalFX.SetActive(true);
        }
    }

    /// <summary>
    /// 角色移動控制
    /// </summary>
    void PlayerControl()
    {
        float Vx = rgbPlayer.velocity.x;
        float Vy = rgbPlayer.velocity.y;
        float Vz = rgbPlayer.velocity.z;

        //下面三行用來歸零玩家平移的速度，因為所有碰撞體的摩擦力都設為0
        Vector3 v = rgbPlayer.velocity;
        v.x = 0;
        rgbPlayer.velocity = v;

        aniPlayer.SetBool("isMove", false);
        aniPlayer.SetBool("Jump", false);

        if (Input.GetKey(KeyCode.A))
        {
            //if(isGrounding)  //
            //    rgbPlayer.velocity = new Vector3(-fMoveSpeed, Vy, Vz);
            //else 
            //{
            //    rgbPlayer.velocity += new Vector3( -fMoveSpeed * 2 * Time.deltaTime, 0, 0);
            //    if(Vx < -fMoveSpeed)
            //        rgbPlayer.velocity = new Vector3( -fMoveSpeed, Vy, Vz);
            //}
            //objModel.transform.eulerAngles = new Vector3(0, -90, 0);//角色模組面向右
            rgbPlayer.velocity = new Vector3(-fMoveSpeed, Vy, Vz);

            aniPlayer.SetBool("isMove",true);
            if(Mathf.Abs(Mathf.DeltaAngle(objModel.transform.eulerAngles.y, 90)) < 5f)
            {
                aniPlayer.SetFloat("ForwardOrBackward", -1);
            }
            else if(Mathf.Abs(Mathf.DeltaAngle(objModel.transform.eulerAngles.y, -90)) < 5f)
            {
                aniPlayer.SetFloat("ForwardOrBackward", 1);
            }
        }

        if (Input.GetKey(KeyCode.D))
        {
            //if(isGrounding)
            //    rgbPlayer.velocity = new Vector3(fMoveSpeed, Vy, Vz);
            //else
            //{
            //    rgbPlayer.velocity += new Vector3(fMoveSpeed * 2 * Time.deltaTime, 0, 0);
            //    if (Vx > fMoveSpeed)
            //        rgbPlayer.velocity = new Vector3( fMoveSpeed, Vy, Vz);
            //}
            //objModel.transform.eulerAngles = new Vector3(0, 90, 0);//角色模組面向左
            rgbPlayer.velocity = new Vector3(fMoveSpeed, Vy, Vz);

            aniPlayer.SetBool("isMove", true);
            if (Mathf.Abs(Mathf.DeltaAngle(objModel.transform.eulerAngles.y, 90)) < 5f)
            {
                aniPlayer.SetFloat("ForwardOrBackward", 1);
            }
            else if (Mathf.Abs(Mathf.DeltaAngle(objModel.transform.eulerAngles.y, -90)) < 5f)
            {
                aniPlayer.SetFloat("ForwardOrBackward", -1);
            }
        }

        if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W))
        {
            //if (Physics.Raycast(transform.position + Vector3.up, transform.position, 1.2f, 1 << LayerMask.NameToLayer("Floor")))
            //{
            //    Debug.Log("true");
            //    rgbPlayer.velocity = new Vector3(Vx, fJumpForce, Vz);
            //    AudioManager.inst.PlaySFX("Jump");
            //}
            bool isGrounding = false;

            RaycastHit[] hitinfo;
            hitinfo = Physics.RaycastAll(transform.position + new Vector3(0,0.5f,0), Vector3.down, 0.6f);
            for(int i=0; i<hitinfo.Length; i++)
            {
                if (hitinfo[i].transform.tag == "Floor")
                    isGrounding = true;
            }

            if(isGrounding && Vy < 0.1f)
            {
                    rgbPlayer.velocity = new Vector3(Vx, fJumpForce, Vz);
                    AudioManager.inst.ADDPlaySFX("Jump");//音效系統插件，播放音效，音效名 : Jump

                    aniPlayer.SetBool("Jump", true);
            }
        }
    }

    void Aim()
    {
        Vector3 MouseV3 = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 8));//換算滑鼠點擊位置到世界座標(x,y,0)，相機position.z == -8
        if(MouseV3.x >= transform.position.x)
            objModel.transform.eulerAngles = new Vector3(0, 90, 0);
        else if(MouseV3.x < transform.position.x)
            objModel.transform.eulerAngles = new Vector3(0, -90, 0);

        _lineRenderer.SetPosition(0, trsFireCensor.position);//設定LineRenderer點0 : 角色射線發射點
        _lineRenderer.SetPosition(1, MouseV3);//設定LineRenderer點1 : 滑鼠位置

        if (Input.GetMouseButtonDown(0))//按下滑鼠左鍵
            Attack(MouseV3);
    }

    void Attack(Vector3 v3)
    {
        Instantiate(objGunFireFX, trsGunfire);
        AudioManager.inst.ADDPlaySFX("AKshot");//音效系統插件，疊加音效，音效名 : AKshot
        Ray ray = new Ray(trsFireCensor.position, Vector3.Normalize(v3 - trsFireCensor.position));//從攻擊偵測點往 v3 的方向打一條 Ray
        RaycastHit hitinfo;
        if(Physics.Raycast(ray, out hitinfo))
        {
            Instantiate(objTargethitFX, hitinfo.point, new Quaternion());
            if(hitinfo.transform.tag == "Enemy")
            {
                //Debug.Log("hit");
                GameObject obj = hitinfo.transform.gameObject;
                StaticScript.staticThing.objEnemys.Remove(obj);
                Destroy(obj);
            }
        }
    }

    IEnumerator coHurtPP(float duration)
    {
        float time = 0f;

        while(time < duration)
        {
            time += Time.deltaTime;
            PP_CA.intensity.value = Mathf.Lerp(1, 0, time / duration);
            PP_DoF.focalLength.value = Mathf.Lerp(200, 50, time / duration);
            yield return null;
        }

        PP_CA.intensity.value = 0f;
        PP_DoF.focalLength.value = 50f;
    }
}
