using UnityEngine;
using UnityEngine.SceneManagement;

public class Events : MonoBehaviour
{
    // Called when Replay button is clicked
    public void ReplayGame()
    {
        // Reset time scale (was set to 0 on game over)
        Time.timeScale = 1;
        
        // Reset game over state
        PlayerManager.gameOver = false;
        
        // Reload the current scene
        SceneManager.LoadScene("SampleScene");
    }
    
    // This isnt quitting game
    // public void QuitGame()
    // {
    //     // Exit the application
    //     Application.Quit();
    // }

    //the following quits game
    public void QuitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }

}