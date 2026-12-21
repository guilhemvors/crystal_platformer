using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class WeaponSelectionBehaviour : MonoBehaviour {

	public GameObject weaponButtonPrefab;
	public GameObject buttonCCWeaponContainerLayout;
	public GameObject buttonRangeWeaponContainerLayout;


	private List<WeaponManager.WeaponName> _weaponCCButtons = new List<WeaponManager.WeaponName> ();
	private List<WeaponManager.WeaponName> _weaponRangeButtons = new List<WeaponManager.WeaponName> ();
	
	public void OnEnable()
	{
		WeaponManager weaponManager = GameManager.instance.weaponManager;
		for (int i=0; i<weaponManager.ccWeapons.Count; ++i)
		{
			if (weaponManager.isUnlocked(weaponManager.ccWeapons[i].name) &&
			    !_weaponCCButtons.Contains(weaponManager.ccWeapons[i].name))
			{
				GameObject weaponButton = Instantiate(weaponButtonPrefab, Vector3.zero, Quaternion.identity) as GameObject;
				weaponButton.GetComponent<RectTransform> ().SetParent(buttonCCWeaponContainerLayout.transform, false);
			
				ButtonWeaponBehaviour buttonWeaponBehaviour = weaponButton.GetComponent<ButtonWeaponBehaviour> ();
				buttonWeaponBehaviour.weapon = weaponManager.ccWeapons[i];
				buttonWeaponBehaviour.text.text = buttonWeaponBehaviour.weapon.name.ToString();

				_weaponCCButtons.Add(weaponManager.ccWeapons[i].name);

				Button button = weaponButton.GetComponent<Button> ();
				button.onClick.RemoveAllListeners();
				//Add your new event
				button.onClick.AddListener(buttonWeaponBehaviour.onSelectWeapon);
			}
			
		}
		
		for (int i=0; i<weaponManager.rangeWeapons.Count; ++i)
		{
			if (weaponManager.isUnlocked(weaponManager.rangeWeapons[i].name) &&
			    !_weaponRangeButtons.Contains(weaponManager.rangeWeapons[i].name))
			{
				GameObject weaponButton = Instantiate(weaponButtonPrefab, Vector3.zero, Quaternion.identity) as GameObject;
				weaponButton.GetComponent<RectTransform> ().SetParent(buttonRangeWeaponContainerLayout.transform, false);
				
				ButtonWeaponBehaviour buttonWeaponBehaviour = weaponButton.GetComponent<ButtonWeaponBehaviour> ();
				buttonWeaponBehaviour.weapon = weaponManager.rangeWeapons[i];
				buttonWeaponBehaviour.text.text = buttonWeaponBehaviour.weapon.name.ToString();

				_weaponRangeButtons.Add(weaponManager.rangeWeapons[i].name);

				Button button = weaponButton.GetComponent<Button> ();
				button.onClick.RemoveAllListeners();
				//Add your new event
				button.onClick.AddListener(buttonWeaponBehaviour.onSelectWeapon);
			}
		}
	}
}
