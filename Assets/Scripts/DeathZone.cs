using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour {

    public Transform respawnPoint; // We will assign a safe spot in the Editor

    void OnTriggerEnter2D(Collider2D target) {
        // Did the player hit the death zone?
        if (target.gameObject.tag == MyTags.PLAYER_TAG) {
            
            // 1. Hurt the player using your existing script
            target.gameObject.GetComponent<PlayerDamage>().DealDamage();

            // 2. Teleport them instantly back to the respawn point
            target.gameObject.transform.position = respawnPoint.position;
        }
    }
}