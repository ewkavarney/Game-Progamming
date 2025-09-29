using UnityEngine;
using TMPro;

public class TotalShots : MonoBehaviour
{
    public TextMeshProUGUI totalShotsText;

    void Start()
    {

        int totalShots = PlayerPrefs.GetInt("TotalShots", 0); //reset to 0 w playerprefs
        totalShotsText.text = "Total Shots: " + totalShots.ToString(); //update text
    }
}
