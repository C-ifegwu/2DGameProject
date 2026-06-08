using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerDamage : MonoBehaviour {

    private Text lifeText;
    private int lifeScoreCount;

    private bool canDamage;

    private SpriteRenderer sr;
    private Rigidbody2D myBody;
    private PlayerMovement playerMovement;

    void Awake () {
        lifeText = GameObject.Find ("LifeText").GetComponent<Text> ();
        lifeScoreCount = 3;
        lifeText.text = "x" + lifeScoreCount;

        canDamage = true;

        sr = GetComponent<SpriteRenderer>();
        myBody = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    void Start() {
        Time.timeScale = 1f;
    }
    
    public void DealDamage() {
        if (canDamage) {
            
            lifeScoreCount--;

            if (lifeScoreCount >= 0) {
                lifeText.text = "x" + lifeScoreCount;
            }

            if (lifeScoreCount == 0) {
                Time.timeScale = 0f;
                StartCoroutine(RestartGame());
            }

            canDamage = false;

            StartCoroutine (WaitForDamage ());
        }
    }

    IEnumerator WaitForDamage() {
        playerMovement.enabled = false;

        float bounceDirection = transform.localScale.x > 0 ? 0f : 0f;
        myBody.linearVelocity = new Vector2(bounceDirection, 6f);

        for (int i = 0; i < 10; i++) {
            sr.color = new Color(1f, 1f, 1f, 0f); 
            yield return new WaitForSecondsRealtime(0.1f);
            sr.color = new Color(1f, 1f, 1f, 1f); 
            yield return new WaitForSecondsRealtime(0.1f);

            if (i == 1) {
                playerMovement.enabled = true;
            }
        }

        canDamage = true;
    }

    IEnumerator RestartGame() {
        yield return new WaitForSecondsRealtime(2f);
        SceneManager.LoadScene ("GameScene-ALU"); 
    }

    private void OnDisable() {
        if (gameObject.activeSelf == false) {
            Debug.LogError("THE ASSASSIN SCRIPT IS: \n" + System.Environment.StackTrace);
        }
    }

}