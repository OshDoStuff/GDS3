using System;

[System.Serializable]
public class InventoryItem
{
    public Goods goods;
    public int quantity;

    public InventoryItem(Goods goods)
    {
        this.goods = goods;
        quantity = 1;
    }
} 