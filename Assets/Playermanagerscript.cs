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
    public GameObject chosen;
    public List<Card> Deck = new List<Card>();
    public List<Card> Handcards = new List<Card>();                 //why the hell did i start naming my variables with capital letters
    public GameObject[] HandObjects = new GameObject[6];
    public Vector3[] Handpositions = new Vector3[6];
    public GameObject CardObject;
    public List<Card> CardsInPlay = new List<Card>();
    public GameObject[] ObjectsInPlay = new GameObject[3];
    public Vector3[] PositionsInPlay = new Vector3[3];
    //public Ray ray;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        WhatsThere();
    }
    public void WhatsThere()
    {
        /*copy pasted from https://gamedevbeginner.com/raycasts-in-unity-made-easy/    and modified   and fucking wrong because for 3d
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit;
        Debug.Log("functioniscalled");
        //until here*/
        Vector2 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousepos, Vector2.zero);
             
        if (hit)
        {

            Debug.Log("CardHit");
            if (chosen==null){
                chosen = hit.transform.gameObject;
                chosen.GetComponent<CardScript>().Inspect(true);
            }
            
            else if (hit.transform.gameObject != chosen)
            {
                Debug.Log("penis");
                chosen.GetComponent<CardScript>().Inspect(false);
                chosen = hit.transform.gameObject;
                chosen.GetComponent<CardScript>().Inspect(true);
            }   
        }
        else if (chosen != null)
        {
            chosen.GetComponent<CardScript>().Inspect(false);
            chosen = null;
        }
        
        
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
    public bool IsOnHand(GameObject obj)
    {
        for (int i = 0; i < 6; i++)
        {
            if (HandObjects[i] == obj)
            {
                return true;
            }
        }
        return false;
    }
    public int IsInPlay(GameObject obj)
    {
        for ( int i = 0; i<3; i++)
        {
            if (ObjectsInPlay[i] == obj)
            {
                return i;
            }
        }
        return -1;
    }
    
}
