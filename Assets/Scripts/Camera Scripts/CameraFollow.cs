using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour {

	public float resetSpeed = 0.5f;
	public float cameraSpeed = 0.3f;

	public Bounds cameraBounds;

	private Transform target; //GameObject transform holding reference to the player.

	private float offsetZ;
	private Vector3 currentVelocity;

	private bool followsPlayer;

	void Awake() {
		BoxCollider2D myCol = GetComponent<BoxCollider2D> ();
		myCol.size = new Vector2 (Camera.main.aspect * 2f * Camera.main.orthographicSize, 15f);
		cameraBounds = myCol.bounds;
	}

	void Start () {
		// Try to assign the player gameobject to the transform target here.
		GameObject player = GameObject.FindGameObjectWithTag("Player");
		if (player != null) {
			target = player.transform;
			offsetZ = (transform.position - target.position).z;
			followsPlayer = true;
		} else {
			Debug.LogError("CameraFollow: Player object with tag 'Player' not found. Assign target in the Inspector.");
			followsPlayer = false;
		}
	}
	
	// Update is called once per frame
	void FixedUpdate () {
		if (followsPlayer) {
			Vector3 aheadTargetPos = target.position + Vector3.forward * offsetZ;

			if (aheadTargetPos.x >= transform.position.x) {
				Vector3 newCameraPosition = Vector3.SmoothDamp (transform.position, aheadTargetPos,
					ref currentVelocity, cameraSpeed);

				transform.position = new Vector3 (newCameraPosition.x, transform.position.y,
					newCameraPosition.z);

			}
		}
	}


} // class




































