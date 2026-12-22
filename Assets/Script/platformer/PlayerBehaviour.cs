using UnityEngine;
using System.Collections;
using System;

public class PlayerBehaviour : MonoBehaviour 
{
	// movement config
	public float gravity = -25f;
	public float maxFallingVelocity = -2f;
	public float runSpeed = 8f;
	public float groundDamping = 20f; // how fast do we change direction? higher means faster
	public float inAirDamping = 5f;
	public float jumpHeight = 3f;
	public BoxCollider2D player;
	public SpriteRenderer playerRenderer;
	
	[HideInInspector]
	private float normalizedHorizontalSpeed = 0;
	public float INVINCIBLE_TIME = 0.5f;
	private int INVICIBLE_FRAME_BLINK = 12;
	
	private AnimatorStateInfo _currentAnimatorStateInfo;
	public AnimatorStateInfo currentAnimatorStateInfo
	{
		get {return _currentAnimatorStateInfo;}
	}
	private CustomCharacterController2D _controller;
	private Animator _animator;
	private RaycastHit2D _lastControllerColliderHit;
	private Animator _fireAnimator;
	private SpriteRenderer _fireSpriteRenderer;
	private Vector3 _velocity;
	public Vector3 velocity
	{
		get{return _velocity;}
	}
	private float _invicibilityTimer;
	private int _invicibleFrame;
	
	public bool isInTrap;
	public GameObject parentContainer;
	public GameObject weaponRangeContainer;
	public CircleCollider2D bulletSpawnCollider;
	private bool _isCrouched;
	private bool _isAttackingCC;
	public bool isAttackinCC
	{
		get{return _isAttackingCC;}
	}
	private bool _isAttackingRange;
	/// <summary>
	/// represents the sign of the cosinus of the angle between horizontal and mouse position, relative to the player.
	/// If we are running right while shooting/ attacking and _flipDueToAttack is negative, we should flip the player so 
	/// that he is facing the attacking direction and not the running direction. Same goes for opposite
	/// </summary>
	private float _flipDueToAttack;
	private Vector3 _worldMousePosition;
	
	
	private bool _inputMove;
	public bool inputMove
	{
		get
		{
			return _inputMove;
		}
	}
	
	
	void Awake()
	{
		_fireAnimator = weaponRangeContainer.GetComponent<Animator> ();
		_fireSpriteRenderer = weaponRangeContainer.GetComponent<SpriteRenderer> ();
		_animator = GetComponent<Animator>();
		_controller = GetComponent<CustomCharacterController2D>();


		// listen to some events for illustration purposes
		_controller.onTriggerEnterEvent += onTriggerEnterEvent;
		_controller.onTriggerExitEvent += onTriggerExitEvent;
	}
	
	
	#region Event Listeners
	
	public void receiveHit(float damage, Vector2 normal, float force)
	{
		player.gameObject.layer = LayerMask.NameToLayer("Ghost"); // Ghost layer
		GameManager.instance.lifeBehaviour.add(-damage);
		_controller.velocity = new Vector3(force*normal.x, force*normal.y, 0);
	}

	
	void onTriggerEnterEvent( Collider2D col )
	{
		//Debug.Log( "onTriggerEnterEvent: " + col.gameObject.name );
	}
	
	
	void onTriggerExitEvent( Collider2D col )
	{
		//Debug.Log( "onTriggerExitEvent: " + col.gameObject.name );
	}
	
