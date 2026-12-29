//NPC-work
[System.Serializable]
public class VendorData
{
    public string vendorType;
    public Goods[] goods;
}

[System.Serializable]
public class Goods
{
    public string name;
    public float price;
    public int haggleDifficulty;
    public int pirateDifficulty;
}

//Vendor-talk
[System.Serializable]
public class Speech
{
    public string vendorType;
    public string vendorName;
    public Chats chats;
}

[System.Serializable] 
public class Chats
{
    public string[] greetings;
    public string[] ambience;
    public string[] thankYou;
    public string[] haggleSucceed;
    public string[] haggleFailed;
    public string[] pirateSucceed;
    public string[] pirateFailed;
    public string[] goodbyes;
}

//Inventory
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

//Mother
[System.Serializable]
public class ShoppingList
{
    public string itemName;
    public int quantity;
    public float price;
}

[System.Serializable]
public class MotherSpeech
{
    
}