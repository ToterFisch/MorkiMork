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
public class CardScript : MonoBehaviour
{
    public int damagetaken;
    public Card das;
    public TMP_Text lifeui;
    public TMP_Text strengthui;
    public TMP_Text nameui;
    public TMP_Text effectui;
    public TMP_Text kindui;
    public SpriteRenderer image;
    public float speed;
    public GameObject trash;
    public Playermanagerscript player;
    public GameObject touching;
    public bool pickedup;
    public int playedto;
    public MichasNetzwerkScript netzwerk;
    public bool tapped;
    public GameObject token;
    public GameObject attacktoken;
    public GameObject defendtoken;
    //public Ray ray;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        netzwerk = GameObject.Find("Netzwerkmagier").GetComponent<MichasNetzwerkScript>();
        player = GameObject.Find("Playermanager").GetComponent<Playermanagerscript>();
        image = this.gameObject.GetComponent<SpriteRenderer>();
        playedto = -1;
        tapped = false;
    }

    // Update is called once per frame
    void Update()
    {
        //for dragging the card around
        if (pickedup)
        {
            Vector3 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            this.transform.position = new Vector3(mousepos.x,mousepos.y,this.transform.position.z);
        }
        UpdateUI();
        if (playedto > -1 && !pickedup)
        {
            this.transform.position = player.PositionsInPlay[playedto].transform.position;
        }
        if (token != null && player.attacking != this.gameObject && player.defending != this.gameObject)
        {
            Destroy(token);
            token = null;
        }
        
        if(das.life-damagetaken <= 0 && player.IsInPlay(this.gameObject)>-1)
        {
            Debug.Log("doesthiswork");
            CreatureDie();
        }
        else if(das.life-damagetaken <= 0 && netzwerk.IsEnemyCreature(this.gameObject) > -1)
        {
            StartCoroutine(GoTo(new Vector3(0,7,0)));
            this.transform.rotation = Quaternion.Euler(0,0,0);
            netzwerk.enemycards[netzwerk.IsEnemyCreature(this.gameObject)] = null;
        }
    }



    /*public void OnMouseOver()
    {
        if (player.IsOnHand(this.gameObject))
        {
            InspectOnHand(true);                                        cant do this because of overlapping --> gonna use ray system
        }
        else if (player.IsInPlay(this.gameObject) > -1)
        {
            
        }                                                                  but i can still use some of this code
    }*/



    //called when the mouse enters or leaves the object
    public void Inspect(bool what)
    {
        Debug.Log("inspectingcalled");
        if (what)
        {
            Debug.Log("askingforhand");
            if (player.IsOnHand(this.gameObject)>-1 && this.transform.position == player.Handpositions[player.IsOnHand(this.gameObject)])
            {
                Debug.Log("IsonHand");
                InspectOnHand(true);                                        
            }
            else if (player.IsInPlay(this.gameObject) > -1)
            {
                InspectInPlay(true);
            }
        }
        else
        {
            if (player.IsOnHand(this.gameObject)>-1)
            {
                InspectOnHand(false);                                        
            }
            else if (player.IsInPlay(this.gameObject) > -1)
            {
                InspectInPlay(false);
            }
        }
        
    }
    //called if the mouse is over this card and clicked or stops clicking
    public void LeftClicked(bool what)
    {
        if (what)
        {
            if (player.phase == 1)
            {
                if(player.IsInPlay(this.gameObject) > -1 || netzwerk.IsEnemyCreature(this.gameObject)>-1)
                {
                    SelectForCombat();
                }
            }
            else if (player.phase == 2)
            {
                if (player.IsOnHand(this.gameObject)>-1)
                {
                    pickedup = true;
                }
                else if (player.IsInPlay(this.gameObject) > -1)
                {
                    TapCreatureForMana();
                }
            }
            
        }
        else
        {
            if (player.IsOnHand(this.gameObject)>-1)
            {
                if (playedto == -1)
                {
                    //the card returns to the hand
                    pickedup = false;
                    player.SortHand();
                }
                else
                {
                    //the creature is summoned
                    SummonCreature();
                }
                
            }
            
        }
    }
    //when the cards get rightclicked
    public void RightClicked(bool what)
    {
        
        if (what)
        {
            Debug.Log("RigthClicked");
            if (player.phase == 2)
            {
                if (player.IsOnHand(this.gameObject)>-1)
                {
                    //maybe make it big on screen here? (if yes then later)
                }
                else if (player.IsInPlay(this.gameObject) > -1)
                {
                    Debug.Log("sacrifice");
                    Sacrifice();
                }
            }
        }
    }
    //called when the card is selected in combat and in play to make it defender or attacker
    public void SelectForCombat()
    {
        if (tapped)
        {
            if (player.IsInPlay(this.gameObject)>-1 && player.attacking == null && !player.haveattacked.Contains(this.gameObject))
            {
                player.attacking = this.gameObject;
                token = Instantiate(attacktoken,new Vector3(this.transform.position.x,this.transform.position.y,-3),this.transform.rotation);
                player.haveattacked.Add(this.gameObject);
            }
            else if (netzwerk.IsEnemyCreature(this.gameObject)>-1 && player.defending == null)
            {
                player.defending = this.gameObject;
                token = Instantiate(defendtoken,new Vector3(this.transform.position.x,this.transform.position.y,-3),this.transform.rotation);
            }
            player.Fight();
        }
        
    }
    
    public void Sacrifice()
    {
        Debug.Log("SacrificeCalled");
        if (!tapped && player.IsInPlay(this.gameObject)>-1 && das.kind == "Creature")
        {
            Debug.Log("in1");
            int po = System.Array.IndexOf(player.ObjectsInPlay,this.gameObject);
            player.ObjectsInPlay[po] = null;
            player.CardsInPlay[po] = null;
            player.intrash.Add(das);
            Debug.Log("mana"+player.mana);
            player.mana += das.life+1;
            Debug.Log("newmana"+player.mana);
            playedto = -1;
            StartCoroutine(GoTo(player.trash.transform.position));
        }
        else if (tapped && player.IsInPlay(this.gameObject)>-1 && das.kind == "Creature")
        {
            Debug.Log("in2");
            int po = System.Array.IndexOf(player.ObjectsInPlay,this.gameObject);
            player.ObjectsInPlay[po] = null;
            player.CardsInPlay[po] = null;
            player.intrash.Add(das);
            player.mana += das.life;
            this.transform.rotation = Quaternion.Euler(0,0,0);
            playedto = -1;
            StartCoroutine(GoTo(player.trash.transform.position));
        }
        netzwerk.SynchronizeCreatures();
    }
    //gets called to tap a creature to create one mana (specified if i ever implement another reason to tap a creature)
    public void TapCreatureForMana()
    {
        if (!tapped && das.kind == "Creature")
        {
            tapped = true;
            player.mana ++;
            this.transform.rotation = Quaternion.Euler(0,0,-90);
            netzwerk.TappedCreature(player.IsInPlay(this.gameObject));
        }
    }
    //when this card is one from the enemy this function gets called via rpc 
    public void TapEnemyCreature()
    {
        tapped = true;
        this.transform.rotation = Quaternion.Euler(0,0,-90);
    }
    //to untap
    public void Untap()
    {
        if (tapped)
        {
            tapped = false;
            this.transform.rotation = Quaternion.Euler(0,0,0);
        }
    }
    //gets called t summon the card as creature
    public void SummonCreature()
    {
        pickedup = false;
        player.CardsInPlay[playedto] = das;
        player.ObjectsInPlay[playedto] = this.gameObject;
        player.Handcards.Remove(das);
        player.HandObjects.Remove(this.gameObject);
        this.transform.position = player.PositionsInPlay[playedto].transform.position;
        player.mana -= das.life;
        player.actions --;
        netzwerk.SynchronizeCreatures();
    }
    //if the card is inspected and on hand
    public void InspectOnHand(bool what)
    {
        if (what)
        {
            //Debug.Log("inspecting");
            StartCoroutine(GoTo(new Vector3(this.transform.position.x,this.transform.position.y+1,this.transform.position.z)));
            player.chosen = this.gameObject;
            
        }
        else
        {
            
            player.SortHand();
            player.chosen = null;
        }
    }
    //if the card is inspected and in play
    public void InspectInPlay(bool what)
    {
        if (what)
        {
            this.transform.localScale = new Vector3(1.1f,1.1f,1.1f);
            player.chosen = this.gameObject;
        }
        else
        {
            this.transform.localScale = new Vector3(1f,1f,1f);
            player.chosen = null;
        }
    }
    //updates the ui technically only necessary once
    public void UpdateUI()
    {
        lifeui.text = (das.life-damagetaken).ToString();
        Debug.Log(das.life.ToString()+damagetaken.ToString());
        strengthui.text = das.strength.ToString();
        nameui.text = das.name;
        effectui.text = das.effecttext;
        image.sprite = das.image;
        kindui.text = das.kind;
    }
    //moves the card to target position
    public IEnumerator GoTo(Vector3 where)
    {
        //Debug.Log("firstingoto");
        float timer = 0;
        
        
        
        Debug.Log("GoTo IsCalled"+where);
        while (transform.position != where)
        {
            this.transform.position = Vector3.MoveTowards(transform.position,where, Time.deltaTime *speed);
            yield return new WaitForEndOfFrame();
            if (timer < 2)
            {
                timer += Time.deltaTime;
            }
            else
            {
                yield break;
            }
        }
        //Debug.Log("outofwhile");
        yield break;
    }
    public void CreatureDie()
    {
        Debug.Log("creaturediecalled");
        if(das.life-damagetaken <= 0)
        {
            Debug.Log("doingstuff");
            player.ObjectsInPlay[System.Array.IndexOf(player.ObjectsInPlay,this.gameObject)]=null;
            player.CardsInPlay[System.Array.IndexOf(player.CardsInPlay,das)]=null;
            player.intrash.Add(das);
            playedto = -1;
            this.transform.rotation = Quaternion.Euler(0,0,0);
            StartCoroutine(GoTo(player.trash.transform.position));
        }
        else
        {
            Debug.Log("somethingdontwork");
        }
        Debug.Log("EndOfCreatureDie");
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("colliding");
        Collision(collision.gameObject,true);
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        Collision(collision.gameObject,false);
    }
    public void Collision (GameObject hit, bool what)
    {
        //Debug.Log("CollisionCalled");
        if (what)
        {
            if (hit.transform.CompareTag("Pos")&&pickedup && player.phase == 2)
            {
                //Debug.Log("GoingToIf");
                //Debug.Log((das.kind == "Creature").ToString() + (player.actions > 0).ToString() + (player.mana > das.life).ToString() + (player.ObjectsInPlay[System.Array.IndexOf(player.PositionsInPlay,hit)] == null).ToString());
                //remember where to summon creature
                if (das.kind == "Creature" && player.actions > 0 && player.mana >= das.life && player.ObjectsInPlay[System.Array.IndexOf(player.PositionsInPlay,hit)]==null)
                {
                    Debug.Log("InIf");
                    playedto = System.Array.IndexOf(player.PositionsInPlay,hit);
                }
            }
        }
        else
        {
            if (hit.transform.CompareTag("Pos")&&pickedup && player.phase == 2)
            {
                //remember where to summon creature
                if (das.kind == "Creature" && player.actions > 0 && player.mana >= das.life && player.ObjectsInPlay[System.Array.IndexOf(player.PositionsInPlay,hit)] == null)
                {
                    playedto = -1;
                }
            }
        }
        
    }
}
