using UnityEngine;

public class PlayerAIO : MonoBehaviour
{
    public Player who;
    public PlayerAction doWhat;
    public PlayerSensor feel;
    public PlayerAttributes numbers;
    public PlayerCam cam;

    [Header("Vendor")]
    public VendorLoader loader;
    public VendorAction work;

    [Header("UX/UI")]
    public UIControls uiControl;
    public InventoryControl bag;
}
