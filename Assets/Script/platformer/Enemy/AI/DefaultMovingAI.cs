using UnityEngine;
using System.Collections;

public class DefaultMovingAI : AbstractAI {

	private float _speed;

	public DefaultMovingAI(EnemyBehaviour enemyBehaviour, float speed)
	{
		_enemyBehaviour = enemyBehaviour;
		_enemyGameObject = _enemyBehaviour.gameObject;
		_speed = speed;
	}

	public override void update()
	{
		_enemyGameObject.transform.position += new Vector3(-_speed * Mathf.Sign(_enemyGameObject.transform.localScale.x) * Time.deltaTime,
		                                                   0,
		                                                   0);
	}
	
	public override void onTriggerEnter2D(Collider2D col)
	{
		base.onTriggerEnter2D(col);
		
		if (col.gameObject.layer == LayerMask.NameToLayer("Ground") || 
		    col.gameObject.layer == LayerMask.NameToLayer("Platform") || 
		    col.gameObject.layer == LayerMask.NameToLayer("Enemy"))
		{
			//Debug.Log ("BAT contact with ground or platform or other bat");
			_enemyGameObject.transform.localScale = new Vector3(- _enemyGameObject.transform.localScale.x, _enemyGameObject.transform.localScale.y, _enemyGameObject.transform.localScale.z);
		}
	}
}
