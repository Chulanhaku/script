using UnityEngine;
using System.Collections;
public class movements : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float movespeed = 5f;
    private Rigidbody2D juese;
    private Vector2 move;
    private Animator ani;
    private int stands = 0;
    private string state ="";
    IEnumerator changestand(){
        int screenWidth = Screen.width;
        int screenHeight = Screen.height;
        Debug.Log("当前屏幕分辨率：" + screenWidth + "x" + screenHeight);

        while(true){
        //Debug.Log("协程开始");
        yield return new WaitForSeconds(2f);
        //Debug.Log("2");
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
        changeani("stand");
        StartCoroutine(changestand());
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
        move.x=Input.GetAxis("Horizontal");
        move.y=Input.GetAxis("Vertical");
        Vector3 worldPos = transform.position;
        //Debug.Log(move);
        checkani();
          
//test
      /*  Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);


        Debug.Log("Screen Position: " + screenPos);


        if (screenPos.x < 0 || screenPos.x > Screen.width || screenPos.y < 0 || screenPos.y > Screen.height)
        {
            Debug.Log("Object is out of screen view.");
        }
        else
        {
            Debug.Log("Object is within screen view.");
        }*/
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
        juese.linearVelocity =move * movespeed;
    }
}
