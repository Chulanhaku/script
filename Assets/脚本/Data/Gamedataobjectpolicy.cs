using UnityEngine;
using System.Collections.Generic;
using System;
namespace Datamanager{
    public class Gamedataobjectpolicy : MonoBehaviour
    {
       
        public Gamedata gamedausing;
        [field:SerializeField]
        public Savemanager savedata{get;private set;}

        void Start()
        {   
            gamedausing = savedata.load();
            if(gamedausing==null){Debug.Log("no data");}
        }


        void Update()
        {
                
        }
        private void FixedUpdate() {
        }
            
        void OnDestroy(){
            savedata.save(gamedausing);
        }
    }
}