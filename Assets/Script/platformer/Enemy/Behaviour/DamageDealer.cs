using UnityEngine;
using System.Collections;


[RequireComponent(typeof(Collider2D))]
public class DamageDealer : MonoBehaviour 
{
	public float damage;
	public float knockback;
	public LayerMask damageTakerMask;
	public BoxCollider2D boxCollider;
	
	private Vector3 _previousCenterPos;
	
	public void Update()
	{
		_previousCenterPos = transform.TransformPoint(boxCollider.offset);
	}
	
	public void OnTriggerEnter2D(Collider2D col)
	{
		if (((1 << col.gameObject.layer) & damageTakerMask) > 0)
		{
			// maybe we could merge this two condition (maybe not, if player has anti-knockback stuff?)
			if (col.gameObject.layer == LayerMask.NameToLayer("Player"))
			{
				Vector3 reflect3 = -GameManager.instance.playerBehaviour.velocity;
				reflect3.Normalize();
				Vector2 reflect = new Vector2(reflect3.x, reflect3.y);
				GameManager.instance.playerBehaviour.receiveHit(damage, reflect, knockback);
			}
			else if (col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
			{
				CustomCharacterController2D ccc = col.gameObject.GetComponent<CustomCharacterController2D> ();
				// If the enemy should be affected by knock back
				if (ccc)
				{
					// OMG transform should be done from the gameobject's transform!!
					Vector3 direction = col.gameObject.transform.TransformPoint(ccc.boxCollider.offset) - _previousCenterPos;
					RaycastHit2D hit = Physics2D.Raycast(_previousCenterPos, direction);
					
//					Debug.DrawRay(_previousCenterPos, direction, Color.red);
//					
//					Debug.Log ("Position from where to draw the ray : " + _previousCenterPos);
//					Debug.Log ("ccc collider center in world pos : " + transform.TransformPoint(ccc.boxCollider.center) );
//					Debug.Log ("direction of ray cast : " + direction);
//					Debug.Log ("hit normal : " + hit.normal);
					
					col.gameObject.GetComponent<EnemyBehaviour> ().receiveHit(damage, hit.normal, knockback);
				}
				else
				{
					col.gameObject.GetComponent<EnemyBehaviour> ().addLife(damage);
				}
			}
		}
	}
	
	public void OnCollisionEnter2D(Collision2D col)
	{
		Debug.Log ("Damage dealer collided with " + col.contacts[0].collider.gameObject.name);
		
	}
}
