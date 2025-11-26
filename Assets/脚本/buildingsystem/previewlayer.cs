using UnityEngine;
namespace buildsystem{
public class previewlayer : tilemapadder
{
    [SerializeField]
    private SpriteRenderer previewrenderer;
    public void showpreview(builddata item,Vector3 worldposi,bool isvalid){
        var cell = addtilemap.WorldToCell(worldposi);
        previewrenderer.enabled = true;
        previewrenderer.transform.position = addtilemap.CellToWorld(cell)+addtilemap.cellSize/2+item.tileoffset;
        previewrenderer.sprite = item.previewspri;
        previewrenderer.color = isvalid? new Color(0,1,0,0.5f): new Color(1,0,0,0.5f);
    }
    public void clearpreview(){
        previewrenderer.enabled =false;
    } 
}
}
