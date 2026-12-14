using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [ReadOnly] public float cash;
    [ReadOnly] public float budget = 700;
    [ReadOnly] public List<InventoryItem> inventory = new List<InventoryItem>();
    
    public void AddItem(Goods goods)
    {
        InventoryItem existingItem = inventory.Find(
            item => item.goods == goods
        );

        if(existingItem != null)
        {
            existingItem.quantity++;
        } else
        {
            inventory.Add(new InventoryItem(goods));
        }
    }
}
