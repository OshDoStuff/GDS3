using TMPro;
using UnityEngine;

public class InventoryControl : MonoBehaviour
{
    public Player player;
    public GameObject inventoryEntryPrefab;
    public Transform inventoryContent;

    public void updateInventory()
    {
        foreach (Transform child in inventoryContent)
        {
            Destroy(child.gameObject);
        }

        foreach (InventoryItem item in player.inventory)
        {
            GameObject entry = Instantiate(
                inventoryEntryPrefab,
                inventoryContent
            );

            TMP_Text[] texts = entry.GetComponentsInChildren<TMP_Text>();

            texts[0].text = item.goods.name;
            texts[1].text = "x" + item.quantity;
        }
    }
}