	#endregion
	
	
	void Update()
	{
		// grab our current _velocity to use as a base for all calculations
		_velocity = _controller.velocity;
		// grab our current animation state
		_currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);

	
		if (Input.GetMouseButton(0) &&
		    !GameManager.instance.weaponManager.isCCRecovering() && 
		    GameManager.instance.weaponManager.hasCloseCombatWeaponEquipped())
		{
			_animator.SetTrigger(AnimatorConstants.IS_ATTACKING_CC_TRIGGER);
			_worldMousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			GameManager.instance.weaponManager.attack();
		}

		
		if (Input.GetMouseButton(1) &&
		    !GameManager.instance.weaponManager.isRangeRecovering() &&
		    GameManager.instance.weaponManager.hasRangeWeaponEquipped())
		{
			_animator.SetTrigger(AnimatorConstants.IS_ATTACKING_RANGE_TRIGGER);
			_fireAnimator.SetTrigger(AnimatorConstants.IS_ATTACKING_RANGE_TRIGGER);
			_worldMousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			
			// bullet position and rotation
			Vector2 position = new Vector2(bulletSpawnCollider.transform.TransformPoint(bulletSpawnCollider.offset).x,
			                               bulletSpawnCollider.transform.TransformPoint(bulletSpawnCollider.offset).y);
			Vector2  direction = new Vector2(_worldMousePosition.x, _worldMousePosition.y);
			GameManager.instance.weaponManager.shoot(position, direction);

			// arm position and rotation
			Vector2 fireArmPosition = new Vector2(Math.Sign(gameObject.transform.localScale.x) * _fireSpriteRenderer.transform.position.x, _fireSpriteRenderer.transform.position.y)	;				
			Vector2 fireArmDirection = new Vector2(Math.Sign(gameObject.transform.localScale.x) * direction.x, direction.y);
			
			float angle = Utils.getAngleInDegreeRelativeToHorizontal(fireArmDirection, fireArmPosition);
			
			//Debug.Log (" position " + fireArmPosition + " direction " + fireArmDirection + " angle " + angle);
			
			_fireSpriteRenderer.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

		}
		
		
		if (_currentAnimatorStateInfo.IsName(AnimatorConstants.FIRE_STATE))
		{
			_flipDueToAttack = Mathf.Sign(Mathf.Cos(Utils.getAngleInRadRelativeToHorizontal(new Vector2(_worldMousePosition.x, _worldMousePosition.y),
			                                                                                new Vector2(transform.position.x, transform.position.y))));
			_isAttackingRange = true;
		}
		else if (_currentAnimatorStateInfo.IsName(AnimatorConstants.ATTACK_STATE))
		{
			_flipDueToAttack = Mathf.Sign(Mathf.Cos(Utils.getAngleInRadRelativeToHorizontal(new Vector2(_worldMousePosition.x, _worldMousePosition.y),
			                                                                                new Vector2(transform.position.x, transform.position.y))));
			_isAttackingCC = true;
		}
		else if (!_currentAnimatorStateInfo.IsName(AnimatorConstants.ATTACK_STATE) &&
		      !_currentAnimatorStateInfo.IsName(AnimatorConstants.FIRE_STATE))
		{
			_flipDueToAttack = 0;
			_isAttackingCC = false;
			_isAttackingRange = false;
		}
		
		// moving right
		if( Input.GetKey( KeyCode.D ) || Input.GetKey(KeyCode.RightArrow))
		{
			player.size = new Vector2(0.25f, 0.42f);
			player.offset = new Vector3(0, -0.02f);
			_controller.recalculateDistanceBetweenRays();
			_inputMove = true;
			_isCrouched = false;
			normalizedHorizontalSpeed = 1;
			
			if( transform.localScale.x < 0f )
				transform.localScale = new Vector3( -transform.localScale.x, transform.localScale.y, transform.localScale.z );
		}
		// moving left
		else if( Input.GetKey( KeyCode.Q )|| Input.GetKey(KeyCode.LeftArrow) )
		{
			player.size = new Vector2(0.25f, 0.42f);
			player.offset = new Vector3(0,-0.02f);
			_controller.recalculateDistanceBetweenRays();
			_inputMove = true;
			_isCrouched = false;
			normalizedHorizontalSpeed = -1;
			
			if( transform.localScale.x > 0f )
				transform.localScale = new Vector3( -transform.localScale.x, transform.localScale.y, transform.localScale.z );

		}
		// crouching
		else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
		{
			_inputMove = false;
			_isCrouched = true;
			player.size = new Vector2(0.15f, 0.32f);
			player.offset = new Vector2(0f, -0.08f);
			_controller.recalculateDistanceBetweenRays();
			normalizedHorizontalSpeed = 0;

		}
		// idle state	
		else
		{
			_inputMove = false;
			_isCrouched = false;
			normalizedHorizontalSpeed = 0;
			player.size = new Vector2(0.25f, 0.42f);
			player.offset = new Vector3(0, -0.02f);
			_controller.recalculateDistanceBetweenRays();

		}
		
