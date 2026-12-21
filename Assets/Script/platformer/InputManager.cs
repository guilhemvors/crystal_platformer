using UnityEngine;
using System.Collections;

public class InputManager : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		if (Input.GetKey (KeyCode.UpArrow)) {
			if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
				Debug.Log ("up arrow key is held up");
		}
		
		if (Input.GetKey (KeyCode.DownArrow)) {
			if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
				Debug.Log ("down arrow key is held down");
		}

		if (Input.GetKey (KeyCode.LeftArrow)) {
			if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
				Debug.Log  ("left arrow key is held down");
			
		}

		if (Input.GetKey (KeyCode.RightArrow)) {
			if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
				Debug.Log  ("right arrow key is held down");
		}
		
		if (Input.GetKey (KeyCode.Space)) {
			if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
				Debug.Log  ("space is held down");
		}
		
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
				Debug.Log ("Escape  key is held down");
			
			GameManager.instance.pauseGame(!GameManager.instance.pause);
		}
		
	}


}
