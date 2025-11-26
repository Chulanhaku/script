using UnityEngine;
using UnityEngine.InputSystem;
namespace GameInput{
    public class Keyboard : MonoBehaviour
    {
        private Ainput ainput;
        public bool uppress{get;private set;}
        public bool downpress{get;private set;}
        public bool leftpress{get;private set;}
        public bool rightpress{get;private set;}
        private void  OnEnable() {
            ainput = Ainput.Instance;
            ainput.Usual.Up.performed += onuppressed;
            ainput.Usual.Up.canceled += onuprelease;
            ainput.Usual.Down.performed += ondownpressed;
            ainput.Usual.Down.canceled += ondownrelease;
            ainput.Usual.Left.performed += onleftpressed;
            ainput.Usual.Left.canceled += onleftrelease;
            ainput.Usual.Right.performed += onrightpressed;
            ainput.Usual.Right.canceled += onrightrelease;

        }
        private void  OnDisable() {
            ainput.Usual.Up.performed -= onuppressed;
            ainput.Usual.Up.canceled -= onuprelease;
            ainput.Usual.Down.performed -= ondownpressed;
            ainput.Usual.Down.canceled -= ondownrelease;
            ainput.Usual.Left.performed -= onleftpressed;
            ainput.Usual.Left.canceled -= onleftrelease;
            ainput.Usual.Right.performed -= onrightpressed;
            ainput.Usual.Right.canceled -= onrightrelease;
        }
        private void onleftpressed(InputAction.CallbackContext cbc){
            leftpress = true;
        }
        private void onleftrelease(InputAction.CallbackContext cbc){
            leftpress = false;
        }
        private void onrightpressed(InputAction.CallbackContext cbc){
            rightpress = true;
        }
        private void onrightrelease(InputAction.CallbackContext cbc){
            rightpress = false;
        }
        private void onuppressed(InputAction.CallbackContext cbc){
            uppress = true;
        }
        private void onuprelease(InputAction.CallbackContext cbc){
            uppress = false;
        }
        private void ondownpressed(InputAction.CallbackContext cbc){
            downpress = true;
        }
        private void ondownrelease(InputAction.CallbackContext cbc){
            downpress = false;
        }
    }
}