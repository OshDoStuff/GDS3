using UnityEngine;

public class JsonLoader : MonoBehaviour
{   
    public PlayerAIO aio;

    public VendorData LoadVendorWork(string jobs)
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("shop/" + jobs);
        
        if (jsonFile == null)
        {
            Debug.LogError("Vendor .JSON not found for: " + jobs);
            return null;
        }
        
        return JsonUtility.FromJson<VendorData>(jsonFile.text);
    }
    public Speech LoadVendorChat(string jobs)
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("dialogue/" + jobs);
        
        if (jsonFile == null)
        {
            Debug.LogError("Dialogue .JSON not found for: " + jobs);
            return null;
        }
        
        return JsonUtility.FromJson<Speech>(jsonFile.text);
    }

    public void loadAllGoods ()
    {
    
        TextAsset[] shopFiles = Resources.LoadAll<TextAsset>("shop");

        foreach (TextAsset file in shopFiles)
        {
            VendorData vendor = JsonUtility.FromJson<VendorData>(file.text);

            foreach (Goods goods in vendor.goods)
            {
                aio.mother.availableGoods.Add(goods);
            }
        }
    }
}