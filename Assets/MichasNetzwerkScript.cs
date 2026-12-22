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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player1live = 10;
        player2live = 10;
    }

    // Update is called once per frame
    void Update()
    {
        if (IsHost)
        {
            SendLivesRPC(player1live,player2live);
            Debug.Log("ishost");
        }
        else
        {
            Debug.Log("isnothost");
        }
        if (IsClient)
        {
            Debug.Log("isClient");
        }
    }
    [Rpc(SendTo.Everyone)]
    public void SendLivesRPC(int player1live, int player2live)
    {
        Debug.Log(player1live);
    }

}
