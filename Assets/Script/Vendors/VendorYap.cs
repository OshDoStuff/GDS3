using UnityEngine;

public class VendorYap : MonoBehaviour
{
    public PlayerAIO aio;

    public string vendorChat()
    {
        Speech speech = aio.loader.LoadVendorChat(aio.feel.jobs);
        aio.uiControl.SetVendorName(speech.vendorName);

        if( speech != null && speech.chats != null &&
            speech.chats.greetings != null &&
            speech.chats.greetings.Length > 0)
        {
            int index = Random.Range(0, speech.chats.greetings.Length);

            string dialogue = speech.chats.greetings[index];

            aio.uiControl.SetDialogues(dialogue);
            return dialogue;
        }
        return "";
    }
    public string vendorChatAmbience()
    {
        Speech speech = aio.loader.LoadVendorChat(aio.feel.jobs);
        aio.uiControl.SetVendorName(speech.vendorName);
    
        if( speech != null && speech.chats != null &&
            speech.chats.ambience != null &&
            speech.chats.ambience.Length > 0)
        {
            int index = Random.Range(0, speech.chats.ambience.Length);
            string ambience = speech.chats.ambience[index];

            aio.uiControl.SetDialogues(ambience);
            return ambience;
        }
        return "";
    }
    public string vendorChatThankyou()
    {
        Speech speech = aio.loader.LoadVendorChat(aio.feel.jobs);
        aio.uiControl.SetVendorName(speech.vendorName);

        if (speech != null && speech.chats != null &&
            speech.chats.thankYou != null &&
            speech.chats.thankYou.Length > 0)
        {
            int index = Random.Range(0, speech.chats.thankYou.Length);
            string thankYou = speech.chats.thankYou[index];

            aio.uiControl.SetDialogues(thankYou);
            return thankYou;
        }
        return "";
    }
    public string vendorChatGoodbye()
    {
        Speech speech = aio.loader.LoadVendorChat(aio.feel.jobs);
        aio.uiControl.SetVendorName(speech.vendorName);

        if (speech != null && speech.chats != null &&
            speech.chats.goodbyes != null &&
            speech.chats.goodbyes.Length > 0)
        {
            int index = Random.Range(0, speech.chats.goodbyes.Length);
            string goodbyes = speech.chats.goodbyes[index];

            aio.uiControl.SetDialogues(goodbyes);
            return goodbyes;
        }
        return "";
    }
    public void vendorSell()
    {
        VendorData vendor = aio.loader.LoadVendorWork(aio.feel.jobs);
        Speech speech = aio.loader.LoadVendorChat(aio.feel.jobs);
        aio.uiControl.SetVendorName(speech.vendorName);
    
        if(vendor != null && speech != null)
        {
            aio.shop.Stock(vendor);
        }
    }
    public string vendorChatHaggleSuccess()
    {
        Speech speech = aio.loader.LoadVendorChat(aio.feel.jobs);
    
        if (speech != null && speech.chats != null &&
            speech.chats.haggleSucceed != null &&
            speech.chats.haggleSucceed.Length > 0)
        {
            int index = Random.Range(0, speech.chats.haggleSucceed.Length);
            string dialogue = speech.chats.haggleSucceed[index];
    
            aio.uiControl.SetDialogues(dialogue);
            return dialogue;
        }
        return "";
    }
    public string vendorChatHaggleFailed()
    {
        Speech speech = aio.loader.LoadVendorChat(aio.feel.jobs);
    
        if (speech != null && speech.chats != null &&
            speech.chats.haggleFailed != null &&
            speech.chats.haggleFailed.Length > 0)
        {
            int index = Random.Range(0, speech.chats.haggleFailed.Length);
            string dialogue = speech.chats.haggleFailed[index];
    
            aio.uiControl.SetDialogues(dialogue);
            return dialogue;
        }
        return "";
    }
    public string vendorChatPirateSuccess()
    {
        Speech speech = aio.loader.LoadVendorChat(aio.feel.jobs);
    
        if (speech != null && speech.chats != null &&
            speech.chats.pirateSucceed != null &&
            speech.chats.pirateSucceed.Length > 0)
        {
            int index = Random.Range(0, speech.chats.pirateSucceed.Length);
            string dialogue = speech.chats.pirateSucceed[index];
    
            aio.uiControl.SetDialogues(dialogue);
            return dialogue;
        }
        return "";
    }
    public string vendorChatPirateFailed()
    {
        Speech speech = aio.loader.LoadVendorChat(aio.feel.jobs);
    
        if (speech != null && speech.chats != null &&
            speech.chats.pirateFailed != null &&
            speech.chats.pirateFailed.Length > 0)
        {
            int index = Random.Range(0, speech.chats.pirateFailed.Length);
            string dialogue = speech.chats.pirateFailed[index];
    
            aio.uiControl.SetDialogues(dialogue);
            return dialogue;
        }
        return "";
    }
}