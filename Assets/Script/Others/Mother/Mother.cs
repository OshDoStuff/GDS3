using System.Collections.Generic;
using UnityEngine;

public class Mother : MonoBehaviour
{
    public bool questGive = true;
    public Player player;
    public ShoppingListControl control;

    public List<ShoppingList> shoppinglist = new List<ShoppingList>();
    private List<Goods> availableGoods = new List<Goods>();

    public void loadAllGoods ()
    {
        availableGoods.Clear();
        TextAsset[] shopFiles = Resources.LoadAll<TextAsset>("shop");

        foreach (TextAsset file in shopFiles)
        {
            VendorData vendor = JsonUtility.FromJson<VendorData>(file.text);

            foreach (Goods goods in vendor.goods)
            {
                availableGoods.Add(goods);
            }
        }
    }

    public void generateShoppingList()
    {
        shoppinglist.Clear();
        loadAllGoods();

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

        control.UpdateShoppingList();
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
            InventoryItem owned = player.inventory.Find(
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
}