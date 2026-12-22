using UnityEngine;
using System.Collections;


[RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
public class EnemyBehaviour : MonoBehaviour {

	public SpawnEnemyBehaviour spawner;
	public bool isMoveableByPlatform;
	
	public float life;
	public LootManager.LootLevel lootLevel;
	
	protected Vector2 _externalForces;
	
	// Use this for initialization
	void Start () {
		_externalForces = Vector2.zero;
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public virtual void receiveHit(float damage, Vector2 normal, float force)
	{
		
	}

	public void addLife(float damage)
	{
		// Destroy() waits for the end of the frame, so other bullets can still hit a dead enemy.
		if (life < 0.0f)
		{
			return;
		}

		life -= damage;
		
		if (life < 0.0f)
		{
			kill();
		}
	}
	
	public void kill()
	{
		GameManager.instance.scoreBehaviour.add(1);
		GameManager.instance.enemyManager.destroy(this);
		GameManager.instance.lootManager.drop(lootLevel, this.transform.position);
		Destroy(gameObject);
	}
}
