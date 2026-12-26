using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Unity.Services.Multiplayer;
using System.Threading.Tasks;
using Unity.Netcode;
public class MichasNetzwerkScript : NetworkBehaviour
{
    public int player1live;
    public int player2live;
    public Card[] player1cards = new Card[3];
    public Card[] player2cards = new Card[3];
    public GameObject uistuff;
    public bool first;
    public int which;
    public Playermanagerscript player;
    public MainManagerScript manager;
    public Vector3[] enemypos = new Vector3[3];
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        manager = GameObject.Find("Manager").GetComponent<MainManagerScript>();
        player1live = 10;
        player2live = 10;
        first  = true;
        player = GameObject.Find("Playermanager").GetComponent<Playermanagerscript>();
        //needed for following logic
        for (int i = 0; i < 3; i++)
        {
            player1cards[i] = player.CardsInPlay[i];
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (first)
        {
            if (IsHost || IsClient)
            {
                first = false; 
                uistuff.SetActive(false);
            }
            if (IsHost)
            {
                which = 1;
            }
            else if (IsClient)
            {
                which = 2;
            }
        }
        if (which == 1)
        {
            for(int i = 0; i < 3; i++)
            {
                if (player.CardsInPlay[i] != player1cards[i])
                {
                    Debug.Log("callingrpc");
                    HostPlayedRPC(player.CardsInPlay[i].name,i);
                    player1cards[i] = player.CardsInPlay[i];
                }
            }
            
        }
        
    }
    public void PlayedCard(Card played,int where)
    {
        if (!IsHost && IsClient)
        {
            Debug.Log("reallyplaying");
            player1cards[where] = played;
            GameObject obj = Instantiate(player.CardObject,new Vector3(0,7,0), Quaternion.Euler(0,0,0));
            CardScript script = obj.GetComponent<CardScript>();
            script.das = played;
            Debug.Log("BeforeGoTo");
            StartCoroutine(script.GoTo(enemypos[where]));      //forgott it was a coroutine
            Debug.Log("AfterGoTo");
        }
        
    }
    
    [Rpc(SendTo.Everyone)]
    public void HostPlayedRPC(string name,int where)
    {
        
        Card newinplay = manager.allcardsdic[name];
        if (!IsHost && IsClient)
        {
            Debug.Log("calledrpc");
            if (newinplay.kind == "Creature")
            {
                Debug.Log("playingcard");
                PlayedCard(newinplay,where);
                Debug.Log("playedcard");
            } 
        }
    }
    [Rpc(SendTo.Everyone)]
    public void SendLivesRPC(int player1live, int player2live)
    {
        Debug.Log(player1live);
    }
    

}
