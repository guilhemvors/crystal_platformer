using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ButtonWeaponBehaviour : MonoBehaviour {

	public Weapon weapon;
	public Text text;
	
	public void onSelectWeapon()
	{
		GameManager.instance.weaponManager.equip (weapon);
	}
}
