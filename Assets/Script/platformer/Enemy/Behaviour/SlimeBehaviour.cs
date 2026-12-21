using UnityEngine;
using System.Collections;
using System;

public class SlimeBehaviour : EnemyBehaviour 
{
	public float aggroDistance;
	public DefaultAI ai;

	public float groundDamping;
	public float inAirDamping;
	public float runSpeed;

	private CustomCharacterController2D _controller;
	private Animator _animator;
	private Vector3 _velocity;

	private float gravity = -25f;
	public float maxFallingVelocity = -2f;
	void Awake()
	{
		_animator = GetComponent<Animator>();
		_controller = GetComponent<CustomCharacterController2D>();
		
		
		// listen to some events for illustration purposes
		_controller.onTriggerEnterEvent += onTriggerEnter2D;
		_controller.onTriggerExitEvent += onTriggerExit2D;
	}

	public void Start()
	{
		ai = new DefaultAI(this, aggroDistance);
	}

	// Update is called once per frame
	public void Update () {
		_velocity = _controller.velocity;
	
		ai.update();
	
		// apply horizontal speed smoothing it
		var smoothedMovementFactor = _controller.isGrounded ? groundDamping : inAirDamping; // how fast do we change direction?
		_velocity.x = Mathf.Lerp( _velocity.x, ai.chasingDirection.x * runSpeed + _externalForces.x, Time.deltaTime * smoothedMovementFactor );
		
		if (_velocity.y <= 0 )
			_velocity.y = Math.Max (maxFallingVelocity, _velocity.y + gravity * Time.deltaTime);
		else
			_velocity.y += gravity * Time.deltaTime;
			
		_controller.move( _velocity * Time.deltaTime );
		
		if (_externalForces != Vector2.zero)
		{
			_externalForces = Vector2.zero;
		}
	}
	
	public override void receiveHit(float damage, Vector2 normal, float force)
	{
		addLife(damage);
		_externalForces += -normal * force;
	}


	public void onTriggerEnter2D(Collider2D col)
	{
		ai.onTriggerEnter2D (col);
	}
	
	public void onTriggerStay2D( Collider2D col )
	{
		ai.onTriggerStay2D (col);
	}
	
	public void onTriggerExit2D( Collider2D col )
	{
		ai.onTriggerExit2D (col);
	}
}
