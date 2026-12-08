using UnityEngine;

public class PlayerAttributes : MonoBehaviour
{
//---Float---
    [ReadOnly]public float moveSpeed = 5f;
    [ReadOnly]public float sprintSpeed = 9f;
    [ReadOnly] public float jump = 6f;
    [ReadOnly] public float slopeJump = 5f;
    [ReadOnly] public float groundAcceleration = 10f;
    [ReadOnly] public float airDrag = 2;
    [ReadOnly] public float climbSpeed = 3f;

//---Int---
    [ReadOnly] public int maxJump = 1;
}