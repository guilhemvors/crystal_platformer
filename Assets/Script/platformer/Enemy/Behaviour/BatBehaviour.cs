using UnityEngine;
using System.Collections;


public class BatBehaviour : EnemyBehaviour 
{
	public float speed;
	public AI ai;


	public void Start()
	{
		ai = new DefaultMovingAI(this, speed);
	}

	// Update is called once per frame
	public void Update () {
		ai.update();

//		transform.position += new Vector3(-speed * transform.localScale.x * Time.deltaTime, 0, 0);
	}

	
	public void OnTriggerEnter2D( Collider2D col )
	{
		ai.onTriggerEnter2D(col);
	}
	
	public void OnCollisionEnter2D( Collision2D col )
	{
		Debug.Log ("BAT RECEIVED COLLISION EVENT?");
	}
	
	public override void receiveHit(float damage, Vector2 normal, float force)
	{
		addLife(-damage);
	}
	

	

	public void OnDestroy () {
		//print("Script was destroyed");

	}
}
