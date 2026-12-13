//work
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

//talk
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