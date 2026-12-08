using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public PlayerAction work;
    public PlayerState what;
    public PlayerCam mouse;
    void Update()
    {
        work.x = 0;
        work.z = 0;

        if (Keyboard.current.wKey.isPressed) {work.MoveForward();}
        if (Keyboard.current.aKey.isPressed) {work.MoveLeft();}
        if (Keyboard.current.dKey.isPressed) {work.MoveRight();}
        if (Keyboard.current.sKey.isPressed) {work.MoveBack();}

        if (Keyboard.current.spaceKey.wasPressedThisFrame) {}

        if(Keyboard.current.altKey.isPressed)
        {
            mouse.focused = false;
        } else {
            mouse.focused = true;
        }

        if(Keyboard.current.xKey.wasPressedThisFrame) {}
        if(Keyboard.current.ctrlKey.wasPressedThisFrame) {what.sprintTog();}
    }
}