using UnityEngine;
using System.Collections;

public class PlatformBehaviour : MonoBehaviour {

	public Vector2 minPos;
	public Vector2 maxPos;
	public float velocity;
	public SpriteRenderer spriteRenderer;
	
	private float _travelCompletion;
	private Vector2 _segmentTravelled;
 
	// Use this for initialization
	void Start () {
		gameObject.transform.position = minPos;
		_travelCompletion = 0 ;
		_segmentTravelled = maxPos - minPos;
	}
	
	// Update is called once per frame
	void Update () {
	
		if (_travelCompletion >= 1)
		{
			_travelCompletion = 1;
			velocity = -velocity;
		}
		else if (_travelCompletion <= 0)
		{
			_travelCompletion = 0;
			velocity = -velocity;
		}

		_travelCompletion += Time.deltaTime * velocity;
		
		

		gameObject.transform.position = minPos + _segmentTravelled * _travelCompletion;
	}


//	public void OnTriggerEnter2D(Collider2D col)
//	{
//		Debug.Log (" Platform enter trigger " + col.gameObject.name);
//		
//		col.gameObject.transform.parent = gameObject.transform ; 
//		
//		
//	}
//	
//	public void OnTriggerEnd2D(Collider2D col)
//	{
//		if (col.gameObject.layer == LayerMask.NameToLayer("Loot"))
//		{
//			col.gameObject.transform.parent = LootManager.instance.parentContainer.transform;
//		}
//		
//	}

	/// <summary>
	/// Collision enter for non character controller object (potion and the like, which can also be in a "ghost" state
	/// when they are looted for example)
	/// </summary>
/*	public void OnCollisionEnter2D(Collision2D col)
	{
		Debug.Log (" Platform enter collision " + col.gameObject.name);
		Debug.Log (" normal " + col.contacts[0].normal);

		// rayCast this shit and see if normal is up and collision is done with a platform
		if (col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
		{
//			if (Utils.detectBottomCollisionWithPlatform(new Vector2(col.transform.position.x, col.transform.position.y), -Vector2.up, Constants.TILE_SIZE * 0.01f))
//			{
			if (col.contacts[0].normal == -Vector2.up)
			{
				col.gameObject.transform.parent = gameObject.transform; 
			}
		}
	}*/


/*	public void OnCollisionExit2D(Collision2D col)
	{
		if (col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
		{
			col.gameObject.transform.parent = GameManager.instance.enemyManager.parentContainer.transform;
		}
	}*/
	
	
	
	/// <summary>
	/// Collision enter for non character controller object (potion and the like, which can also be in a "ghost" state
	/// when they are looted for example)
	/// </summary>
	public void OnTriggerEnter2D(Collider2D col)
	{
		Debug.Log (" Platform enter trigger with " + col.gameObject.name);
		
		// rayCast this shit and see if normal is up and collision is done with a platform
		if (col.gameObject.layer == LayerMask.NameToLayer("Loot") || col.gameObject.layer == LayerMask.NameToLayer("GhostLoot"))
		{
			if (Utils.detectBottomCollisionWithPlatform(new Vector2(col.transform.position.x, col.transform.position.y), -Vector2.up, Constants.TILE_SIZE * 0.01f))
			{
				col.gameObject.transform.parent = gameObject.transform; 
			}
		}
		else if (col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
		{
			if (col.gameObject.GetComponent<EnemyBehaviour> ().isMoveableByPlatform)
			{
				if (Utils.detectBottomCollisionWithPlatform(new Vector2(col.transform.position.x, col.transform.position.y), -Vector2.up, Constants.TILE_SIZE * 0.01f))
				{
					col.gameObject.transform.parent = gameObject.transform; 
				}
			}
		}
	}
	
	
	public void OnTriggerExit2D(Collider2D col)
	{
		if (col.gameObject.layer == LayerMask.NameToLayer("Loot"))
		{
			col.gameObject.transform.parent = GameManager.instance.lootManager.parentContainer.transform;
		}
		else if (col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
		{
			col.gameObject.transform.parent = GameManager.instance.enemyManager.parentContainer.transform;
		}
	}
	
	
}
