using UnityEngine;
using UnityEngine.SceneManagement;
using Datamanager;
namespace Policysystem{
    public class confirm : MonoBehaviour
    {
        [SerializeField]
        private policychose policychosed;
        [SerializeField]
        private policyshowup policyshow;

        [field:SerializeField]
        public Gamedataobjectpolicy gamedataob{get;private set;}

        public void policyconfirm(){
            int index = which();
            policyshow.chosenpolicylist[index].works();

            //policyshow.usablepolicylist.Remove(policyshow.chosenpolicylist[index]);
            gamedataob.gamedausing.usable.Remove(policyshow.chosenpolicylist[index].serialnumber);
            Debug.Log("jintianniremovelema"+policyshow.chosenpolicylist[index].serialnumber);
            switch(index){
                case 0:
                policyshow.b1 = false;
                policychosed.confirm1=false;
                policychosed.gou1.enabled = false;
                break;
                case 1:
                policyshow.b2 = false;
                policychosed.confirm2=false;
                policychosed.gou2.enabled = false;
                break;
                case 2:
                policyshow.b3 = false;
                policychosed.confirm3=false;
                policychosed.gou3.enabled = false;
                break;
            }




            SceneManager.LoadScene("gamescene");
        }

        public int which(){
            if(policychosed.confirm1==true){return 0;}
            else if(policychosed.confirm2==true){return 1;}
            else if(policychosed.confirm3==true){return 2;}
            return 4;
        }

    }
}