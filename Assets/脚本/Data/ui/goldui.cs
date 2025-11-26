using UnityEngine;
using UnityEngine.UI;
using TMPro;  
namespace Datamanager{
    public class goldui : MonoBehaviour
    {
        [field:SerializeField]
        public Gamedataobject gdo{get;private set;}
        public TMP_Text goldtext;
        void Start()
        {   
            goldtext=GetComponent<TMP_Text>();
        }


        void Update()
        {
            
        }
        private void FixedUpdate() {
            if(goldtext!=null){
            goldtext.text = gdo.gamedausing.gold.ToString();
            }
        }
    }
}