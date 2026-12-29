using UnityEngine;

public class Vendor : Interactable
{
    //-A checklist to define who sells what
    public bool Butcher;
    public bool VegieSeller;
    public bool FishSeller;
    public bool ChickenSeller;
    public bool CondimentsSeller;
    public bool CandySeller;
    public bool EggSeller;
    public bool RiceSeller;
    public bool DrinkSeller;

    public bool Special;

    //-Auto Nametag-
    public GameObject nametag;
    private PlayerAIO aio;

    public override void Interact()
    {   
        string jobs = GetJob();
        
        if(jobs != "No")
        {
            VendorData vendor = aio.loader.LoadVendorWork(jobs);

            if(vendor != null)
            {
                aio.doWhat.interacting = true;
                aio.uiControl.OpenShop();
                aio.work.openShop();
            }
        }
    }

    public string GetJob()
    {
        return
        Butcher             ? "butcher" :
        VegieSeller         ? "vegie_seller" :
        FishSeller          ? "fish_seller" :
        ChickenSeller       ? "chicken_seller" :
        CondimentsSeller    ? "condiment_seller" :
        CandySeller         ? "candy_seller" :    
        EggSeller           ? "egg_seller" :
        RiceSeller          ? "rice_seller" :
        DrinkSeller         ? "drink_seller" : 
        Special             ? "special" : "No";
    }

    void Start()
    {
        GameObject tag = Instantiate(nametag, transform);
        aio = FindFirstObjectByType<PlayerAIO>();
    }
}