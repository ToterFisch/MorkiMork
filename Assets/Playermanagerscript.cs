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
    public int mana;
    public int life;
    public int actions;
    public int phase;
    public GameObject chosen;
    public List<Card> Deck = new List<Card>();
    public GameObject trash;
    public List<Card> intrash = new List<Card>();
    public GameObject dreck;
    public List<Card> Handcards = new List<Card>();                 //why the hell did i start naming my variables with capital letters
    public List<GameObject> HandObjects = new List<GameObject>();
    public Vector3[] Handpositions = new Vector3[6];
    public GameObject CardObject;
    public Card[] CardsInPlay = new Card[3]{null,null,null};
    public GameObject[] ObjectsInPlay = new GameObject[3];
    public GameObject[] PositionsInPlay = new GameObject[3];
    public GameObject[] ActionStones = new GameObject[3];
    public GameObject ManaStone;
    public GameObject ManaDisplay;
    public GameObject attacking;
    public GameObject defending;
    public bool drawing;
    public MichasNetzwerkScript netzwerk;
    public List<GameObject> haveattacked = new List<GameObject>();
    //public Ray ray;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        netzwerk = GameObject.Find("Netzwerkmagier").GetComponent<MichasNetzwerkScript>();
        drawing  = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (phase == 1 || phase == 2)
        {
            if (Handcards.Count < 6)
            {
                Draw();
            }
            //checking for mouse input
            if (Input.GetMouseButtonDown(0))
            {
                if (chosen != null)
                {
                    chosen.GetComponent<CardScript>().LeftClicked(true);
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                if (chosen!= null)
                {
                    chosen.GetComponent<CardScript>().LeftClicked(false);
                }
            }
            if (Input.GetMouseButtonDown(1))
            {
                if (chosen != null)
                {
                    chosen.GetComponent<CardScript>().RightClicked(true);
                }
            }
            else if (Input.GetMouseButtonUp(1))
            {
                if (chosen!= null)
                {
                    chosen.GetComponent<CardScript>().RightClicked(false);
                }
            }
            
        }
        
        //checking if hovering over something
        WhatsThere();
        CorrectActionStones();
        DisplayMana();
        
    }
    //Handles every possible fighting situation
    public void Fight()
    {
        CardScript attackscript = attacking.GetComponent<CardScript>();
        if (!DefendersThere())
        {
            netzwerk.HitEnemy(attackscript.das.strength);
        }
        else if(DefendersThere() && defending != null)
        {
            StartCoroutine(Fighting(attacking,defending));
            netzwerk.TwoCreaturesFighting(attacking,defending);
        }
    }
    //the real fighting betwee two creatures
    public IEnumerator Fighting(GameObject attacker, GameObject defender)
    {
        attacking = attacker;
        defending = defender;
        yield return new WaitForSeconds(0.5f);
        CardScript attackscript = attacker.GetComponent<CardScript>();
        CardScript defendscript = defender.GetComponent<CardScript>();
        if(attackscript.token == null && defendscript.token == null)
        {
            attackscript.token = Instantiate(attackscript.attacktoken,new Vector3(attacker.transform.position.x,attacker.transform.position.y,-3),attacker.transform.rotation);
            defendscript.token = Instantiate(defendscript.defendtoken,new Vector3(defender.transform.position.x,defender.transform.position.y,-3),defender.transform.rotation);  
        }
        attackscript.token.GetComponent<Animator>().SetInteger("stage",2);
        yield return new WaitForSeconds(0.2f);
        defendscript.token.GetComponent<Animator>().SetInteger("stage",2);
        yield return new WaitForSeconds(0.5f);
        defendscript.damagetaken += attackscript.das.strength;
        attacking = null;
        yield return new WaitForSeconds(0.2f);
        attackscript.damagetaken += defendscript.das.strength;
        defending = null;
    }
    
    public void MakeMana()
    {
        if(phase == 2)
        {
            mana++;
            actions--;
        }
    }
    //checks if there is a foe in combat to defend
    public bool DefendersThere()
    {
        for (int i = 0; i<3; i++)
        {
            if (IsInCombat(netzwerk.enemycards[i]))
            {
                return true;
            }
        }
        return false;
    }
    //checks if a specific creature is in combat
    public bool IsInCombat(GameObject what)
    {
        if(what != null){
        if (what.transform.CompareTag("Card"))
        {
            return what.GetComponent<CardScript>().tapped;
        }
        else
        {
            return false;
        }
        }
        else
        {
            return false;
        }
    }
    //to make the stones right
    public void CorrectActionStones()
    {
        foreach(GameObject stone in ActionStones)
        {
            stone.SetActive(false);
        }
        for (int i = 0; i < actions; i++)
        {
            ActionStones[i].SetActive(true);
        }
    }
    public void DisplayMana()
    {
        Vector3 firstpos = new Vector3(8.5f,1.2f,-1f);
        foreach (Transform stone in ManaDisplay.transform)
        {
            Destroy(stone.gameObject);
        }
        for (int i = 0; i < mana; i++)
        {
            GameObject newstone = Instantiate (ManaStone,firstpos,ManaDisplay.transform.rotation);
            newstone.transform.SetParent(ManaDisplay.transform);
            firstpos = new Vector3(firstpos.x,firstpos.y-0.6f,firstpos.z);
        }
    }
    //gets called at the start of the mainphase
    public void Upkeep()
    {
        UntapAllCreatures();
        //more is gonna follow eventually
    }
    public void UntapAllCreatures()
    {
        for (int i = 0; i < CardsInPlay.Length; i++)
        {
            if (ObjectsInPlay[i] != null)
            {
                ObjectsInPlay[i].GetComponent<CardScript>().Untap();
                netzwerk.UntappedCreature(i);
            }
            
        }
    }
    //casts a ray and sends the corresponding object that its hovered over
    //right now would break if its not a card the mouse is hovering over.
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

            if (hit.transform.CompareTag("Card"))
            {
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
            
        }
        else if (chosen != null)
        {
            if (chosen.transform.CompareTag("Card"))
            {
                chosen.GetComponent<CardScript>().Inspect(false);
                chosen = null;
            }
            
        }
        
        
    }
    //for drawing
    public void Draw()
    {
        
        if (Deck.Count > 0)
        {
            Debug.Log("drawing");
            GameObject newcard = Instantiate(CardObject,dreck.transform.position,dreck.transform.rotation);
            Debug.Log("CallingGoTo"+newcard.GetComponent<CardScript>());
            CardScript script =newcard.GetComponent<CardScript>();
            
            script.das = new Card(Deck[Deck.Count-1].name, Deck[Deck.Count-1].image, Deck[Deck.Count-1].strength, Deck[Deck.Count-1].life, Deck[Deck.Count-1].effecttext, Deck[Deck.Count-1].onentry, Deck[Deck.Count-1].onattack, Deck[Deck.Count-1].always, Deck[Deck.Count-1].ontrigger, Deck[Deck.Count-1].kind);
            Handcards.Add(script.das);
            Deck.Remove(Deck[Deck.Count-1]);
            HandObjects.Add(newcard);
           
            SortHand();
        }
        else
        {
            /*Debug.Log("shuffling");
            Deck = intrash;
            intrash.Clear();
            Shuffle();*/
        }
        
    }
    public void Shuffle()
    {
        Debug.Log("InShuffle");

        List<Card> mem = new List<Card>(Deck);
        Deck.Clear();
        int huhu = mem.Count;
        Debug.Log(huhu);
        Debug.Log(mem);
        for(int i = 0; i < huhu; i++)
        {
            
            int pos = Random.Range(0,mem.Count);
            Debug.Log("inforwithpos"+pos+mem[pos]);
            Deck.Add(mem[pos]);
            mem.Remove(mem[pos]);
        }
    }
    /*public IEnumerator WaitAfterDraw(GameObject card)             stupid idea why am i so stupid
    {
        while (card.transform.position != Handpositions[3])
        {
            Debug.Log("inwhile");
            yield return new WaitForEndOfFrame();
        }
        ClearHand();
        FillHand();         //now i ask myself, is this the best way to do this or should i make a function calling these functions
        SortHand();
        drawing = false;
    }*/
    //makes a CardObject for every card in hand
    public void FillHand()
    {
        for (int i = 0; i< Handcards.Count; i++)
        {
            HandObjects[i] = Instantiate(CardObject,Handpositions[i],Quaternion.Euler(0,0,0));
            CardScript script = HandObjects[i].GetComponent<CardScript>();
            script.das = Handcards[i];
        }
    }
    //sorts card objects on the card positions
    public void SortHand()
    {
        for (int i = 0; i<HandObjects.Count; i++)
        {
            if (HandObjects[i] != null)
            {
                
                //StopCoroutine(HandObjects[i].GetComponent<CardScript>().GoTo(new Vector3(HandObjects[i].transform.position.x,HandObjects[i].transform.position.y+1,HandObjects[i].transform.position.z)));
                StartCoroutine(HandObjects[i].GetComponent<CardScript>().GoTo(Handpositions[i]));
            }
        }
    }
    //deletes all card objects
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
    public int IsOnHand(GameObject obj)
    {
        for (int i = 0; i < 6; i++)
        {
            if (HandObjects[i] == obj)
            {
                return i;
            }
        }
        return -1;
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
    //since lists dont seem to have an equivalent to .IndexOf() 
    //i like just realized i dont even need this
    //okay how fucking stupid am i
    //its embarassing that i just didnt get how to use IndexOf() 
    public int IndexVonObject(GameObject what,List<GameObject> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (what == list[i])
            {
                return i;
            }
        }
        return -1;
    }

}
