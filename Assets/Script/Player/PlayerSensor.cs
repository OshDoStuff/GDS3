using NUnit.Framework;
using Unity.Multiplayer.Center.Common.Analytics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSensor : MonoBehaviour
{
    private Rigidbody rb;
    public Transform head;
    public LayerMask ground;
    private float groundDistance = 0.5f;

    [Header("Sense NPC")]

    public Nametag currentTarget;
    public LayerMask npc;
    private float interactRange = 2f;

    public Vendor whosdis;
    public Mother mother;
    [ReadOnly] public string jobs = "No";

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

    //---NPC detect---
        jobs = "No";
        Ray ray = new Ray(head.position, head.forward);

        if(Physics.Raycast(ray, out RaycastHit hit, interactRange, npc))
        {   
            Nametag target = hit.collider.GetComponent<Vendor>() ?.GetComponentInChildren<Nametag>();

            if(target != currentTarget)
            {
                if(currentTarget != null)
                {
                    currentTarget.SetTargeted(false);
                }
                    currentTarget = target;

                if(currentTarget != null)
                {
                    currentTarget.SetTargeted(true);
                }
            }

            mother = hit.collider.GetComponentInParent<Mother>();
            whosdis = hit.collider.GetComponent<Vendor>();

            if(whosdis != null)
            {
                jobs =  whosdis.Butcher             ? "butcher" :
                        whosdis.VegieSeller         ? "vegie_seller" :
                        whosdis.FishSeller          ? "fish_seller" :
                        whosdis.ChickenSeller       ? "chicken_seller" :
                        whosdis.CondimentsSeller    ? "condiment_seller" :
                        whosdis.CandySeller         ? "candy_seller" :    
                        whosdis.EggSeller           ? "egg_seller" :
                        whosdis.RiceSeller          ? "rice_seller" :
                        whosdis.DrinkSeller         ? "drink_seller" : 
                        whosdis.Special             ? "special" : "No";
            } 
        } else
        {
            mother = null;
            whosdis = null;

            if (currentTarget != null)
            {
                currentTarget.SetTargeted(false);
                currentTarget = null;
            }
        }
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
    //reserved for hands full
    public Transform handR;
    public Transform handL;
}