using UnityEngine;
using UnityEngine.InputSystem;
namespace GameInput{
    public enum mousebutton{
            left,right
    }
    public class mous : MonoBehaviour
    {
        private Ainput ainput;
        public Vector2 mouseposi{get;private set;}
        public Vector2 mouseposiworld => Camera.main.ScreenToWorldPoint(mouseposi);

        

        private bool leftpress;
        private bool rightpress;
        private void  OnEnable() {
            ainput = Ainput.Instance;
            ainput.Usual.Mouseposi.performed += onmouseperfor;
            ainput.Usual.Confirm.performed += onleftmousepressed;
            ainput.Usual.Confirm.canceled += onleftmouserelease;
            ainput.Usual.Cancel.performed += onrightmousepressed;
            ainput.Usual.Cancel.canceled += onrightmouserelease;

        }
        private void  OnDisable() {
            ainput.Usual.Mouseposi.performed -= onmouseperfor;
            ainput.Usual.Confirm.performed -= onleftmousepressed;
            ainput.Usual.Confirm.canceled -= onleftmouserelease;
            ainput.Usual.Cancel.performed -= onrightmousepressed;
            ainput.Usual.Cancel.canceled -= onrightmouserelease;
        }
        private void onmouseperfor(InputAction.CallbackContext cbc){
            mouseposi =  cbc.ReadValue<Vector2>();
        }
        private void onleftmousepressed(InputAction.CallbackContext cbc){
            leftpress = true;
        }
        private void onleftmouserelease(InputAction.CallbackContext cbc){
            leftpress = false;
        }
        private void onrightmousepressed(InputAction.CallbackContext cbc){
            rightpress = true;
        }
        private void onrightmouserelease(InputAction.CallbackContext cbc){
            rightpress = false;
        }
        public bool ismousebutton(mousebutton but){
            return but == mousebutton.left ? leftpress:rightpress;
        }
    }
}