using UnityEngine;

[CreateAssetMenu(fileName = "Galaxy", menuName = "Scriptable Objects/Galaxy")]
public class Galaxy : ScriptableObject
{
    //Varibales Facts about the Galaxy
    public string galaxyname = "Name the Galaxy";
    public string galaxytype = "Describe the Galaxy";

    public Sprite galaxypic;
    public int health = 3;

    public Galaxy nextgalaxy;

    void Update()
    {
        if(health <= 0)
        {
            galaxyname = "Dead Galaxy";
        }
    }
}
