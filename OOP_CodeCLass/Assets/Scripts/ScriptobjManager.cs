using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScriptobjManager : MonoBehaviour
{
    //Variables
    public Galaxy galaxy;

    public TextMeshProUGUI nametxt;
    public TextMeshProUGUI desctxt;
    public TextMeshProUGUI health;
    public Image galaxyimage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateGalaxy();
    }
    //make a function that activates the next galaxy
    public void NextGalaxy()
    {
        galaxy = galaxy.nextgalaxy;
        UpdateGalaxy();
    }

    void Update()
    {
        health.text = "" + galaxy.health;
    }

    public void Hurt()
    {
        galaxy.health--;
    }
    //function to show going from one object to the next object
 public void UpdateGalaxy()
    {
        nametxt.text = galaxy.galaxyname;
        desctxt.text = galaxy.galaxytype;
        galaxyimage.sprite = galaxy.galaxypic;

    }
}
