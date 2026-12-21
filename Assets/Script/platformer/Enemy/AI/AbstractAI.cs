using UnityEngine;
using System.Collections;

public abstract class AbstractAI : AI {

	protected EnemyBehaviour _enemyBehaviour;
	protected GameObject _enemyGameObject;

	public abstract void update();


	public virtual void onTriggerEnter2D(Collider2D col)
	{
		// do nothing, to be implemented in subclasses
	}
	
	public virtual void onTriggerStay2D(Collider2D col)
	{
		// do nothing, to be implemented in subclasses
	}
	
	public virtual void onTriggerExit2D(Collider2D col)
	{
		// do nothing, to be implemented in subclasses
	}
}
