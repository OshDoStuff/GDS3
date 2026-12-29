using UnityEngine;

public class PlayerSensor : MonoBehaviour
{
    public Transform head;

    [Header("Sense NPC")]
    public Nametag currentTarget;
    public LayerMask interactable;
    private float interactRange = 2f;

    [ReadOnly] public Interactable interacted;
    [ReadOnly] public string jobs = "No";

    void Update()
    {
    //---Interact detect---
        jobs = "No";
        Ray ray = new Ray(head.position, head.forward);

        if(Physics.Raycast(ray, out RaycastHit hit, interactRange, interactable))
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
            
            Interactable interact = hit.collider.GetComponent<Interactable>();
            Vendor vendor = hit.collider.GetComponent<Vendor>();

            if(vendor != null)
            {
                jobs = vendor.GetJob();
            } else
            {
                jobs = "No";
            }

            interacted = interact;
        } else 
        {
            if (currentTarget != null)
            {
                currentTarget.SetTargeted(false);
                currentTarget = null;
            }
            interacted = null;
        }
    }

    [Header("Hands Sense")]
    //reserved for hands full
    public Transform handR;
    public Transform handL;
}