		// Flip animation if we are attacking in the opposite direction we are facing
		if (_isAttackingCC || _isAttackingRange)
		{
			if (Mathf.Sign(_flipDueToAttack * transform.localScale.x) < 0)
			{
				transform.localScale = new Vector3( -transform.localScale.x, transform.localScale.y, transform.localScale.z );
				//_fireSpriteRenderer.transform.localScale = new Vector3( -_fireSpriteRenderer.transform.localScale.x, _fireSpriteRenderer.transform.localScale.y, _fireSpriteRenderer.transform.localScale.z);
			}
		}
		
		// jumping
		if(  _controller.canJump() && (Input.GetKeyDown( KeyCode.Space) || Input.GetKeyDown(KeyCode.Keypad0)) )
		{
			_controller.isJumping = true;
			_velocity.y = Mathf.Sqrt( 2f * jumpHeight * -gravity );
		}
		
		// reset player position
		if (Input.GetKey (KeyCode.R))
		{
			GameManager.instance.levelManager.setPlayerToStartPosition();
		}

		if (Input.GetKey (KeyCode.M))
		{
			GameManager.instance.levelManager.resetLevel();
			GameManager.instance.levelManager.setPlayerToStartPosition();
		}
		
		// set player invincible if needed
		if(_invicibilityTimer >= INVINCIBLE_TIME && player.gameObject.layer != LayerMask.NameToLayer("Player"))
		{
			playerRenderer.enabled = true;
			_invicibilityTimer = 0;
			player.gameObject.layer = LayerMask.NameToLayer("Player");
			_fireSpriteRenderer.enabled = true;
		}
		else if (player.gameObject.layer != LayerMask.NameToLayer("Player"))
		{
			_invicibleFrame ++;
			if (_invicibleFrame % INVICIBLE_FRAME_BLINK == 0)
			{
				playerRenderer.enabled = !playerRenderer.enabled;
				_fireSpriteRenderer.enabled = !_fireSpriteRenderer.enabled;
			}
			
			_invicibilityTimer += Time.deltaTime;
		}
		
		
		// apply horizontal speed smoothing it
		var smoothedMovementFactor = _controller.isGrounded ? groundDamping : inAirDamping; // how fast do we change direction?
		_velocity.x = Mathf.Lerp( _velocity.x, normalizedHorizontalSpeed * runSpeed, Time.deltaTime * smoothedMovementFactor );
		
		// apply gravity before moving
		if (_velocity.y <= 0 )
			_velocity.y = Math.Max (maxFallingVelocity, _velocity.y + gravity * Time.deltaTime);
		else
			_velocity.y += gravity * Time.deltaTime;
		
		// Do we need to pass the time.deltaTime?
		_animator.SetFloat(AnimatorConstants.X_VELOCITY, Math.Abs(_velocity.x));
		_animator.SetFloat(AnimatorConstants.Y_VELOCITY, _velocity.y);
		_animator.SetBool(AnimatorConstants.IS_GROUNDED, _controller.isGrounded);
		_animator.SetBool(AnimatorConstants.IS_CROUCHED, _isCrouched);
		
		_controller.move( _velocity * Time.deltaTime );
	}

	public void resetPlayer()
	{
		_controller.velocity = Vector3.zero;
		// A player riding a platform is a child of that platform, and would be switched off with the old level.
		leavePlatform();
	}

	public void leavePlatform()
	{
		transform.parent = parentContainer.transform;
	}
}
