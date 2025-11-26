using UnityEngine;
using UnityEngine.Tilemaps;

using System;
namespace buildsystem{

[Serializable]
public class buildable
{
    [field:SerializeField]
    public  Tilemap parentmap{get;private set;}
    [field:SerializeField]
    public builddata buildabletype{get;private set;}
    [field:SerializeField]
    public GameObject gameob{get ;private set;}
    [field:SerializeField]
    public Vector3Int cell{get;private set;}
    public buildable(builddata tp,Vector3Int cl,Tilemap pm,GameObject obj =  null){
        parentmap = pm;
        buildabletype = tp;
        gameob = obj;
        cell = cl;
    }
    public void destory(){
        if(gameob != null){
            UnityEngine.Object.Destroy(gameob);
        }
        parentmap.SetTile(cell,null);
    }
}
}