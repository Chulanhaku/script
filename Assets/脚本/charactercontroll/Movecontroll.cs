using UnityEngine;
using System.Collections;
using GameInput;
using Datamanager;
public class Movecontroll : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float movespeed = 5f;
    private Rigidbody2D juese;
    public GameObject jueseob;
    private Vector2 move;
    private Animator ani;
    private int stands = 0;
    private string state ="";
    public Gamedataobject gdobj;
    [SerializeField]
    private Keyboard key;
    IEnumerator changestand(){
        int screenWidth = Screen.width;
        int screenHeight = Screen.height;
        Debug.Log("当前屏幕分辨率：" + screenWidth + "x" + screenHeight);

        while(true){
        yield return new WaitForSeconds(2f);
        stands++;
        if(stands>=3){
            stands=0;
        }
        }
    }
    void Start()
    {   
        
        juese = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
        key = FindFirstObjectByType<Keyboard>();
        changeani("stand");
        StartCoroutine(changestand());


        Vector3 jueseposi = new Vector3(gdobj.gamedausing.characterposi_x,gdobj.gamedausing.characterposi_y,gdobj.gamedausing.characterposi_z);
        juese.transform.position = jueseposi;

    }
    public void changeani(string anichange,float chagesd=0.2f,float time =0){
        if (time>0){StartCoroutine(wait());}
        else{ch();}
        IEnumerator wait(){
            yield return new WaitForSeconds(time - chagesd);
            ch();
        }
        void ch(){
        if (state!=anichange){
            state = anichange;
            ani.CrossFade(anichange,chagesd);
        }
        }    
        }
    // Update is called once per frame
    void Update()
    {
        //move.x=Input.GetAxis("Horizontal");
        //move.y=Input.GetAxis("Vertical");
        if(key.rightpress==true){move.x = 1;}
        else{move.x=0;
        if(key.leftpress==true){move.x = -1;}
        else{move.x=0;}}
        /*if(key.leftpress==true){move.x = -1;Debug.Log("left");}
        else{move.x=0;}*/
        if(key.uppress==true){move.y = 1;}
        else{move.y=0;
        if(key.downpress==true){move.y = -1;}
        else{move.y=0;}}
        /*if(key.downpress==true){move.y = -1;Debug.Log("down");}
        else{move.y=0;}*/
        Vector3 worldPos = transform.position;
        checkani();
        //Debug.Log(move);
        juese.linearVelocity =move * movespeed;
        Vector3 jueseposi = juese.transform.position;
        gdobj.gamedausing.characterposi_x = jueseposi.x;
        gdobj.gamedausing.characterposi_y = jueseposi.y;
        gdobj.gamedausing.characterposi_z = jueseposi.z;
        //Debug.Log(gdobj.gamedausing.characterposi_x);
    }
    private void checkani()
    {
    if(move.x==1){
            changeani("rightrun");
        } 
        else if(move.x==-1){
            changeani("leftrun");
        }
        else if(move.y==1){
            changeani("uprun");
        }
        else if(move.y==-1){
            changeani("downrun");
        }
        else{
            changest();
        }
    void changest(){
        switch(stands){
            case 0:
            changeani("stand");
            break;
            case 1:
            changeani("stand2");
            break;
            case 2:
            changeani("stand3");
            break;

        }
    } 
    }
    void FixedUpdate(){
        //juese.linearVelocity =move * movespeed;
    }
    void OnDisable(){
        // Vector3 jueseposi = juese.transform.position;
        // gdobj.gamedausing.characterposi_x = jueseposi.x;
        // gdobj.gamedausing.characterposi_y = jueseposi.y;
        // gdobj.gamedausing.characterposi_z = jueseposi.z;
        // Debug.Log(gdobj.gamedausing.characterposi_x);

    }
}
