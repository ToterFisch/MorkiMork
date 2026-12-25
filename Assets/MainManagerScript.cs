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
    public Dictionary<string,Card> allcardsdic = new Dictionary<string,Card>();
    public List<Card> allcards = new List<Card>();


    public void Start()
    {
        foreach(Card card in allcards)
        {
            allcardsdic.Add(card.name,card);
        }
    }


}