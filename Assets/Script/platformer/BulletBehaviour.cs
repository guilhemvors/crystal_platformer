using UnityEngine;
using System.Collections;


/// <summary>
/// Bullet behaviour. I fthe speed of the bullet is faster than 20, we should use instant collision instead of raycasting
/// from the last known position.
/// </summary>
public class BulletBehaviour : MonoBehaviour {

	public float speed;
	public Vector2 direction;
	public BoxCollider2D boxCollider;
	public Rigidbody2D rig2D;
	public int lifeTime;
	
	public RangeWeapon shootingWeapon;
	public DamageDealer damageDealer;
		
	private float _currentLifeTime;
	private Vector2 _directionSpeed;
	private Vector3 _previousCenterPos;

	// Use this for initialization
	void Start () {
		
		// get angle between forward and direction - position
		float angle = Utils.getAngleInDegreeRelativeToHorizontal(direction, new Vector2(transform.position.x, transform.position.y));
		// get variation due to weapon dispersion
		float perturbation = Random.Range (-shootingWeapon.dispersion, shootingWeapon.dispersion);
		// apply rotation to bullet according to direction plus perturbation
		gameObject.transform.rotation = Quaternion.AngleAxis(angle + perturbation, Vector3.forward);
		// compute bullet lateness
		float bulletLateness = Random.Range (RangeWeapon.LATENESS_CORRECTION, shootingWeapon.bulletLateness); // * Mathf.Sign(Mathf.Cos(Mathf.Deg2Rad * (angle+perturbation)));
		
		// compute direction of bullet
		_directionSpeed = new Vector2((direction.x - transform.position.x),
		                              (direction.y - transform.position.y));
		
		// adjust according to perturbation
		_directionSpeed = Quaternion.AngleAxis(perturbation, Vector3.forward) * _directionSpeed;
		_directionSpeed.Normalize();
		
		// translate bullet along direction according to lateness
		transform.Translate(_directionSpeed * bulletLateness, Space.World);
		
		// get real direction (speed included)
		_directionSpeed *= speed;
	}
	
	// Update is called once per frame
	void Update () {
	// do not use transform as the bullet could pass through walls
//		gameObject.transform.position = new Vector3 (transform.position.x + _directionSpeed.x ,
//		                                  transform.position.y + _directionSpeed.y ,
//		                                  0);
		rig2D.linearVelocity = new Vector3 (_directionSpeed.x , _directionSpeed.y , 0);                           
		
		_previousCenterPos = transform.TransformPoint(boxCollider.offset);
		
		_currentLifeTime += Time.deltaTime;
		
		if (_currentLifeTime >= lifeTime)
		{
			GameManager.instance.bulletManager.destroy(this.gameObject);
			Destroy(this.gameObject);
		}
	}
	
	
//	void OnCollisionEnter2D(Collision2D col) {
//		
//		if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
//			Debug.Log ("BULLET received " + col.gameObject.layer + " collision event");
//			
//		if (col.gameObject.layer == LayerMask.NameToLayer("Ground") ||
//			col.gameObject.layer == LayerMask.NameToLayer("Platform") || 
//		    col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
//		{
//			GameManager.instance.bulletManager.destroy(this.gameObject);
//			if (col.gameObject.layer != LayerMask.NameToLayer("Enemy"))
//				GameManager.instance.particleManager.createImpact(col.contacts[0].normal, col.contacts[0].point);
//			Destroy(this.gameObject);
//		}
//	}
	
	void OnTriggerEnter2D( Collider2D col )
	{
		if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
			Debug.Log ("BULLET received " + col.gameObject.layer + " event");
		
		if (col.gameObject.layer == LayerMask.NameToLayer("Ground") || 
		    col.gameObject.layer == LayerMask.NameToLayer("Platform") || 
		    col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
		{
			GameManager.instance.bulletManager.destroy(this.gameObject);
			Destroy(this.gameObject);
			if (col.gameObject.layer != LayerMask.NameToLayer("Enemy"))
			{
				Vector2 pos = new Vector2(_previousCenterPos.x, _previousCenterPos.y);
				RaycastHit2D hit = Physics2D.Raycast(pos, _directionSpeed);
				
//				Debug.DrawRay(pos, _directionSpeed, Color.red);
//				
//				Debug.Log ("Direction : " + _directionSpeed);
//				Debug.Log ("Position" +  pos);
//				Debug.Log ("HIT: " +hit.point);
				
				if (hit.collider != null)
				{
					GameManager.instance.particleManager.createImpact(hit.normal, hit.point);
				}
			}
			
		}

	}
	
	
	public void OnDestroy () {
		//Debug.Log("Bullet script was destroyed");
		
	}
}
