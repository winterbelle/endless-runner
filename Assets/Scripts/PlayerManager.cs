using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static bool gameOver; // Static variable accessible from other scripts
    
    public GameObject gameOverPanel; // Reference to the Game Over UI panel

    void Start()
    {
        gameOver = false;
    }

    void Update()
    {
        // Check if game over state is triggered
        if (gameOver)
        {
            // Stop the game time
            Time.timeScale = 0;
            
            // Show the game over panel
            gameOverPanel.SetActive(true);
        }
    }
}