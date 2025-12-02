using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class OOPManager : MonoBehaviour
{
    //Varibales
    public TextMeshProUGUI text;

    public List<Organism> organismlist;

    private int recordNum = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        organismlist = new List<Organism>();
        Organism first = new Organism("It is carbon based");
        Organism second = new Mammal("It is carbon based","It produces milk","It gives live birth");
        Organism third = new Feline("It is carbon based", "It produces milk", "It gives live birth", "It has claws", "It has whiskers");
        Organism fourth = new Tiger("It is carbon based", "It produces milk", "It gives live birth", "It has claws", "It has whiskers", "Has stipes");


        organismlist.Add(first);
        organismlist.Add(second);
        organismlist.Add(third);
        organismlist.Add(fourth);

        UpdateRecord();
    }

   public void UpdateRecord()
    {
        Organism current = organismlist[recordNum %  organismlist.Count];

        text.text = current.showRecord();

        recordNum++;
    }
}
