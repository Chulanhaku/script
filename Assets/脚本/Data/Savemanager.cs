using UnityEngine;
using System.IO;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace Datamanager{
    
    
    public class Savemanager : MonoBehaviour 
        
    
    {   
        [field:SerializeField]
        public string saveadress{get;private set;}
    void Awake(){
            saveadress = Path.Combine(Application.persistentDataPath,"gamedata.json");
            //Debug.Log(saveadress);
        }
        
        public void save(Gamedata gd){
            string json = JsonConvert.SerializeObject(gd, Formatting.Indented);//JsonUtility.ToJson(gd,true);
            File.WriteAllText(saveadress,json);
            Debug.Log("save dayo");
        }
        public Gamedata load(){
            if(File.Exists(saveadress)){
                string json = File.ReadAllText(saveadress);
                return JsonConvert.DeserializeObject<Gamedata>(json);//JsonUtility.FromJson<Gamedata>(json);
            }
            else{
                Gamedata bereturn=new Gamedata{};
                int[] array = { 1, 2, 3, 4, 5 ,6};
                bereturn.usable = new List<int>(array);
                return bereturn;
            }
        }

    }
}