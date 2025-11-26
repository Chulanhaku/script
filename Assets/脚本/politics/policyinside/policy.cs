using UnityEngine;
using Datamanager;


namespace Policysystem{



[CreateAssetMenu(fileName = "policys",menuName="policy/policys")]
    public class policy:ScriptableObject
    {
        [field:SerializeField]
        public string policyname {get;private set;}
        [field:SerializeField]
        public Sprite uiicon {get;private set;}
        [field:SerializeField]
        public int serialnumber {get;private set;}
        public void works(){
            switch(serialnumber){
                case 1:
                break;
                case 2:
                break;
                case 3:
                break;
                case 4:
                break;
                case 5:
                break;
                case 6:
                break;
            }

            
        }
    }
}