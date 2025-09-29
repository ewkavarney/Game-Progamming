using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class LevelController : MonoBehaviour
{
    public static LevelController main;

    [SerializeField] private TextMeshProUGUI shotsText;
    [SerializeField] private GameObject lvlWonText;
    [SerializeField] private TextMeshProUGUI lvlWonShots; // how many shots were taken
    [SerializeField] private GameObject lvlLost;
    [SerializeField] private int par;
    private int shots;
    [HideInInspector] public bool overPar;
    [HideInInspector] public bool lvlWon;

    // Audio reference
    public AudioClip goalClip;
    private AudioSource audioSource;

    // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/MonoBehaviour.Awake.html
    private void Awake()
    {
        main = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        countShots();
    }
    public void updateShot()
    {
        shots++;
        countShots();

        // Total shots across all levels
        int totalShots = PlayerPrefs.GetInt("TotalShots", 0);
        totalShots++;
        PlayerPrefs.SetInt("TotalShots", totalShots);
        PlayerPrefs.Save();

        // If shots > par, trigger Game Over
        if (shots >= par && !lvlWon)
        {
            overPar = true;
            StartCoroutine(WaitForShotCompletion()); // delay GameOver
        }
    }

    // Coroutine to wait for the shot before GameOver
    IEnumerator WaitForShotCompletion()
    {
        
        yield return new WaitForSeconds(2f);
        GameOver();
    }

    // Level complete
    public void levelWon()
    {
        lvlWon = true;

        audioSource.PlayOneShot(goalClip);

        // current level index from the scene name
        string sceneName = SceneManager.GetActiveScene().name;
        int currentLevel = 1;
        if (sceneName.StartsWith("Level"))
        {
            string num = sceneName.Substring(5);
            int.TryParse(num, out currentLevel);
        }

        // playerPrefs unlock the next level
        // levelAt is where its located in the Build Profiles level
        int levelAt = PlayerPrefs.GetInt("levelAt", 2); // default 2 keeps level 1 unlocked
        if (currentLevel + 1 > levelAt)
        {
            PlayerPrefs.SetInt("levelAt", currentLevel + 1);
            PlayerPrefs.Save();
        }

        // Set win text
        if (shots > 1)
            lvlWonShots.text = "You scored in " + shots + " shots";
        else
            lvlWonShots.text = "You scored in " + shots + " shot";

        lvlWonText.SetActive(true);
    }

    // Game Over
    public void GameOver()
    {
        lvlLost.SetActive(true);
    }

    // updates shot count
    private void countShots()
    {
        shotsText.text = shots + "/" + par;
    }

    // Update is called once per frame 
    void Update()
    {
    }
}