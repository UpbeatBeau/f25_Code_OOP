using UnityEngine;

public class Tiger : Feline
{
    //Variable that are only in Tiger
    public string stripes;

    //Make the Tiger subclass of the Feline
    public Tiger(string carbon, string milk, string babies, string claws, string whiskers, string stripes) :
        base(carbon, milk, babies, claws, whiskers)
    {
        this.stripes = stripes;
        this.type = "Tiger";
    }

    //update the string using the previous showRecord()
    public override string showRecord()
    {
        return
            base.showRecord() + "Stripes: " + stripes + "\n";
    }
}
