using UnityEngine;
using UnityEngine.Tilemaps;
using Datamanager;
namespace buildsystem{

[CreateAssetMenu(fileName = "buildings",menuName="city/buildingedada")]
public class builddata : ScriptableObject
{
    [field:SerializeField]
    public string name1 {get;private set;}
    [field:SerializeField]
    public TileBase bdtile{get; private set;}
    [field:SerializeField]
    public Vector3 tileoffset{get;private set;}
    [field:SerializeField]
    public Sprite previewspri {get;private set;}
    [field:SerializeField]
    public Sprite uiicon {get;private set;}
    [field:SerializeField]
    public GameObject gameob{get;private set;}
    [field:SerializeField]
    public int buildingtype;
    [field:SerializeField]
    public string descirbe {get;private set;}


    public bool ifbuild(Gamedata gd){
        switch (buildingtype){
            case 1:
            if (gd.gold-100<0){return false;}
            break;
            case 2:
            if (gd.gold-500<0){return false;}
            break;
            case 3:
            if(gd.gold-19<0){return false;}
            break;
        
    }
    return true;
    }
    public void buildevent(Gamedata gd){
        //Debug.Log("xiaofu");
        switch (buildingtype){
            case 1:
            Debug.Log(gd.gold);
            gd.gold -=100;
            gd.peoplerate +=1;
            //Debug.Log("build1");
            //Debug.Log(gd.gold);
            break;
            case 2:
            gd.gold -=500;
            gd.peoplerate +=1;
            gd.goldrate +=1;
            //Debug.Log("build2");
            break;
            case 3:
            gd.gold -=100;
            gd.peoplerate -=10;
            gd.goldrate += 10;
            //Debug.Log("build3");
            break;
        }
    }
}
}
