using UnityEngine;
using UnityEngine.UI;
namespace Policysystem{
    public class policychose : MonoBehaviour
    {   
        //public static policychose Instance { get; private set; }
        public bool confirm1;
        public bool confirm2;
        public bool confirm3;
        [SerializeField]
        public Image gou1;
        [SerializeField]
        public Image gou2;
        [SerializeField]
        public Image gou3;
        public void Awake(){
            /*`if (Instance == null) 
            {
                Instance = this;  
                DontDestroyOnLoad(gameObject);  
            }
            else
            {
                Destroy(gameObject);
                return;
            }*/
        }
        public void Start(){
            confirm1= false;
            confirm2= false;
            confirm3= false;
            gou1.enabled = false;
            gou2.enabled = false;
            gou3.enabled = false;
        } 
        public void policy1chosed(){
            confirm1= true;
            confirm2= false;
            confirm3= false;
            gou1.enabled = true;
            gou2.enabled = false;
            gou3.enabled = false;
        }
        public void policy2chosed(){
            confirm1= false;
            confirm2= true;
            confirm3= false;
            gou1.enabled = false;
            gou2.enabled = true;
            gou3.enabled = false;
        }
        public void policy3chosed(){
            confirm1= false;
            confirm2= false;
            confirm3= true;
            gou1.enabled = false;
            gou2.enabled = false;
            gou3.enabled = true;
        }



    }
}