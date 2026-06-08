using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Needed to load the End Menu

public class GameManager : MonoBehaviour {

    // This creates the "Singleton" so other scripts can access it easily
    public static GameManager instance;

    void Awake() {
        // Make sure there is only one GameManager
        if (instance == null) {
            instance = this;
        } else {
            Destroy(gameObject);
        }
    }

    // This function will be called when the boss dies
    public void LevelComplete() {
        Debug.Log("Level Complete! Loading End Menu...");
        StartCoroutine(LoadEndMenuRoutine());
    }

    IEnumerator LoadEndMenuRoutine() {
        // Wait 3 seconds so the player can watch the boss die before the screen changes
        yield return new WaitForSeconds(3f); 
        
        // Load your End Menu scene. 
        // NOTE: Make sure your End Menu scene is actually named "EndMenu" in your project!
        SceneManager.LoadScene("EndMenu"); 
    }
}