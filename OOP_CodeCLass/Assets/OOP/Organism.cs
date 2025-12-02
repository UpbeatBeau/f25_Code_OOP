using UnityEngine;

public class Organism
{
    //Variables
    public string carbon;
    public string type;

    //Make the class
    public Organism(string carbon)
    {
        this.carbon = carbon;
        type = "Organism";
    }

    //Show the record of the class we made
    public virtual string showRecord()
    {
        return
            "Type: " + type + "\n" + "Carbon: " + carbon + "\n";
    }

}
