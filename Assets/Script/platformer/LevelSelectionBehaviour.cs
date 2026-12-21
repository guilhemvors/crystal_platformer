using UnityEngine;
using System.Collections;
using UnityEngine.UI;


public class LevelSelectionBehaviour : MonoBehaviour {
	
	public GameObject buttonContainerLayout
	;
	public GameObject levelButtonPrefab;

	
	// Use this for initialization
	void Start () {
		for (int i=0; i< GameManager.instance.levelManager.levels.Count; ++i)
		{
			// FIXME refactor this !!
//			float posX = i * 150 ;
			GameObject levelButton = Instantiate(levelButtonPrefab, Vector3.zero, Quaternion.identity) as GameObject;
			levelButton.GetComponent<RectTransform> ().SetParent(buttonContainerLayout.transform, false);
//			levelButton.GetComponent<RectTransform> ().position = new Vector3( 150 , i*50 , 1);
			
			ButtonLevelBehaviour buttonBehaviour = levelButton.GetComponent<ButtonLevelBehaviour> ();
			buttonBehaviour.level = i;
			buttonBehaviour.text.text = "Level " + i;
			
			Button button = levelButton.GetComponent<Button> ();
			button.onClick.RemoveAllListeners();
			//Add your new event
			button.onClick.AddListener(buttonBehaviour.onSelectWeapon);
		}
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
