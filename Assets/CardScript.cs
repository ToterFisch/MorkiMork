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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        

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
        while (transform.position != where)
        {
            this.transform.position = Vector3.MoveTowards(transform.position,where, Time.deltaTime *speed);
            yield return new WaitForEndOfFrame();
        }
        
    }
}
