using UnityEngine;
using System.Collections;

public class CharacterControllerCollider : MonoBehaviour {


	public void onStartCharacterCollision2D(Collider2D source, RaycastHit2D hit)
	{

		// change scale ???
		// see if there is no way to have a scale of 1 for the generated level...
		source.gameObject.transform.parent = hit.collider.gameObject.transform ; 


		Debug.Log (source.gameObject.name + " started colliding through raycast with " + hit.collider.gameObject.name);
	}



	public void onEndCharacterCollision2D(Collider2D source, RaycastHit2D hit)
	{
		if (source.gameObject.layer == LayerMask.NameToLayer("Player") ||
		    source.gameObject.layer == LayerMask.NameToLayer("Ghost"))
		{
			source.gameObject.transform.parent = GameManager.instance.playerBehaviour.parentContainer.transform;
		}
		else if(source.gameObject.layer == LayerMask.NameToLayer("Enemy"))
		{
			source.gameObject.transform.parent = GameManager.instance.enemyManager.parentContainer.transform;
		}


		Debug.Log (source.gameObject.name + " ended colliding through raycast with " + hit.collider.gameObject.name);
	}
}
