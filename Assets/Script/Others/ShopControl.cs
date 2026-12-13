using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using Unity.VectorGraphics;
using UnityEditor.Rendering.Universal.ShaderGraph;
using UnityEngine;
using UnityEngine.UI;

public class ShopControl : MonoBehaviour
{
    public UIControls controls;
    public GameObject goodsEntryPrefab;
    public Transform goodsList;
    
    Goods selectedGoods;
    public void Stock(VendorData vendor)
    {
        foreach(Transform child in goodsList)
        {
            Destroy(child.gameObject);
        }

        foreach (Goods goods in vendor.goods)
        {
            GameObject entry = Instantiate(goodsEntryPrefab, goodsList);
            TMP_Text itemText = entry.GetComponentInChildren<TMP_Text>();
            Button button = entry.GetComponent<Button>();
            button.onClick.AddListener(() => SelectedGoods(goods));

            itemText.text = goods.name;
        }
    }

    public VendorAction whodowhat;
    public PlayerAction who;
    public TMP_Text selectedGoodsName;
    public TMP_Text selectedGoodsPrice; 
    public GameObject haggleDescription;
    public GameObject pirateDescription;
    public Player inventory;
    private float currentPrice;
    private int negotiationAttempts;
    private int maxNegotiationAttempts;

    public void SelectedGoods(Goods goods)
    {
        selectedGoods = goods;
        currentPrice = selectedGoods.price * priceMultiplier;
        negotiationAttempts = 0;
        maxNegotiationAttempts = Random.Range(1, 4);

        controls.goodsPanel.SetActive(false);
        controls.selectedGoods.SetActive(true);
        
        selectedGoodsName.text = selectedGoods.name;
        selectedGoodsPrice.text = currentPrice.ToString("F3") + "vnđ";

        TMP_Text haggleText = haggleDescription.GetComponentInChildren<TMP_Text>();
        TMP_Text pirateText = pirateDescription.GetComponentInChildren<TMP_Text>();

        haggleDescription.GetComponent<Button>().interactable = 
            goods.haggleDifficulty != 0;
        haggleText.text = goods.haggleDifficulty == 0 ?
        "Haggle(Unavailable)" : "Haggle(" + goods.haggleDifficulty + ")";

        pirateDescription.GetComponent<Button>().interactable =
            goods.pirateDifficulty != 0 && !piratedGoods.Contains(goods);
        pirateText.text = goods.pirateDifficulty == 0 ? 
        "Pirate(Unavailable)" : "Pirate(" + goods.pirateDifficulty + ")";
    }

    public void BuySelectedGoods()
    {
        inventory.AddItem(selectedGoods);
        string dialogue = whodowhat.vendorChatThankyou();
            if (pauseRoutine != null)
            {
                StopCoroutine(pauseRoutine);
            }
            pauseRoutine = StartCoroutine(PauseAmbience(dialogue));
        print("Bought " + selectedGoods.name);
    }

    public void HaggleGoods()
    {
        TMP_Text haggleText = haggleDescription.GetComponentInChildren<TMP_Text>();

        if (selectedGoods == null) return;

        int difficulty = selectedGoods.haggleDifficulty;

        if(difficulty == 0) return;

        if(negotiationAttempts >= maxNegotiationAttempts) return;
        negotiationAttempts ++;

        haggleDescription.GetComponent<Button>().interactable = 
            negotiationAttempts < maxNegotiationAttempts;

        int roll = Random.Range(1, 21);
        bool success = roll > difficulty;

        if (success) 
        {
            vendorDiscount();
            haggleDescription.GetComponent<Button>().interactable = false;
            string dialogue = whodowhat.vendorChatHaggleSuccess();
            if (pauseRoutine != null)
            {
                StopCoroutine(pauseRoutine);
            }
            pauseRoutine = StartCoroutine(PauseAmbience(dialogue));
            haggleText.text = "Haggle(Succeed)";
        } else 
        {   
            vendorRaise();
            string dialogue = whodowhat.vendorChatHaggleFailed();
            if (pauseRoutine != null)
            {
                StopCoroutine(pauseRoutine);
            }
            pauseRoutine = StartCoroutine(PauseAmbience(dialogue));
            print("Haggle Failed");
        } 
    }

    
    public void vendorDiscount()
    {
        int difficulty = selectedGoods.haggleDifficulty;
        int discountPercent = Mathf.RoundToInt(
            Mathf.Lerp(25f, 5f, (difficulty -1)/19f));

        currentPrice = selectedGoods.price*(1f - discountPercent/100f);
        selectedGoodsPrice.text = currentPrice.ToString("F3") + "vnđ";
    }

    public void vendorRaise()
    {
        bool priceIncrease = Random.value < 0.5f;
        int difficulty = selectedGoods.haggleDifficulty;

        if(priceIncrease)
        {
            int raisePercent = Mathf.RoundToInt(
                Mathf.Lerp(5f, 12f, (difficulty -1) / 19f));

            currentPrice *= 1f + raisePercent / 100f;
            selectedGoodsPrice.text = currentPrice.ToString("F3") + "vnđ";
        }
    }
    
    public List<Goods> piratedGoods = new List<Goods>();
    public void PirateGoods()
    {
        if (selectedGoods == null) return;

        int difficulty = selectedGoods.pirateDifficulty;

        if(difficulty == 0) return;

        int roll = Random.Range(1, 21);
        bool success = roll > difficulty;

        if (success) 
        {   
            goodsPirated();
            string dialogue = whodowhat.vendorChatPirateSuccess();
            if (pauseRoutine != null)
            {
                StopCoroutine(pauseRoutine);
            }
            pauseRoutine = StartCoroutine(PauseAmbience(dialogue));
            print("Pirate Success");
        } else 
        {
            pirateCaught();
            string dialogue = whodowhat.vendorChatPirateFailed();
            if (pauseRoutine != null)
            {
                StopCoroutine(pauseRoutine);
            }
            pauseRoutine = StartCoroutine(PauseAmbience(dialogue));
            print("Pirate Failed");
        } 
    }
    public void goodsPirated()
    {
        piratedGoods.Add(selectedGoods);
        pirateDescription.GetComponent<Button>().interactable = false;
        BuySelectedGoods();
    }

    public void pirateCaught()
    {
        piratedGoods.Add(selectedGoods);
        pirateDescription.GetComponent<Button>().interactable = false;
        PriceSpike();
    }

    private float priceMultiplier = 1f;
    public void PriceSpike()
    {
        priceMultiplier += 0.5f;

        currentPrice = selectedGoods.price * priceMultiplier;
        selectedGoodsPrice.text = "$" + currentPrice.ToString("F3");
    }

    Coroutine pauseRoutine;
    IEnumerator PauseAmbience(string dialogue)
    {
        who.StopAmbience();
        float waitTime = dialogue.Length*0.025f;
        yield return new WaitForSeconds(waitTime + 0.5f);
        who.StartAmbience();
    }
    public void BacktoBrowse()
    {
        controls.goodsPanel.SetActive(true);
        controls.selectedGoods.SetActive(false);
    }
}