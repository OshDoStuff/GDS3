using UnityEngine;

public class VendorLoader : MonoBehaviour
{   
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
}