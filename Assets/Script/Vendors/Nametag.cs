using System.Collections;
using TMPro;
using UnityEngine;

public class Nametag : MonoBehaviour
{
    public TMP_Text nameText;
    private Transform playerCamera;
    private JsonLoader data;
    Vendor who;
    string vendorName;

    void Start()
    {
        who = GetComponentInParent<Vendor>();

        playerCamera = Camera.main.transform;
        data = FindFirstObjectByType<JsonLoader>();

        string job = GetVendorJob();
        if(job != "No")
        {
            Speech speech = data.LoadVendorChat(job);

            if(speech != null)
            {
                vendorName = speech.vendorName;
                nameText.text = vendorName;
            } 
        }
    }

    string GetVendorJob()
        {
            return  who.Butcher ? "butcher" :
                    who.VegieSeller ? "vegie_seller" :
                    who.FishSeller ? "fish_seller" :
                    who.ChickenSeller ? "chicken_seller" :
                    who.CondimentsSeller ? "condiment_seller" :
                    who.CandySeller ? "candy_seller" :
                    who.EggSeller ? "egg_seller" :
                    who.RiceSeller ? "rice_seller" :
                    who.DrinkSeller ? "drink_seller" :
                    who.Special ? "special" : "No";
        }

    public void SetTargeted(bool targeted)
    {
        if (targeted)
        {
            StartCoroutine(Bob());
        } else
        {
            StopAllCoroutines();
            nameText.text = vendorName;
        }
    }

    IEnumerator Bob()
    {
    while (true)
        {
            nameText.text = "> " + vendorName;
            yield return new WaitForSeconds(0.5f);

            nameText.text = " >" + vendorName;
            yield return new WaitForSeconds(0.5f);
        }
    }

    void LateUpdate()
    {
        transform.forward = playerCamera.forward;
    }
}