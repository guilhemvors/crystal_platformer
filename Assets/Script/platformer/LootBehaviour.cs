using UnityEngine;
using System.Collections;

public class LootBehaviour : MonoBehaviour {
	
	public float yFallSpeed;
	public float notPickableTime;
	public BoxCollider2D lootCollider;
	public Rigidbody2D rigidBody;

//	protected bool _moving = true;
	protected float _notPickableTimer;


	public void Start()
	{
		rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, yFallSpeed);
	}
	
	// Update is called once per frame
	public void Update () {
		if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG_UPDATE)
			Debug.Log ("velocity : " + GetComponent<Rigidbody2D>().linearVelocity.ToString() );
			


		_notPickableTimer += Time.deltaTime;

		if (_notPickableTimer >= notPickableTime)
			this.gameObject.layer = LayerMask.NameToLayer("Loot");


//		if (_moving)
//		{
//			//transform.position = new Vector3(transform.position.x, transform.position.y + yFallSpeed * Time.deltaTime, 0);
//			rigidBody.velocity = new Vector2(rigidBody.velocity.x, yFallSpeed);
//		}
//		else
//		{
//			// do nothing
//			rigidBody.velocity = new Vector2(rigidBody.velocity.x, 0);
//		}

	}


	public void OnTriggerEnter2D(Collider2D col)
	{
		//Debug.Log ("collision normal for lootable collision event " + col.contacts[0].normal);

		// ground case
		if (col.gameObject.layer == LayerMask.NameToLayer("Ground"))
		{
			rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, 0);
		}
		// platform case
		else
		{
			if (Utils.detectBottomCollisionWithPlatform(new Vector2(transform.position.x, transform.position.y), -Vector2.up, Constants.TILE_SIZE * 0.01f))
			{
				rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, 0);
			}
		}

		onTriggerEnter2D (col);
	}

	protected virtual void onTriggerEnter2D(Collider2D col)
	{
		// do nothing
	}

	public void OnTriggerStay2D( Collider2D col )
	{
		onTriggerStay2D (col);
	}

	protected virtual void onTriggerStay2D(Collider2D col)
	{
		// do nothing
	}
}
