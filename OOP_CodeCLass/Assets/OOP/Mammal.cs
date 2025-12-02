using UnityEngine;

public class Mammal : Organism
{
    //variables that are ONLY MAMMALS
    public string milk;
    public string babies;


    //make the mammal a subclass of the Organism
    public Mammal(string carbon ,string milk, string babies) :
        base(carbon)
    {
        this.milk = milk;
        this.babies = babies;
        this.type = "Mammal";
    }

    //Override the function to show the new things in the classification
    public override string showRecord()
    {
        return
            base.showRecord() + "Milk: " + milk + "\n" + "Babies: " + babies + "\n";
    }
}
