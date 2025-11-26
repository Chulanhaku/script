using UnityEngine;
using UnityEngine.UI;
using TMPro;  
namespace buildsystem{
public class textofbuilding : MonoBehaviour
{   
    public TMP_Text buildtext;
    void Awake(){
        buildtext=GetComponent<TMP_Text>();
    }
    public void textchange(buildplacer bdplc){
        buildtext.text = bdplc.activebuild.descirbe;
    }
}
}