using NUnit.Framework;
using UnityEngine;

public class PlayerSensor : MonoBehaviour
{
    private Rigidbody rb;
    public Transform head;
    public LayerMask ground;
    private float groundDistance = 0.5f;
    
    [Header("Ground Sense")]
    public Transform groundCheck;
    public Vector3 groundNormal;

    [ReadOnly] public bool isGrounded;
    [ReadOnly] public bool onSlope;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        WhatsOnTheFloor();
    }

    void WhatsOnTheFloor()
    {
        if (Physics.Raycast(groundCheck.position, Vector3.down, out RaycastHit hit, groundDistance, ground))
        {
            isGrounded = true;
            groundNormal = hit.normal;
            onSlope = groundNormal != Vector3.up;
        } else
        {
            isGrounded = false;
            groundNormal = Vector3.up;
            onSlope = false;
        }
    }

    [Header("Hands Sense")]
    public Transform handR;
    public Transform handL;
}