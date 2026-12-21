using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ButtonLevelBehaviour : MonoBehaviour {

	public int level;
	public Text text;
	
	
	public void onSelectWeapon()
	{
		GameManager.instance.levelManager.startingLevel = level;
		GameManager.instance.viewManager.setView(ViewManager.ViewName.WeaponSelectionView);
	}
	
}
