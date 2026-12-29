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
using System.Linq;
public class MichasNetzwerkScript : NetworkBehaviour
{
    public int gamephase;
    //1=fightphase;2=mainphase;3=fightphase2;4=mainphase2
    public int player1live;
    public int player2live;
    public Card[] player1cards = new Card[3];
    public Card[] player2cards = new Card[3];
    public GameObject[] enemycards = new GameObject[3];
    public GameObject uistuff;
    
    public bool first;
    public int which;
    public Playermanagerscript player;
    public MainManagerScript manager;
    public Vector3[] enemypos = new Vector3[3];
    public GameObject SkipFightButton;
    public float timer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gamephase = -1;
        which = -1;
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
        ISession session = MultiplayerService.Instance.Sessions.Values.FirstOrDefault();
        if(session != null && session.PlayerCount == 2)
        {
            
        Debug.Log("connected");
        if (first)
        {
            if (IsHost || IsClient)
            {
                first = false; 
                uistuff.SetActive(false);
                gamephase = 2; //start in one of the fight steps
            }
            
        }
        //To determine the game phase
        if (IsHost)
        {
            //i know it sems and is stupid here, but i need it for my completion
            which = 1;
            if(gamephase == 1 || gamephase == 2)
            {
                player.phase = gamephase;
            }
            else
            {
                player.phase = gamephase;
            }
        }
        else
        {
            which = 2;
            if(gamephase == 3 || gamephase == 4)
            {
                player.phase = gamephase-2;
            }
            else
            {
                player.phase = gamephase+2;
            }
        }

        if (timer < 1)
            {
                timer += Time.deltaTime;
            }
            else
            {
                timer = 0;
                PhaseManagement();
            }
        
        }
    }
    public void PhaseManagement()
    {
        if (player.actions == 0 && player.phase == 2)
        {
            player.mana = 0;
            gamephase ++;
            //dont think i can do %4 here because then it could become 0
            if(gamephase == 5)
            {
                gamephase = 1;
            }
        }
        if (player.phase == 1)
        {
            SkipFightButton.SetActive(true);
        }
        else
        {
            SkipFightButton.SetActive(false);
        }
        SyncPhaseRPC(gamephase);
    }
    public void EndFightPhase()
    {
        if ( player.phase == 1)
        {
            Debug.Log("endfightphase");
            gamephase ++;
            if(gamephase == 5)
            {
                gamephase = 1;
            }
            player.actions = 3;
            Debug.Log("on"+gamephase);
            SyncPhaseRPC(gamephase);
            player.Upkeep();
        }
        
    }
    public void SynchronizeCreatures()
    {
        if (which == 1)
        {
            for(int i = 0; i < 3; i++)
            {
                if (player.CardsInPlay[i] != player1cards[i])
                {
                    if (player.CardsInPlay[i] == null)
                    {
                        //Debug.Log("callingrpc");
                        HostDeletedRPC(i);
                        player1cards[i] = player.CardsInPlay[i];
                    }
                    else
                    {
                        //Debug.Log("callingrpc");
                        HostPlayedRPC(player.CardsInPlay[i].name,i);
                        player1cards[i] = player.CardsInPlay[i];
                    }
                    
                }
            }
        }
        else if (which == 2)
        {
            for(int i = 0; i < 3; i++)
            {
                
                
                if (player.CardsInPlay[i] != player2cards[i])
                {
                     if (player.CardsInPlay[i] == null)
                    {
                        //Debug.Log("callingrpc");
                        ClientDeletedRPC(i);
                        player1cards[i] = player.CardsInPlay[i];
                    }
                    else
                    {
                        //Debug.Log("callingrpc");
                        ClientPlayedRPC(player.CardsInPlay[i].name,i);
                        player2cards[i] = player.CardsInPlay[i];
                    }
                }
            }
        }
    }
    public void PlayedCardHost(Card played,int where)
    {
        if (!IsHost)
        {
            //Debug.Log("reallyplaying");
            player1cards[where] = played;
            GameObject obj = Instantiate(player.CardObject,new Vector3(0,7,0), Quaternion.Euler(0,0,0));
            enemycards[where] = obj;
            CardScript script = obj.GetComponent<CardScript>();
            script.das = played;
            //Debug.Log("BeforeGoTo");
            StartCoroutine(script.GoTo(enemypos[where]));      //forgott it was a coroutine
            //Debug.Log("AfterGoTo");
        }
        
    }
    public void PlayedCardClient(Card played,int where)
    {
        if (IsHost)
        {
            //Debug.Log("reallyplaying");
            player2cards[where] = played;
            GameObject obj = Instantiate(player.CardObject,new Vector3(0,7,0), Quaternion.Euler(0,0,0));
            enemycards[where] = obj;
            CardScript script = obj.GetComponent<CardScript>();
            script.das = played;
            //Debug.Log("BeforeGoTo");
            StartCoroutine(script.GoTo(enemypos[where]));      //forgott it was a coroutine
            //Debug.Log("AfterGoTo");
        }
    }
    [Rpc(SendTo.Everyone)]
    public void HostPlayedRPC(string name,int where)
    {
        
        Card newinplay = manager.allcardsdic[name];
        if (!IsHost)
        {
            //Debug.Log("calledrpc");
            if (newinplay.kind == "Creature")
            {
                //Debug.Log("playingcard");
                PlayedCardHost(newinplay,where);  //why is this another function??? What did i do here
                //Debug.Log("playedcard");
            }
        }
    }
    [Rpc(SendTo.Everyone)]
    public void HostDeletedRPC(int where)
    {
        if (!IsHost)
        {
            player1cards[where] = null;
            CardScript script = enemycards[where].GetComponent<CardScript>();
            StartCoroutine(script.GoTo(new Vector3(0,7,0)));
            enemycards[where] = null;
        }
    }
    [Rpc(SendTo.Everyone)]
    public void ClientDeletedRPC(int where)
    {
        if (IsHost)
        {
            player2cards[where] = null;
            CardScript script = enemycards[where].GetComponent<CardScript>();
            StartCoroutine(script.GoTo(new Vector3(0,7,0)));
            enemycards[where] = null;
        }
    }
    [Rpc(SendTo.Everyone)]
    public void ClientPlayedRPC(string name,int where)
    {
        
        Card newinplay = manager.allcardsdic[name];
        if (IsHost)
        {
            //Debug.Log("calledrpc");
            if (newinplay.kind == "Creature")
            {
                //Debug.Log("playingcard");
                PlayedCardClient(newinplay,where);
                //Debug.Log("playedcard");
            } 
        }
    }
    [Rpc(SendTo.Everyone)]
    public void SendLivesRPC(int player1, int player2)
    {
        this.player1live = player1;
        this.player2live = player2;
    }
    [Rpc(SendTo.Everyone)]
    public void SyncPhaseRPC(int phase)
    {
        Debug.Log(which+"synchgamephase"+gamephase.ToString()+phase.ToString());
        gamephase = phase;
    }
    

}
