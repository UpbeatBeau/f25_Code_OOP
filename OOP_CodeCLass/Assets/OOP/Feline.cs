using UnityEngine;

public class Feline : Mammal
{
    //Variables that are only in Feline
    public string claws;
    public string whiskers;

    //Make the feline class a subclass of the mammal
    public Feline(string carbon, string milk, string babies, string claws, string whiskers) :
        base (carbon, milk, babies)
    {
        this.claws = claws;
        this.whiskers = whiskers;
        this.type = "Feline";
    }

    //update the new info in our showrecord by adding to the previous function
    public override string showRecord()
    {
        return
            base.showRecord() + "Claws: " + claws + "\n" + "Whiskers: " + whiskers + "\n";
    }

}
