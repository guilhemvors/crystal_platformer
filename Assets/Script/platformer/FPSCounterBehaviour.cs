using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System;

public class FPSCounterBehaviour : MonoBehaviour {
	
	private float frameCount = 0f;
	private float dt = 0.0f;
	private float fps = 0.0f;
	private float updateRate = 4.0f;  // 4 updates per sec.

	public UnityEngine.UI.Text text;
	
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	

	
		frameCount++;
		dt += Time.deltaTime;
		if (dt > 1.0f/updateRate)
		{
			fps = frameCount / dt ;
			frameCount = 0;
			dt -= 1.0f/updateRate;
			
			text.text = Convert.ToString(fps);
		}
	}

}
