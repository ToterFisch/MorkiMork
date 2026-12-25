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
[System.Serializable]
public class Card
{
    public string name;
    public Sprite image;
    public int strength;
    public int life;
    public string kind;
    public string effecttext;
    // These are the effects, i named them after when they are applyed
    public string onentry;
    public string onattack;
    public string always;
    public string ontrigger;

    public Card (string name, Sprite image, int strength, int life, string effecttext, string onentry, string onattack, string always, string ontrigger, string kind)
    {
        this.name = name;
        this.image = image;
        this.strength = strength;
        this.life = life;
        this.effecttext = effecttext;
        this.onentry = onentry;
        this.onattack = onattack;
        this.always = always;
        this.ontrigger = ontrigger;
        this.kind = kind;
    }
}


