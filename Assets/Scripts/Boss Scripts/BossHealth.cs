using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // talk to UI elements!

public class BossHealth : MonoBehaviour {

    private Animator anim;
    
    public int health = 10; 
    private int maxHealth; // NEW: To remember the starting health
    
    private bool canDamage;
    private SpriteRenderer sr; 

    // NEW: A public slot to drag our UI Slider into
    public Slider healthBar; 

    void Awake () {
        anim = GetComponent<Animator> ();
        sr = GetComponent<SpriteRenderer>(); 
        canDamage = true;
        
        maxHealth = health; // Remember that we started at 10
    }

    void Start() {
        // NEW: Set up the health bar when the boss spawns
        if (healthBar != null) {
            healthBar.maxValue = maxHealth;
            healthBar.value = health;
        }
    }

    IEnumerator WaitForDamage() {
        yield return new WaitForSeconds (1f); 
        canDamage = true;
    }
    
    IEnumerator FlashRed() {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        sr.color = Color.white;
    }

    void OnTriggerEnter2D(Collider2D target) {
        if (canDamage) {
            if (target.tag == MyTags.BULLET_TAG) {
                health--;
                canDamage = false;

                // NEW: Update the visual health bar slider
                if (healthBar != null) {
                    healthBar.value = health;
                }

                StartCoroutine(FlashRed());

                if (health == 5) {
                    GetComponent<BossScript>().EnterPhase2();
                }

                if (health <= 0) {
                    GetComponent<BossScript>().DeactivateBossScript();
                    anim.Play("BossDead");
                    
                    // Hide the health bar when the boss dies
                    if (healthBar != null) {
                        healthBar.gameObject.SetActive(false); 
                    }
                    
                    GameManager.instance.LevelComplete();
                }

                StartCoroutine (WaitForDamage ());
            }
        }
    }

} // class