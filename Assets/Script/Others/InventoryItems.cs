[System.Serializable]
public class InventoryItem
{
    public string itemName;
    public Goods goods;
    public int quantity;

    public InventoryItem(Goods goods)
    {
        this.goods = goods;
        itemName = goods.name;
        quantity = 1;
    }
} 