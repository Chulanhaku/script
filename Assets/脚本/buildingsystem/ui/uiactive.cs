using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
namespace buildsystem{
    public class uiactive : MonoBehaviour
    {
        [SerializeField]
        private buildplacer buildpl;
        private Image icon;
        public textofbuilding tob;

        private void Awake(){
            icon = GetComponent<Image>();
            buildpl.changebuilditem += changeitemicon;

        }
        private void Start(){
            changeitemicon();
        }
        private void changeitemicon(){
            if(buildpl.activebuild!=null){
                icon.enabled=true;
                icon.sprite = buildpl.activebuild.uiicon;
                tob.textchange(buildpl);
            }
            else{
                icon.enabled=false;

            }




        }
    }
}