using UnityEngine;
using UnityEngine.SceneManagement; // Required for changing scenes

public class EndMenuManager : MonoBehaviour
{
        public void ReplayGame()
    {
        // Loads the main game scene.
        SceneManager.LoadScene("GameScene-ALU"); 
    }

    // This method will be linked to the Quit Button
    public void QuitGame()
    {
        Debug.Log("Game is quitting!"); // This prints in the console so you know it works in the editor
        Application.Quit(); 
    }
}