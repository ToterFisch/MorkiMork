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
public class Playermanagerscript : MonoBehaviour
{
    public List<Card> Deck = new List<Card>();
    public List<Card> Handcards = new List<Card>();                 //why the hell did i start naming my variables with capital letters
    public GameObject[] HandObjects = new GameObject[6];
    public Vector3[] Handpositions = new Vector3[6];
    public GameObject CardObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void FillHand()
    {
        for (int i = 0; i< Handcards.Count; i++)
        {
            HandObjects[i] = Instantiate(CardObject,Vector3.zero,Quaternion.Euler(0,0,0));
            //following as soon as i have a script for the cardobject
        }
    }
    public void SortHand()
    {
        for (int i = 0; i<6; i++)
        {
            if (HandObjects[i] != null)
            {
                StartCoroutine(HandObjects[i].GetComponent<CardScript>().GoTo(Handpositions[i]));
            }
        }
    }
    public void ClearHand()
    {
        for(int i = 0; i<6;i++)
        {
            if (HandObjects[i] != null)
            {
                Destroy(HandObjects[i]);
                HandObjects[i] = null;
            }
        }
    }
}
