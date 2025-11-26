using UnityEngine;
using System.Collections.Generic;
using System;
namespace Datamanager{
    public class Gamedataobject : MonoBehaviour
    {
        public Gamedata gamedausing;
        [field:SerializeField]
        public Savemanager savedata{get;private set;}
        private int countframe=0;
        private int countsecond=0;

        void Start()
        {   /*if(gamedausing==null){
            gamedausing = new Gamedata();
            }*/
            gamedausing = savedata.load();
            if(gamedausing==null){Debug.Log("no data");}
        }


        void Update()
        {
            
        }
        private void FixedUpdate() {
            countframe +=1;
            //Debug.Log(savedata.saveadress);
            if( countframe == 50 ){
                countframe = 0;
                countsecond+=1;
                if(countsecond==60){
                    gamedausing.gametime +=1;
                    countsecond=0;
                }
                gamedausing.gold += gamedausing.goldrate;
                gamedausing.people += gamedausing.peoplerate;
            }

        }
        void OnApplicationQuit(){
            savedata.save(gamedausing);
        }
    }
}