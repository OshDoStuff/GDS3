using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public PlayerAction actions;
    public PlayerCam mouse;
    void Update()
    {
        actions.x = 0;
        actions.z = 0;

        if (Keyboard.current.wKey.isPressed) {actions.MoveForward();}
        if (Keyboard.current.aKey.isPressed) {actions.MoveLeft();}
        if (Keyboard.current.dKey.isPressed) {actions.MoveRight();}
        if (Keyboard.current.sKey.isPressed) {actions.MoveBack();}

        if (Keyboard.current.spaceKey.wasPressedThisFrame) {actions.Jump();}

        if(Keyboard.current.altKey.isPressed)
        {
            mouse.focused = false;
        } else {
            mouse.focused = true;
        }

        if(Keyboard.current.xKey.wasPressedThisFrame) {actions.ExitClimb();}
    }
}