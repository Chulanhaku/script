using UnityEngine;
namespace GameInput
{
    public partial class Ainput{
        private static Ainput instance;
        public static Ainput Instance{
            get{
                if(instance==null){
                    instance = new Ainput();
                    instance.Enable();
                }
                return instance;
            }
            private set => instance = value;
        }
    } 
    
}

