using System.Collections;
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

    public PlayerCam look;
    public PlayerSensor sense;
    public PlayerAttributes numbers;
    public PlayerState what;
    public VendorLoader who;
    public VendorAction whodowhat;
    public UIControls engage;
    public InventoryControl bag;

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

    [ReadOnly] public bool InInventory = false;
    public void openInventory()
    {
        InInventory = true;
        bag.updateInventory();
        engage.inventoryPanel.SetActive(true);
    }

    public void closeInventory()
    {
        InInventory = false;
        engage.inventoryPanel.SetActive(false);
    }

    [Header("NPC")]

    //-initiate interaction
    [ReadOnly] public bool interacting = false;

    //-better control of the quit function.
    [ReadOnly] public bool shopping = false;
    public void interact()
    {   
        closeInventory();

        if(sense.jobs != "No")
        {
            VendorData vendor = who.LoadVendorWork(sense.jobs);

            if(vendor != null)
            {
                interacting = true;
                engage.OpenShop();
                StartCoroutine(openShop());
            }
        }
    }

    IEnumerator openShop()
    {
        string dialogue = whodowhat.vendorChat();
        float waitTime = Mathf.Clamp(dialogue.Length * 0.025f, 2f, 8f);

        yield return new WaitForSeconds(waitTime + 1);

        whodowhat.vendorSell();
        StartAmbience();
        engage.goodsPanel.SetActive(true);
        shopping = true;
    }
    
    IEnumerator ambientLoop()
    {   
        yield return new WaitForSeconds(4f);

        while(shopping)
        {
            string dialogue = whodowhat.vendorChatAmbience();

            if (dialogue != "")
            {
                float waitTime = Mathf.Clamp(dialogue.Length*0.025f, 2f, 8f);
                float randomWait = Random.Range(3f, 8f);

                yield return new WaitForSeconds(waitTime + randomWait);
            } else
            {
                yield break;
            }   
        }
    }

    Coroutine ambienceRoutine;
    public void StartAmbience()
    {
        ambienceRoutine = StartCoroutine(ambientLoop());
    }
    public void StopAmbience()
    {
        if (ambienceRoutine != null)
        {
            StopCoroutine(ambienceRoutine);
            ambienceRoutine = null;
        }
    }

    public void quit()
    {
        StopAmbience();
        interacting = false;
        shopping = false;
        engage.goodsPanel.SetActive(false);
        engage.selectedGoods.SetActive(false);

        StartCoroutine(goodbyes());
    }

    IEnumerator goodbyes()
    {
        string dialogue = whodowhat.vendorChatGoodbye();
        float waitTime = Mathf.Clamp(dialogue.Length * 0.025f, 2f, 8f);

        yield return new WaitForSeconds(waitTime + 1);

        engage.QuitShop();
    }

    void Update()
    {
        if(interacting)
        {
            look.focused = false;
        }
    }
}