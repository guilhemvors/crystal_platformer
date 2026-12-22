using UnityEngine;
using System.Collections;

public class EndBehaviour : OpenableBehaviour {

	public override void open()
	{
		base.open();
		Debug.Log (" Opening Door");
		GameManager.instance.levelManager.startingLevel = (GameManager.instance.levelManager.startingLevel + 1) % GameManager.instance.levelManager.levels.Count;
		GameManager.instance.viewManager.setView(ViewManager.ViewName.WeaponSelectionView);
	}
}
