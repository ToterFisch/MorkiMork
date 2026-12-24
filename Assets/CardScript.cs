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
    public Card das;
    public TMP_Text lifeui;
    public TMP_Text strengthui;
    public TMP_Text nameui;
    public TMP_Text effectui;
    public SpriteRenderer image;
    public float speed;
    public GameObject trash;
    public Playermanagerscript player;
    public GameObject touching;
    public bool pickedup;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Playermanager").GetComponent<Playermanagerscript>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (pickedup)
        {
            Vector3 mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            this.transform.position = new Vector3(mousepos.x,mousepos.y,this.transform.position.z);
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
    
    public void Inspect(bool what)
    {
        Debug.Log("inspectingcalled");
        if (what)
        {
            Debug.Log("askingforhand");
            if (player.IsOnHand(this.gameObject))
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
            if (player.IsOnHand(this.gameObject))
            {
                InspectOnHand(false);                                        
            }
            else if (player.IsInPlay(this.gameObject) > -1)
            {
                InspectInPlay(false);
            }
        }
        
    }
    public void MouseClicked(bool what)
    {
        if (what)
        {
            if (player.IsOnHand(this.gameObject))
            {
                pickedup = true;
            }
        }
        else
        {
            if (player.IsOnHand(this.gameObject))
            {
                pickedup = false;
                player.SortHand();
            }
        }
    }
    public void InspectOnHand(bool what)
    {
        if (what)
        {
            Debug.Log("inspecting");
            StartCoroutine(GoTo(new Vector3(this.transform.position.x,this.transform.position.y+1,this.transform.position.z)));
            player.chosen = this.gameObject;
            
        }
        else
        {
            
            player.SortHand();
            player.chosen = null;
        }
    }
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
    public void UpdateUI()
    {
        lifeui.text = das.life.ToString();
        strengthui.text = das.strength.ToString();
        nameui.text = das.name;
        effectui.text = das.effecttext;
        image.sprite = das.image;
    }
    public IEnumerator GoTo(Vector3 where)
    {
        float timer = 0;
        if (player.chosen != this.gameObject){speed = 10;}
        else{speed=5;}
        Debug.Log("GoTo IsCalled");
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
        Debug.Log("outofwhile");
        yield break;
    }
}
