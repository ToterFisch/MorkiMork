using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Unity.Services.Multiplayer;
using System.Threading.Tasks;
public class SessionManagementScript : MonoBehaviour
{
    public TMP_InputField lobbynameui;
    public TMP_InputField lobbycodeui;
    public TMP_InputField codeinputui;
    public GameObject normal;
    public GameObject createcontainer;
    public GameObject joincontainer;
    public ISession session = null; //fun fact it is actually pretty hard to find out what type a session has if youre as stupid as i am

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if ( session != null && session.PlayerCount == 2)
        {
            GoToNormal();
        }
    }

    public void GoToCreate(){
        normal.SetActive(false);
        createcontainer.SetActive(true);
    }
    public void GoToJoin(){
        normal.SetActive(false);
        joincontainer.SetActive(true);
    }
    public void GoToNormal(){
        createcontainer.SetActive(false);
        joincontainer.SetActive(false);
        normal.SetActive(true);
    }
    //I copied this Code from this website: https://docs.unity.com/en-us/mps-sdk/create-session  (last visited 12-22-226)       and modified it a little
    //bits of it are used otherwhere in this script 
    //I also dont really know how this async stuff works (seems to work a little bit like Coroutines) ... gonna be funny
    async Task StartSessionAsHost()
    {
        if (lobbynameui.text != "" && session == null)
        {
            var options = new SessionOptions
            {
              MaxPlayers = 2,
              Name = lobbynameui.text
            }.WithRelayNetwork(); // or WithDistributedAuthorityNetwork() to use Distributed Authority instead of Relay
            session = await MultiplayerService.Instance.CreateSessionAsync(options);
            lobbycodeui.text = session.Code;
        }
    }
    //from here on i still use some stuff from the website but couldnt copy paste them anymore
    async Task FindSessionToJoin()
    {
        if (session == null && lobbycodeui.text != "")
        {
            session = await MultiplayerService.Instance.JoinSessionByCodeAsync(lobbycodeui.text);
        }
    }
}
