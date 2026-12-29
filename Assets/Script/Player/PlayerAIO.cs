using UnityEngine;

public class PlayerAIO : MonoBehaviour
{
    [Header("Player")]
    public Player who;
    public PlayerAction doWhat;
    public PlayerSensor feel;
    public PlayerCam cam;

    [Header("Vendor")]
    public JsonLoader loader;
    public VendorYap yap;
    public VendorAction work;

    [Header("UX/UI")]
    public UIControls uiControl;
    public InventoryControl bag;
    public ShoppingListControl control;
    public ShopControl shop;

    [Header("Mother")]
    public Mother mother;
}
