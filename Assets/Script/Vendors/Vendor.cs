using UnityEngine;

public class Vendor : MonoBehaviour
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
    private string originalName;
    void OnValidate()
    {
        if (string.IsNullOrEmpty(originalName) && !Special)
        originalName = gameObject.name;

        gameObject.name = Special ? "Osh" : originalName;
    }
}
