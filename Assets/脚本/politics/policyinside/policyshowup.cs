using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Datamanager;
namespace Policysystem{
    public class policyshowup : MonoBehaviour
    {   
        //public static policyshowup Instance { get; private set; }
        [SerializeField]
        private List<policy> allpolicylist;
        
        public List<policy> usablepolicylist;
        
        [field:SerializeField]
        public List<policy> chosenpolicylist{get;private set;}
        
        public Button policy1;
        public Button policy2;
        public Button policy3;
        
        [field:SerializeField]
        public Gamedataobjectpolicy gamedataob{get;private set;}
        
        public bool b1;

        public bool b2;

        public bool b3;
        
        public int policyindex;
        
        public void Awake(){
            /*if (Instance == null) 
            {
                Instance = this;  
                DontDestroyOnLoad(gameObject);  
            }
            else
            {
                Destroy(gameObject);
                return;
            }*/
            //DontDestroyOnLoad(gameObject);
            //usablepolicylist=new List<policy>(allpolicylist);
            
            //usablepolicylist.Add()
            Debug.Log("diaoyongya");
            b1 = false;
            b2 = false;
            b3 = false;
            chosenpolicylist = new List<policy>();
        }
        public void Start(){
            //Debug.Log("当前 PolicySystem 实例数量：" + FindObjectsOfType<policyshowup>().Length);
            //usablepolicylist=new List<policy>(gamedataob.gamedausing.usablepolicy);
            //Debug.Log(usablepolicylist[0].policyname);
            for(int i=0;i<gamedataob.gamedausing.usable.Count;i++){
                usablepolicylist.Add(allpolicylist[gamedataob.gamedausing.usable[i]-1]);
            }
        }
        /*public void showpolicy(){
            policy1.image.sprite = getone(usablepolicylist).uiicon;
            policy2.image.sprite = getone(usablepolicylist).uiicon;
            policy3.image.sprite = getone(usablepolicylist).uiicon;
        }*/
        public void Update(){
            if(b1==false){
                policy theget1 = getone();
                policy1.image.sprite = theget1.uiicon;
                chosenpolicylist.Insert(0,theget1);
                //Debug.Log("b1gaibianleo");
                b1=true;
            }
            if(b2==false){
                policy theget2 = getone();
                policy2.image.sprite = theget2.uiicon;
                chosenpolicylist.Insert(1,theget2);
                //Debug.Log("b2gaibianleo");
                b2 = true;
            }
            if(b3==false){
                policy theget3 = getone();
                policy3.image.sprite = theget3.uiicon;
                chosenpolicylist.Insert(2,theget3);
                //Debug.Log("b3gaibianleo");
                b3=true;
            }
        }
        public void OnDisable(){
            //gamedataob.gamedausing.usablepolicy=new List<policy>(usablepolicylist);
            //Debug.Log("kankanusa"+gamedataob.gamedausing.usablepolicy[1].policyname);

        }
        public policy getone(){
            int getindex = Random.Range(0, usablepolicylist.Count);
            policy getpolicy = usablepolicylist[getindex];
            Debug.Log(getindex);
            usablepolicylist.RemoveAt(getindex);
            
            return getpolicy;
        }
    }
}