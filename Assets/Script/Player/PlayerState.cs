using UnityEngine;

public class PlayerState : MonoBehaviour
{
    public PlayerAction work;
    public enum playerMovement
    {
        NormalWalk,
        Sprint
    }
    
    [Header("Movement")]
    [ReadOnly] public playerMovement currentMode = playerMovement.NormalWalk;
    [ReadOnly] public playerMovement previousMode;

    public void sprintTog()
    {
        if(currentMode == playerMovement.Sprint)
        {
            currentMode = previousMode;
        } else
        {
            currentMode = playerMovement.Sprint;    
        }
        work.speedUpdate();
    }
}