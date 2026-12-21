using UnityEngine;
using System.Collections;

public class WeaponLootBehaviour : LootBehaviour
{
	// how to initalize this?
	public WeaponManager.WeaponName weaponName;

	protected override void onTriggerEnter2D( Collider2D col )
	{
		if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
			Debug.Log ("WEAPON received collision enter event");
		
		
		if (col.gameObject.tag == Constants.PLAYER_NAME)
		{
			GameManager.instance.weaponManager.unlockWeapon(weaponName);
			Destroy(this.gameObject);
		}
	}
	
	
	protected override void onTriggerStay2D( Collider2D col )
	{
		if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
			Debug.Log ("WEAPON received collision stay event");
		
		
		if (col.gameObject.layer == LayerMask.NameToLayer("Player"))
		{
			GameManager.instance.weaponManager.unlockWeapon(weaponName);
			Destroy(this.gameObject);
		}
	}
}
