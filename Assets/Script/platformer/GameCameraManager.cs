using UnityEngine;



/**
 * To avoid the nausea effect, the camera moving should only be done when the user press keys because he is 
 * waiting to see the movement. Do not move the camera too much while the user doesn't press any keys
 */ 

public class GameCameraManager : MonoBehaviour
{
	public Transform target;
	public float smoothDampTime = 0.2f;
	[HideInInspector]
	public new Transform transform;
	public Vector3 cameraOffset;
	public bool useFixedUpdate = false;
	
	public float horizontalVelocityRatio = 0.5f;
	public float verticalUpVelocityRatio = 0.2f;
	public float verticalDownVelocityRatio = 0.4f;
	
	public float horizontalMaxVelocityRatio = 0.2f;
	
	
	private CharacterController2D _playerController;
	private Vector3 _smoothDampVelocity;
	private Vector3 _oldPosition;
	
	
	void Awake()
	{
		transform = gameObject.transform;
		_playerController = target.GetComponent<CharacterController2D>();
	}
	
	
	void LateUpdate()
	{
		if( !useFixedUpdate )
			updateCameraPosition();
	}
	
	
	void FixedUpdate()
	{
		if( useFixedUpdate )
			updateCameraPosition();
	}
	
	
	void updateCameraPosition()
	{
		if( _playerController == null )
		{
			transform.position = Vector3.SmoothDamp( transform.position, target.position - cameraOffset, ref _smoothDampVelocity, smoothDampTime );
			return;
		}
		
		Vector3 newCameraOffset;
		
		
		// If there is inputs use current velocity to offset camera position
		if (GameManager.instance.playerBehaviour.inputMove)
		{
			if (_playerController.velocity.y >= 0)
			{
				newCameraOffset = new Vector3(_playerController.velocity.x * horizontalVelocityRatio, _playerController.velocity.y * verticalUpVelocityRatio, 1f);
			}
			else
			{
				newCameraOffset = new Vector3(_playerController.velocity.x * horizontalVelocityRatio, _playerController.velocity.y * verticalDownVelocityRatio, 1f);
			}
		}
		// if the user doesn't press the moving keys set the camera offset to the max we can reach using our current velocity
		else
		{
			if (_playerController.velocity.y > 0 && _playerController.velocity.x > 0)
			{
				newCameraOffset = new Vector3(GameManager.instance.playerBehaviour.runSpeed * horizontalMaxVelocityRatio, _playerController.velocity.y * verticalUpVelocityRatio, 1f);
			}
			else if (_playerController.velocity.y > 0 && _playerController.velocity.x <= 0)
			{
				newCameraOffset = new Vector3(-GameManager.instance.playerBehaviour.runSpeed * horizontalMaxVelocityRatio, _playerController.velocity.y * verticalUpVelocityRatio, 1f);
			}
			else if (_playerController.velocity.y <= 0 && _playerController.velocity.x > 0)
			{
				newCameraOffset = new Vector3(GameManager.instance.playerBehaviour.runSpeed * horizontalMaxVelocityRatio, _playerController.velocity.y * verticalDownVelocityRatio, 1f);
			}
			else
			{
				newCameraOffset = new Vector3(-GameManager.instance.playerBehaviour.runSpeed * horizontalMaxVelocityRatio, _playerController.velocity.y * verticalDownVelocityRatio, 1f);
			}
		}
		
		// in case we are grounded do not compute the whole smooth damp effect and just go directly to the good position
		// avoid nausea...
		if (_playerController.isGrounded)
		{
			newCameraOffset = new Vector3(newCameraOffset.x, 0f, 1f);
		}
		
		if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG_UPDATE)
			Debug.Log (newCameraOffset.x);

		
		if( _playerController.velocity.x > 0 )
		{
			//transform.position = Vector3.SmoothDamp( transform.position, target.position - cameraOffset, ref _smoothDampVelocity, smoothDampTime );
			transform.position = Vector3.SmoothDamp( transform.position, target.position - cameraOffset + newCameraOffset, ref _smoothDampVelocity, smoothDampTime );
		}
		else
		{
			var leftOffset = cameraOffset;
			leftOffset.x *= -1;
			//transform.position = Vector3.SmoothDamp( transform.position, target.position - leftOffset, ref _smoothDampVelocity, smoothDampTime );
			transform.position = Vector3.SmoothDamp( transform.position, target.position - leftOffset + newCameraOffset, ref _smoothDampVelocity, smoothDampTime );
		}
	}
}


