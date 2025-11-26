using UnityEngine;
using GameInput;
using UnityEngine.InputSystem;
using System.Collections.Generic;

namespace buildsystem{
    public class Changewant : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField]
        private List<builddata> buildlist;
        [SerializeField]
        private buildplacer bdpl;
        private int buildindex;
        private void OnEnable(){
            Ainput.Instance.Usual.Switchitem.performed += onnextitempress;
        }
        private void onnextitempress(InputAction.CallbackContext cbc){
            nextitem();
        }
        private void nextitem(){
            buildindex = (buildindex+1) % buildlist.Count;
            bdpl.setactivebuild(buildlist[buildindex]);
        }
        public builddata getitem(int number){
            foreach (var item in buildlist)
            {
                if(item.buildingtype==number){
                    return item;
                }
            }
            return null;
        }
    }
}