using UnityEngine;
using System.Collections;

public class SpikeTrapBehaviour : TrapBehaviour {
	public const float SPIKE_TRAP_DAMAGE = 3;

	public void Awake()
	{
		
	}
	
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}



//	public void OnTriggerEnter2D(Collider2D other) {
//		Debug.Log("TRAP received trigger event: " + other.gameObject.name);
//		
//	}


//	void OnCollision2D(Collision2D col )
//	{
//		Debug.Log ("SPIKE TRAP received collision event");
//		
//		
//		if (col.gameObject.layer == LayerMask.NameToLayer("Player"))
//		{
//			GameManager.instance.playerBehaviour.receiveHit(col);
//		}
//		else if (col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
//		{
//			// FIXME  : do shite (refacto enemy (add life) and decrease enemy life by 1 ....)
//		}
//	}
}
