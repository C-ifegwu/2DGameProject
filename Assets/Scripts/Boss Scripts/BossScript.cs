using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossScript : MonoBehaviour {

    public GameObject stone;
    public Transform attackInstantiate;

    private Animator anim;

    private string coroutine_Name = "StartAttack";

    // NEW: We moved the random timers into variables so we can change them mid-fight
    private float minAttackTime = 2f;
    private float maxAttackTime = 5f;

    void Awake() {
        anim = GetComponent<Animator> ();
    }

    void Start () {
        StartCoroutine (coroutine_Name);
    }

    void Attack() {
        GameObject obj = Instantiate (stone, attackInstantiate.position, Quaternion.identity);
        obj.GetComponent<Rigidbody2D> ().AddForce (new Vector2(Random.Range(-300f, -700f), 0f));
    }

    void BackToIdle() {
        anim.Play ("BossIdle");
    }

    public void DeactivateBossScript() {
        StopCoroutine (coroutine_Name);
        enabled = false;
    }

    // NEW: This gets called by BossHealth.cs when health reaches 5
    public void EnterPhase2() {
        Debug.Log("Boss has entered Phase 2!");
        
        // Make the boss attack much faster! (Every 0.5 to 2 seconds)
        minAttackTime = 0.5f;
        maxAttackTime = 2f;
    }

    IEnumerator StartAttack() {
        // We now use our variables instead of hard-coded numbers
        yield return new WaitForSeconds (Random.Range (minAttackTime, maxAttackTime));

        anim.Play ("BossAttack");
        StartCoroutine (coroutine_Name);
    }

} // class