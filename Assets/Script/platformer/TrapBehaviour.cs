using UnityEngine;
using System.Collections;


[RequireComponent(typeof(DamageDealer))]
public class TrapBehaviour : MonoBehaviour {

//	private float TRAP_KNOCKBACK = 5;
//	public BoxCollider2D trapCollider;
//	public float damage;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
	
	}


	public void OnTriggerEnter2D(Collider2D other) {
//		Debug.Log("TRAP received trigger event: " + other.gameObject.name);
		
		GameManager.instance.playerBehaviour.isInTrap = true;

//		Vector3 reflect3 = -GameManager.instance.playerBehaviour.velocity;
//		// if we are staying in the trap, set our velocity to -y
//		
//		Debug.Log (reflect3);
//		reflect3.Normalize();
//		
//		Vector2 reflect = new Vector2(reflect3.x, reflect3.y);
//
//		Debug.Log (reflect3);
//
//
//		if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
//		{
////			Debug.Log ("HIT NORMAL : " + hit.normal);
//			GameManager.instance.playerBehaviour.receiveHit(damage, reflect, TRAP_KNOCKBACK);
//		}
//		else if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
//		{
//			// FIXME  : do shite (refacto enemy (add life) and decrease enemy life by 1 ....)
//		}
	}
	
	public void OnTriggerStay2D(Collider2D other)
	{
		GameManager.instance.playerBehaviour.isInTrap = true;
		
//		Vector3 reflect3 = -GameManager.instance.playerBehaviour.velocity;
//		// if we are staying in the trap, set our velocity to -y
//		
//		reflect3.Normalize();
//		
//		Vector2 reflect = new Vector2(reflect3.x, reflect3.y);
//		
//		if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
//		{
//			//			Debug.Log ("HIT NORMAL : " + hit.normal);
//			GameManager.instance.playerBehaviour.receiveHit(damage, reflect, TRAP_KNOCKBACK);
//		}
//		else if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
//		{
//			// FIXME  : do shite (refacto enemy (add life) and decrease enemy life by 1 ....)
//		}
	}
	
	public void OnTriggerExit2D(Collider2D col)
	{
		GameManager.instance.playerBehaviour.isInTrap = false;
	}
	
	
//	void OnCollisionEnter2D(Collision2D other)
//	{
//		Debug.Log ("TRAP received collision event");
//		
//		
//		if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
//		{
//			GameManager.instance.playerBehaviour.receiveHit(other);
//		}
//		else if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
//		{
//			// FIXME  : do shite (refacto enemy (add life) and decrease enemy life by 1 ....)
//		}
//
//		Physics2D.IgnoreCollision(other.collider, this.GetComponent<BoxCollider2D> ());
//	}
}
