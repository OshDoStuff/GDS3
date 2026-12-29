using UnityEngine;

public class Door : Interactable
{
    public Renderer doorRenderer;

    public Color closedColor = Color.red;
    public Color openColor = Color.green;

    bool isOpen;

    void Start()
    {
        doorRenderer.material.color = closedColor;
    }

    public override void Interact()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            doorRenderer.material.color = openColor;
            Debug.Log("Door opened");
        }
        else
        {
            doorRenderer.material.color = closedColor;
            Debug.Log("Door closed");
        }
    }
}