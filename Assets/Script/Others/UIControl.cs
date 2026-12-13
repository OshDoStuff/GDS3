using System.Collections;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class UIControls : MonoBehaviour
{   
    public GameObject panel;
    public GameObject goodsPanel;
    public GameObject selectedGoods;
    public GameObject inventoryPanel;
    void Start()
    {
        panel.SetActive(false);
        goodsPanel.SetActive(false);
        inventoryPanel.SetActive(false);
        selectedGoods.SetActive(false);
    }

    public void OpenShop()
    {
        panel.SetActive(true);
    }

    public void QuitShop()
    {
        panel.SetActive(false);
    }

    public TMP_Text vendorNameText;

    public void SetVendorName(string name)
    {
        vendorNameText.text = name;
    }

    public TMP_Text vendorDialogueText;

    public void SetDialogues(string dialogue)
    {
        StopAllCoroutines();
        StartCoroutine(TypeDialogues(dialogue));
    }

    IEnumerator TypeDialogues(string dialogue)
    {
        vendorDialogueText.text = dialogue;
        vendorDialogueText.maxVisibleCharacters = 0;

        for (int i = 0; i < dialogue.Length; i++)
        {
            vendorDialogueText.maxVisibleCharacters = i+1;
            yield return new WaitForSeconds(0.025f);
        }
    }
}