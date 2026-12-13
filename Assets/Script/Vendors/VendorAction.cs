using System.Collections;
using System.Diagnostics.Tracing;
using UnityEngine;

public class VendorAction : MonoBehaviour
{
    public VendorLoader data;
    public PlayerSensor sense;
    public UIControls show;
    public ShopControl shop;

    public string vendorChat()
    {
        Speech speech = data.LoadVendorChat(sense.jobs);
        show.SetVendorName(speech.vendorName);

        if( speech != null && speech.chats != null &&
            speech.chats.greetings != null &&
            speech.chats.greetings.Length > 0)
        {
            int index = Random.Range(0, speech.chats.greetings.Length);

            string dialogue = speech.chats.greetings[index];

            show.SetDialogues(dialogue);
            return dialogue;
        }
        return "";
    }

    public string vendorChatAmbience()
    {
        Speech speech = data.LoadVendorChat(sense.jobs);
        show.SetVendorName(speech.vendorName);
    
        if( speech != null && speech.chats != null &&
            speech.chats.ambience != null &&
            speech.chats.ambience.Length > 0)
        {
            int index = Random.Range(0, speech.chats.ambience.Length);
            string ambience = speech.chats.ambience[index];

            show.SetDialogues(ambience);
            return ambience;
        }
        return "";
    }

    public string vendorChatThankyou()
    {
        Speech speech = data.LoadVendorChat(sense.jobs);
        show.SetVendorName(speech.vendorName);

        if (speech != null && speech.chats != null &&
            speech.chats.thankYou != null &&
            speech.chats.thankYou.Length > 0)
        {
            int index = Random.Range(0, speech.chats.thankYou.Length);
            string thankYou = speech.chats.thankYou[index];

            show.SetDialogues(thankYou);
            return thankYou;
        }
        return "";
    }

    public string vendorChatGoodbye()
    {
        Speech speech = data.LoadVendorChat(sense.jobs);
        show.SetVendorName(speech.vendorName);

        if (speech != null && speech.chats != null &&
            speech.chats.goodbyes != null &&
            speech.chats.goodbyes.Length > 0)
        {
            int index = Random.Range(0, speech.chats.goodbyes.Length);
            string goodbyes = speech.chats.goodbyes[index];

            show.SetDialogues(goodbyes);
            return goodbyes;
        }
        return "";
    }
    public void vendorSell()
    {
        VendorData vendor = data.LoadVendorWork(sense.jobs);
        Speech speech = data.LoadVendorChat(sense.jobs);
        show.SetVendorName(speech.vendorName);
    
        if(vendor != null && speech != null)
        {
            shop.Stock(vendor);
        }
    }

    public string vendorChatHaggleSuccess()
    {
        Speech speech = data.LoadVendorChat(sense.jobs);
    
        if (speech != null && speech.chats != null &&
            speech.chats.haggleSucceed != null &&
            speech.chats.haggleSucceed.Length > 0)
        {
            int index = Random.Range(0, speech.chats.haggleSucceed.Length);
            string dialogue = speech.chats.haggleSucceed[index];
    
            show.SetDialogues(dialogue);
            return dialogue;
        }
        return "";
    }

    public string vendorChatHaggleFailed()
    {
        Speech speech = data.LoadVendorChat(sense.jobs);
    
        if (speech != null && speech.chats != null &&
            speech.chats.haggleFailed != null &&
            speech.chats.haggleFailed.Length > 0)
        {
            int index = Random.Range(0, speech.chats.haggleFailed.Length);
            string dialogue = speech.chats.haggleFailed[index];
    
            show.SetDialogues(dialogue);
            return dialogue;
        }
        return "";
    }

    public string vendorChatPirateSuccess()
    {
        Speech speech = data.LoadVendorChat(sense.jobs);
    
        if (speech != null && speech.chats != null &&
            speech.chats.pirateSucceed != null &&
            speech.chats.pirateSucceed.Length > 0)
        {
            int index = Random.Range(0, speech.chats.pirateSucceed.Length);
            string dialogue = speech.chats.pirateSucceed[index];
    
            show.SetDialogues(dialogue);
            return dialogue;
        }
        return "";
    }

    public string vendorChatPirateFailed()
    {
        Speech speech = data.LoadVendorChat(sense.jobs);
    
        if (speech != null && speech.chats != null &&
            speech.chats.pirateFailed != null &&
            speech.chats.pirateFailed.Length > 0)
        {
            int index = Random.Range(0, speech.chats.pirateFailed.Length);
            string dialogue = speech.chats.pirateFailed[index];
    
            show.SetDialogues(dialogue);
            return dialogue;
        }
        return "";
    }
}