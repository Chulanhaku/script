using UnityEngine;
using GameInput;
using System.Collections.Generic;
using System;
using Datamanager;
namespace buildsystem{
public class buildplacer : MonoBehaviour

{
    public event Action changebuilditem;
    [field:SerializeField]
    public builddata activebuild{get;private set;}
    [SerializeField]
    private float maxbuilddsi = 3f;
    [SerializeField]
    private builder builder1;
    [SerializeField]
    private mous mouse;
    [SerializeField]
    private previewlayer pre;
    [SerializeField]
    private Changewant change;
    [field:SerializeField]
    public Gamedataobject gamedataobject{get;private set;}
    
    public void Start(){
        for(int i = 0;i<gamedataobject.gamedausing.wori.Count;i++){
        Vector3 cellzz = new Vector3();
        cellzz.x = gamedataobject.gamedausing.wori_x[i];
        cellzz.y = gamedataobject.gamedausing.wori_y[i];
        cellzz.z = gamedataobject.gamedausing.wori_z[i];
        builddata getone = change.getitem(gamedataobject.gamedausing.wori[i]);
        builder1.buildstart(cellzz,getone,gamedataobject);
        }
    }
    private void  Update(){
        var mposi = mouse.mouseposiworld;
        if (!ismouseinrange() || activebuild == null ){
            pre.clearpreview();
            return;}
        pre.showpreview(activebuild,mposi,builder1.checkifempty(mposi));
        if(mouse.ismousebutton(mousebutton.left)&&activebuild != null && builder1!= null&&builder1.checkifempty(mposi)){
            Debug.Log("playcerbuildqian");
            builder1.build(mouse.mouseposiworld,activebuild,gamedataobject);
        } 


    }
    
    private bool ismouseinrange(){
        return Vector3.Distance(mouse.mouseposiworld,transform.position) <= maxbuilddsi;
    }
    public void setactivebuild(builddata item){
        activebuild = item;
        changebuilditem?.Invoke();
    }

}
}