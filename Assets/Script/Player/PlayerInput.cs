using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public PlayerAction work;
    public PlayerState what;
    public PlayerCam mouse;
    void Update()
    {
        //reset
        work.x = 0;
        work.z = 0;
        mouse.focused = true;
        
        //keybinds
        if(!work.interacting)
        {
            if (Keyboard.current.wKey.isPressed) {work.MoveForward();}
            if (Keyboard.current.aKey.isPressed) {work.MoveLeft();}
            if (Keyboard.current.dKey.isPressed) {work.MoveRight();}
            if (Keyboard.current.sKey.isPressed) {work.MoveBack();}
            
            if(Keyboard.current.altKey.isPressed) {mouse.focused = false;}
            
            if (Keyboard.current.spaceKey.wasPressedThisFrame) {}

            if(Keyboard.current.xKey.wasPressedThisFrame) {}
            if(Keyboard.current.eKey.wasPressedThisFrame)
            {
                if(!work.InInventory) {work.openInventory();} 
                else {work.closeInventory();}
            }
            if(Keyboard.current.qKey.wasPressedThisFrame)
            {
                if(!work.InShopList) {work.openShopList();} 
                else {work.closeShopList();}
            }
            if(Keyboard.current.ctrlKey.wasPressedThisFrame) {what.sprintTog();}    
            if (!work.lockVendor)
            {
                if(Mouse.current.leftButton.wasPressedThisFrame) {work.interact();}
            }
        }
        if (work.shopping)
        {
            if(Mouse.current.rightButton.wasPressedThisFrame) {work.quit();}
        }
        if (work.greeting)
        {
            if(Mouse.current.leftButton.wasPressedThisFrame) {work.greetSpeedup();}
        }
    }
}