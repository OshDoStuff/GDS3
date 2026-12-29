using System.Collections.Generic;
using UnityEngine;

public class Mother : Interactable
{
    public bool questGive = true;
    public PlayerAIO aio;

    public List<ShoppingList> shoppinglist = new List<ShoppingList>();
    [ReadOnly] public List<Goods> availableGoods = new List<Goods>();
    
    public void generateShoppingList()
    {
        shoppinglist.Clear();
        aio.loader.loadAllGoods();

        if (availableGoods.Count == 0)
        {
            Debug.LogWarning("Mother have no goods to find");
            return;
        }

        int drawCount = Random.Range(3, 8);

        for (int i = 0; i < drawCount; i++)
        {
            Goods picked = availableGoods[Random.Range(0, availableGoods.Count)];

            ShoppingList exisiting = shoppinglist.Find(
                item => item.itemName == picked.name);

            if(exisiting != null)
            {
                exisiting.quantity++;
            } else
            {
                shoppinglist.Add (new ShoppingList
                {
                    itemName = picked.name,
                    quantity = 1,
                    price = picked.price
                });
            }
        }

        aio.control.UpdateShoppingList();
    }

    public float CostCalculate()
    {
        float total = 0f;

        foreach (ShoppingList item in shoppinglist)
        {
            total += item.price * item.quantity;
        }

        return total;
    }

    public bool CrossCheckShopList()
    {
        foreach (ShoppingList requested in shoppinglist)
        {
            InventoryItem owned = aio.who.inventory.Find(
                item => item.goods.name == requested.itemName);

            if(owned == null || owned.quantity < requested.quantity)
            {
                Debug.Log("Missing: " + requested.itemName);
                return false;
            }
        }

        Debug.Log("Shopping List Completed");
        return true;
    }

    public override void Interact()
    {
        if(questGive)
        {
            print("mother");
            generateShoppingList();
            questGive = false;
        } else
        {
            if(CrossCheckShopList())
            {
                print("Good job little one, the changes are yours");
            } else
            {
                print("Haiyaaa... All those year I raised you only for you to fail at reading your shopping list");
            }
        }
    }
}