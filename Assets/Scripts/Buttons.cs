using UnityEngine;
using TMPro;

public class Buttons : MonoBehaviour
{
    public TMP_Text buttonsName;
    public GameObject sword;

    public void ChangeName()
    {
        if (buttonsName.text == "Deactivate") 
        {
            buttonsName.text = "Activate";
            sword.SetActive(false);
        }
        else
        {
            buttonsName.text = "Deactivate";
            sword.SetActive(true);
        }
    }
}
