using UnityEngine;
using UnityEngine.UI;
using TMPro;  
namespace Datamanager{
    public class peopleui : MonoBehaviour
    {
        [field:SerializeField]
            public Gamedataobject gdo{get;private set;}
            public TMP_Text peopletext;
        void Start()
        {
            peopletext=GetComponent<TMP_Text>();
        }


        void Update()
        {
            
        }
        private void FixedUpdate() {
            if(peopletext!=null){
            peopletext.text = gdo.gamedausing.people.ToString();
            }
        }
    }
}