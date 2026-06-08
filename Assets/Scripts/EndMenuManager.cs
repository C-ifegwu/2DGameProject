using UnityEngine;
using UnityEngine.SceneManagement; // Required for changing scenes

public class EndMenuManager : MonoBehaviour
{
        public void ReplayGame()
    {
        // Loads the main game scene.
        SceneManager.LoadScene("Startscene"); 
    }

    // This method will be linked to the Quit Button
    public void QuitGame()
    {
        Debug.Log("Game is quitting!"); 
        Application.Quit(); 
    }
}