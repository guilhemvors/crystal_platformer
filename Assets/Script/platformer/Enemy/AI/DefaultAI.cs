using UnityEngine;
using System.Collections;

public class DefaultAI : AbstractAI {

	private float _aggroDistance;
	private RaycastHit2D _rayCastThisFrame;
	
	private Vector3 _lastPlayerPositionKnown;
	private PlayerBehaviour _playerBehaviour;
	
	private Vector3 _lastPosition;
	private Vector3 _currentPosition;

	private float MAX_VELOCITY = -5;
	
	private Vector2 _chasingDirection;
	public Vector2 chasingDirection
	{
		get {return _chasingDirection;}
	}
	
	
	public DefaultAI(EnemyBehaviour enemyBehaviour, float aggroDistance)
	{
		_enemyBehaviour = enemyBehaviour;
		_enemyGameObject = enemyBehaviour.gameObject;
		_aggroDistance = aggroDistance;
		_playerBehaviour = GameManager.instance.playerBehaviour;
		_lastPlayerPositionKnown = Vector3.zero;
	}
	
	
	public override void update()
	{
//		if (_falling)
//		{
//			//_enemyGameObject.transform.position = new Vector3(_enemyGameObject.transform.position.x, _enemyGameObject.transform.position.y + _yFallSpeed * Time.deltaTime, 0);
//			Rigidbody2D rig = _enemyGameObject.GetComponent<Rigidbody2D> ();
////			rig.velocity = new Vector3(rig.velocity.x, Mathf.Min(MAX_VELOCITY, rig.velocity.y + _yFallSpeed) , 0);
//			rig.velocity = new Vector3(rig.velocity.x, _enemyGameObject.transform.position.y + _yFallSpeed * Time.deltaTime, 0);
//		}
//		else
//		{
//			Rigidbody2D rig = _enemyGameObject.GetComponent<Rigidbody2D> ();
//			rig.velocity = Vector3.zero;
//			// do nothing
//		}
		
		float distance = Vector3.Distance(_playerBehaviour.gameObject.transform.position,
		                                  _enemyGameObject.transform.position);
		
		if (distance <= _aggroDistance)
		{
			_lastPosition = _currentPosition;
			_currentPosition = _enemyGameObject.transform.TransformPoint(_enemyGameObject.GetComponent<BoxCollider2D> ().offset);
			Vector3 playerPosition = _playerBehaviour.gameObject.transform.TransformPoint(_playerBehaviour.player.offset);
			Vector3 direction =  playerPosition - _currentPosition;
		
			_rayCastThisFrame = Physics2D.Raycast( _currentPosition, direction, 15, ((1 << LayerMask.NameToLayer("Player")) |
																			 (1 << LayerMask.NameToLayer("Ghost")) |
			                                                                 (1 << LayerMask.NameToLayer("Ground")) |
			                                                                 (1 << LayerMask.NameToLayer("Platform"))));
			
			Debug.DrawRay(_currentPosition, direction);
			
			// if the raycast hits the player, chase him
			if (_rayCastThisFrame.collider != null &&
				(_rayCastThisFrame.collider.gameObject.layer == LayerMask.NameToLayer("Player") ||
			 	_rayCastThisFrame.collider.gameObject.layer == LayerMask.NameToLayer("Ghost"))) // in case the ray hit a bullet of our weapon, keep chasing
			{
				_lastPlayerPositionKnown = _playerBehaviour.gameObject.transform.TransformPoint(_playerBehaviour.player.offset);

				chase();
			}
			else if (_lastPlayerPositionKnown != Vector3.zero && _currentPosition != _lastPosition && _currentPosition != _lastPlayerPositionKnown)
			{
				chase();
			}
			else
			{
				_chasingDirection = Vector2.zero;
			}
		}
		else if (_lastPlayerPositionKnown != Vector3.zero && _currentPosition != _lastPosition && _currentPosition != _lastPlayerPositionKnown)
		{
			chase();
		}
		else
		{
			_chasingDirection = Vector2.zero;
		}
	}
	
	private void chase()
	{
		if ((_currentPosition - _lastPlayerPositionKnown).x > 0)
		{
			_chasingDirection = -Vector2.right;
		}
		else
		{
			_chasingDirection = Vector2.right;
		}
	}
	
//	public override void onTriggerEnter2D(Collider2D col)
//	{
//		base.onTriggerEnter2D(col);
//		// ground case
//		if (col.gameObject.layer == LayerMask.NameToLayer("Ground"))
//		{
//			_falling = false;
//		}
//		// platform case
//		else if (col.gameObject.layer == LayerMask.NameToLayer("Platform"))
//		{
//			if (Utils.detectBottomCollisionWithPlatform(new Vector2(_enemyGameObject.transform.position.x, _enemyGameObject.transform.position.y), -Vector2.up, Constants.TILE_SIZE * 0.01f))
//			{
//				_falling = false;
//			}
//		}
//	}
//	
//	public override void onTriggerExit2D(Collider2D col)
//	{
//		if (col.gameObject.layer == LayerMask.NameToLayer("Ground") || col.gameObject.layer == LayerMask.NameToLayer("Platform"))
//		{
//			_falling = true;
//		}
//	}
}
