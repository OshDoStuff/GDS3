using System.Collections;
using UnityEngine;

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

    public PlayerAIO aio;
    public Mother mother;
    private float moveSpeed;
    private float walkSpeed => aio.numbers.moveSpeed;
    private float sprintSpeed => aio.numbers.sprintSpeed;

    public void sprintTog()
    {
        aio.who.current = aio.who.current == Player.playerMoveMode.Sprint 
            ? aio.who.previous 
            : Player.playerMoveMode.Sprint;
        
        speedUpdate();
    }

    public void speedUpdate()
    {
        switch(aio.who.current)
        {
            case Player.playerMoveMode.Walk:
                moveSpeed = walkSpeed;
                break;
            case Player.playerMoveMode.Sprint:
                moveSpeed = sprintSpeed;
                break;
        }
    }

    [ReadOnly]public float x;
    [ReadOnly]public float y;
    [ReadOnly]public float z;

    public bool complete = false;
    
    public void MoveForward()   {z += moveSpeed;}
    public void MoveLeft()      {x -= moveSpeed;}
    public void MoveRight()     {x += moveSpeed;}
    public void MoveBack()      {z -= moveSpeed;}
    
    private Vector3 moveDir = Vector3.zero;
    void FixedUpdate()
    {   
        spin.rotation = Quaternion.Euler(0f, head.eulerAngles.y, 0f);
        moveDir = spin.forward * z + spin.right * x;

        float targetX = Mathf.Lerp(rb.linearVelocity.x, moveDir.x, 1f);
        float targetZ = Mathf.Lerp(rb.linearVelocity.z, moveDir.z, 1f);

        rb.linearVelocity = new Vector3(targetX, rb.linearVelocity.y, targetZ);
    }

    //-Inventory
    [ReadOnly] public bool InInventory = false;
    public void openInventory()
    {
        InInventory = true;
        aio.bag.updateInventory();
        aio.uiControl.shoppingListPanel.SetActive(false);
        aio.uiControl.inventoryPanel.SetActive(true);
    }

    public void closeInventory()
    {
        InInventory = false;
        aio.uiControl.inventoryPanel.SetActive(false);
    }

    [ReadOnly] public bool InShopList = false;
    public void openShopList()
    {
        InShopList = true;
        aio.bag.updateInventory();
        aio.uiControl.shoppingListPanel.SetActive(true);
        aio.uiControl.inventoryPanel.SetActive(false);
    }

    public void closeShopList()
    {
        InShopList = false;
        aio.uiControl.shoppingListPanel.SetActive(false);
    }

    [Header("NPC")]
    //-initiate interaction
    [ReadOnly] public bool interacting = false;
    [ReadOnly] public bool greeting = false;
    //-better control of the quit function.
    [ReadOnly] public bool shopping = false;
    public void interact()
    {   
        closeInventory();

        if (aio.feel.mother != null)
        {
            if(mother.questGive)
            {
                print("mother");
                aio.feel.mother.generateShoppingList();
                mother.questGive = false;
            } else
            {
                if(mother.CrossCheckShopList())
                {
                    print("Good job little one, the changes are yours");
                } else
                {
                    print("Haiyaaa... All those year I raised you only for you to fail at reading your shopping list");
                }
            }
        }

        if(aio.feel.jobs != "No")
        {
            VendorData vendor = aio.loader.LoadVendorWork(aio.feel.jobs);

            if(vendor != null)
            {
                interacting = true;
                aio.uiControl.OpenShop();
                StartCoroutine(openShop());
            }
        }
    }

    public void greetSpeedup()
    {
        greeting = false;
        aio.uiControl.FinishDialogue();
    }

    IEnumerator openShop()
    {
        yield return null;

        greeting = true;
        string dialogue = aio.work.vendorChat();
        float waitTime = Mathf.Clamp(dialogue.Length * 0.025f, 2f, 8f);

        float timer = 0f;
        while (timer < waitTime + 1f && greeting)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        aio.work.vendorSell();
        greeting = false;
        StartAmbience();
        aio.uiControl.goodsPanel.SetActive(true);
        shopping = true;
    }
    
    IEnumerator ambientLoop()
    {   
        yield return new WaitForSeconds(4f);

        while(shopping)
        {
            string dialogue = aio.work.vendorChatAmbience();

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
        aio.uiControl.goodsPanel.SetActive(false);
        aio.uiControl.selectedGoods.SetActive(false);

        StartCoroutine(goodbyes());
    }

    [ReadOnly] public bool lockVendor = false;
    IEnumerator goodbyes()
    {
        lockVendor = true;

        string dialogue = aio.work.vendorChatGoodbye();
        float waitTime = Mathf.Clamp(dialogue.Length * 0.025f, 2f, 8f);

        yield return new WaitForSeconds(waitTime + 1);
        
        lockVendor = false;
        aio.uiControl.QuitShop();
    }

    void Update()
    {
        if(interacting)
        {
            aio.cam.focused = false;
        }
    }
}