using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerAction : MonoBehaviour
{
    private Rigidbody rb;
    void Start() 
    {
        rb = GetComponent<Rigidbody>();
        speedUpdate();    
    }

    public Transform head;
    public Transform spin;
    public PlayerSensor sense;
    public PlayerAttributes numbers;
    public PlayerState what;

    private float moveSpeed;
    private float walkSpeed => numbers.moveSpeed;
    private float sprintSpeed => numbers.sprintSpeed;
    public void speedUpdate()
    {
        switch(what.currentMode)
        {
            case PlayerState.playerMovement.NormalWalk:
                moveSpeed = walkSpeed;
                break;
            case PlayerState.playerMovement.Sprint:
                moveSpeed = sprintSpeed;
                break;
        }
    }

    [ReadOnly]public float x;
    [ReadOnly]public float y;
    [ReadOnly]public float z;
    
    public void MoveForward()   {z += moveSpeed;}
    public void MoveLeft()      {x -= moveSpeed;}
    public void MoveRight()     {x += moveSpeed;}
    public void MoveBack()      {z -= moveSpeed;}
    
    private Vector3 moveDir = Vector3.zero;
    void FixedUpdate()
    {   
        spin.rotation = Quaternion.Euler(0f, head.eulerAngles.y, 0f);
        moveDir = spin.forward * z + spin.right * x;

        rb.useGravity = !sense.onSlope;
        
        if(sense.onSlope)
        {
            SlopePhysics();
        } else
        {
            GroundPhysics();
        }
        Debug.DrawRay(transform.position, moveDir, Color.blue);
    }

    void SlopePhysics()
    {
        moveDir = Vector3.ProjectOnPlane(moveDir, sense.groundNormal).normalized * moveSpeed;

        rb.linearVelocity = moveDir;
    }

    private float groundAcceleration => numbers.groundAcceleration;
    private float airDrag => numbers.airDrag;
    void GroundPhysics()
    {   
        float timeComp = 1f / Mathf.Max(Time.timeScale, 0.01f);
        float currentAcceleration = sense.isGrounded? groundAcceleration : airDrag;
        
        moveDir = Vector3.ProjectOnPlane(moveDir, sense.groundNormal).normalized * moveSpeed;

        float targetX = Mathf.Lerp(rb.linearVelocity.x, moveDir.x, currentAcceleration * Time.deltaTime * timeComp);
        float targetZ = Mathf.Lerp(rb.linearVelocity.z, moveDir.z, currentAcceleration * Time.deltaTime * timeComp);

        rb.linearVelocity = new Vector3(targetX, rb.linearVelocity.y, targetZ);

        if(moveDir == Vector3.zero && what.currentMode == PlayerState.playerMovement.Sprint)
        {
            what.currentMode = what.previousMode;
            speedUpdate();
        }
    }
}