using TMPro;
using UnityEngine;

public class ShoppingListControl : MonoBehaviour
{
    public Mother mother;
    public GameObject shoppingListEntryPrefab;
    public Transform shoppingListContent;

    public void UpdateShoppingList()
    {
        foreach (Transform child in shoppingListContent)
        {
            Destroy(child.gameObject);
        }

        foreach (ShoppingList item in mother.shoppinglist)
        {
            GameObject entry = Instantiate(
                shoppingListEntryPrefab,
                shoppingListContent
            );

            TMP_Text[] texts = entry.GetComponentsInChildren<TMP_Text>();

            texts[0].text = item.itemName;
            texts[1].text = "x" + item.quantity;
        }
    }
}
