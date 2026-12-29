using System.Collections;
using UnityEngine;

public class VendorAction : MonoBehaviour
{
    public PlayerAIO aio;
    
    public void openShop()
    {
        StartCoroutine(shop());
    }

    IEnumerator shop()
    {
        yield return null;

        aio.doWhat.greeting = true;
        string dialogue = aio.yap.vendorChat();
        float waitTime = Mathf.Clamp(dialogue.Length * 0.025f, 2f, 8f);

        float timer = 0f;
        while (timer < waitTime + 1f && aio.doWhat.greeting)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        aio.yap.vendorSell();
        aio.doWhat.greeting = false;
        StartAmbience();
        aio.uiControl.goodsPanel.SetActive(true);
        aio.doWhat.shopping = true;
    }
    IEnumerator ambientLoop()
    {   
        yield return new WaitForSeconds(4f);

        while(aio.doWhat.shopping)
        {
            string dialogue = aio.yap.vendorChatAmbience();

            if (dialogue != "")
            {
                float waitTime = Mathf.Clamp(dialogue.Length*0.025f, 2f, 8f);
                float randomWait = Random.Range(3f, 8f);

                yield return new WaitForSeconds(waitTime + randomWait);
            } else
            {
                yield break;
            }   
        }
    }

    Coroutine ambienceRoutine;
    public void StartAmbience()
    {
        ambienceRoutine = StartCoroutine(ambientLoop());
    }
    public void StopAmbience()
    {
        if (ambienceRoutine != null)
        {
            StopCoroutine(ambienceRoutine);
            ambienceRoutine = null;
        }
    }

    public void quit()
    {
        StopAmbience();
        aio.doWhat.interacting = false;
        aio.doWhat.shopping = false;
        aio.uiControl.goodsPanel.SetActive(false);
        aio.uiControl.selectedGoods.SetActive(false);

        StartCoroutine(goodbyes());
    }

    IEnumerator goodbyes()
    {
        aio.doWhat.lockVendor = true;

        string dialogue = aio.yap.vendorChatGoodbye();
        float waitTime = Mathf.Clamp(dialogue.Length * 0.025f, 2f, 8f);

        yield return new WaitForSeconds(waitTime + 1);
        
        aio.doWhat.lockVendor = false;
        aio.uiControl.QuitShop();
    }
}