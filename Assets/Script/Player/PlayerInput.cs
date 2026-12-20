using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public PlayerAIO aio;
    void Update()
    {
        //reset
        aio.doWhat.x = 0;
        aio.doWhat.z = 0;
        aio.cam.focused = true;
        
        //keybinds
        if(!aio.doWhat.complete) {
            if(!aio.doWhat.interacting)
            {
                if (Keyboard.current.wKey.isPressed) {aio.doWhat.MoveForward();}
                if (Keyboard.current.aKey.isPressed) {aio.doWhat.MoveLeft();}
                if (Keyboard.current.dKey.isPressed) {aio.doWhat.MoveRight();}
                if (Keyboard.current.sKey.isPressed) {aio.doWhat.MoveBack();}

                if(Keyboard.current.altKey.isPressed) {aio.cam.focused = false;}
                if(Keyboard.current.eKey.wasPressedThisFrame)   
                {
                    if(!aio.doWhat.InInventory) {aio.doWhat.openInventory();} 
                    else {aio.doWhat.closeInventory();}
                }
                if(Keyboard.current.qKey.wasPressedThisFrame)
                {
                    if(!aio.doWhat.InShopList) {aio.doWhat.openShopList();} 
                    else {aio.doWhat.closeShopList();}
                }
                if(Keyboard.current.ctrlKey.wasPressedThisFrame) {aio.doWhat.sprintTog();}
                if (!aio.doWhat.lockVendor)
                {
                    if(Mouse.current.leftButton.wasPressedThisFrame) {aio.doWhat.interact();}
                }
            }
            if (aio.doWhat.shopping)
            {
                if(Mouse.current.rightButton.wasPressedThisFrame) {aio.doWhat.quit();}
            }
            if (aio.doWhat.greeting)
            {
                if(Mouse.current.leftButton.wasPressedThisFrame) {aio.doWhat.greetSpeedup();}
            }
        }
    }
}