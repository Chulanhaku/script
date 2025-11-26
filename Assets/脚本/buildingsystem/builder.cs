using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using Datamanager;
namespace buildsystem{
public class builder :  tilemapadder
{
    GameObject itemobject = null;
    
    private  Dictionary<Vector3Int,buildable> buildables = new();
    [field:SerializeField]
    public Gamedataobject gamedataobject{get;private set;}
    
    
    
    public void build(Vector3 buildposi,builddata buildingwant,Gamedataobject gamedataobject){
        var cellposi = addtilemap.WorldToCell(buildposi);
        
        if(buildingwant.bdtile!=null&&buildingwant.ifbuild(gamedataobject.gamedausing)){
            var tilechange = new TileChangeData(cellposi,buildingwant.bdtile,Color.white,Matrix4x4.Translate(buildingwant.tileoffset));
            addtilemap.SetTile(tilechange,false);
            Debug.Log("settile");
            buildingwant.buildevent(gamedataobject.gamedausing);
            gamedataobject.gamedausing.wori.Add(buildingwant.buildingtype);
            gamedataobject.gamedausing.wori_x.Add(cellposi.x);
            gamedataobject.gamedausing.wori_y.Add(cellposi.y);
            gamedataobject.gamedausing.wori_z.Add(cellposi.z);
            //Debug.Log("builder"+gamedataobject.gamedausing.gold);
        
        if(buildingwant.gameob!=null){
            itemobject = Instantiate(buildingwant.gameob,addtilemap.CellToWorld(cellposi)+addtilemap.cellSize /2+buildingwant.tileoffset,Quaternion.identity);
        }
        var buildableins = new buildable(buildingwant,cellposi,addtilemap,itemobject);
        buildables.Add(cellposi,buildableins);
        }
    }



    public void buildstart(Vector3 buildposi,builddata buildingwant,Gamedataobject gamedataobject){
        var cellposi = addtilemap.WorldToCell(buildposi);
        
        if(buildingwant.bdtile!=null){
            var tilechange = new TileChangeData(cellposi,buildingwant.bdtile,Color.white,Matrix4x4.Translate(buildingwant.tileoffset));
            addtilemap.SetTile(tilechange,false);
            //gamedataobject.gamedausing.wori.Add(buildingwant.buildingtype);
            //gamedataobject.gamedausing.wori_x.Add(cellposi.x);
            //gamedataobject.gamedausing.wori_y.Add(cellposi.y);
            //gamedataobject.gamedausing.wori_z.Add(cellposi.z);
            //Debug.Log("builder"+gamedataobject.gamedausing.gold);
        }
        if(buildingwant.gameob!=null){
            itemobject = Instantiate(buildingwant.gameob,addtilemap.CellToWorld(cellposi)+addtilemap.cellSize /2+buildingwant.tileoffset,Quaternion.identity);
        }
        var buildableins = new buildable(buildingwant,cellposi,addtilemap,itemobject);
        //buildables.Add(cellposi,buildableins);
    }





    public void builddestory(Vector3 world){
        var dcellposi = addtilemap.WorldToCell(world);
        if(buildables.ContainsKey(dcellposi)){return;}
        var builda = buildables[dcellposi];
        buildables.Remove(dcellposi);
        builda.destory();
    }

    public bool checkifempty(Vector3 thatcellposi){
        var thatcell = addtilemap.WorldToCell(thatcellposi);
        return !buildables.ContainsKey(thatcell)&&addtilemap.GetTile(thatcell)==null;//contain=1 !=0, isempty=0 =>not  empty
    }
}
}