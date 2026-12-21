using UnityEngine;
using System.Collections;

public class PotionLootBehaviour : LootBehaviour 
{

	protected override void onTriggerEnter2D( Collider2D col )
	{
		if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
			Debug.Log ("POTION received collision enter event");
		
		
		if (col.gameObject.tag == Constants.PLAYER_NAME)
		{
			GameManager.instance.lifeBehaviour.add(1);
			Destroy(this.gameObject);
		}
	}
	
	
	protected override void onTriggerStay2D( Collider2D col )
	{
		if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
			Debug.Log ("POTION received collision stay event");
		
		
		if (col.gameObject.tag == Constants.PLAYER_NAME)
		{
			GameManager.instance.lifeBehaviour.add(1);
			Destroy(this.gameObject);
		}
	}
}
