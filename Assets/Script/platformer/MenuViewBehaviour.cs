using UnityEngine;
using System.Collections;

public class MenuViewBehaviour : MonoBehaviour {
	
	public UnityEngine.UI.Text startText;
	
	// Use this for initialization
	void Start () {
		GUI.Button(new Rect(0, 0, 50, 50), "Click Me");
	}
	
	// Update is called once per frame
	void Update () {
	
	}
	
	void OnMouseDown()
	{
		GameManager.instance.pauseGame (false);
		
		if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
			Debug.Log ("On mouse down on start menu bouton!");
	}
	
	void OnMouseUp()
	{
		if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
			Debug.Log ("On mouse up on start menu bouton!");
	}
}
