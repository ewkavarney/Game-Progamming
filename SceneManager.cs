using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneControl : MonoBehaviour
{
    public void loadLevel(string level)
    {
        // load the scene based on "level"
        SceneManager.LoadSceneAsync(level, LoadSceneMode.Single);
    }
    
    public void nextLevel() //loads scene in the next build
    {
        //load the scene using the current level build + 1
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void retryLevel() //reloads the same scene
    {
        //reload active scene based on build index
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }
}
