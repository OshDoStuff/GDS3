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
    private float moveSpeed;
    private float walkSpeed => aio.who.moveSpeed;
    private float sprintSpeed => aio.who.sprintSpeed;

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
            if(aio.mother.questGive)
            {
                print("mother");
                aio.feel.mother.generateShoppingList();
                aio.mother.questGive = false;
            } else
            {
                if(aio.mother.CrossCheckShopList())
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
                aio.work.openShop();
            }
        }
    }

    public void greetSpeedup()
    {
        greeting = false;
        aio.uiControl.FinishDialogue();
    }

    public void quit()
    {
        aio.work.quit();
    }

    [ReadOnly] public bool lockVendor = false;

    void Update()
    {
        if(interacting)
        {
            aio.cam.focused = false;
        }
    }
}