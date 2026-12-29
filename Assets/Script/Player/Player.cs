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
            item => item.itemName == goods.name);

        if(existingItem != null)
        {
            existingItem.quantity++;
        } else
        {
            inventory.Add(new InventoryItem(goods));
        }
    }

    //-State-
    public enum playerMoveMode
    {
        Walk,
        Sprint
    }
    [Header("MoveTog")]
    [ReadOnly] public playerMoveMode current = playerMoveMode.Walk;
    [ReadOnly] public playerMoveMode previous;

    //Attribute
    [ReadOnly]public float moveSpeed = 5f;
    [ReadOnly]public float sprintSpeed = 9f;
}