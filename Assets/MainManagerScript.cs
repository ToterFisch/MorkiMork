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
public class MainManagerScript : NetworkBehaviour
{
    [System.Serialize]
    public Dictionary<string,Card> allcards = new Dictionary<string,Card>();



    public void Start()
    {
        
    }


}