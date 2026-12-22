using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class OpenableBehaviour : MonoBehaviour
{
	private bool _open = false;
	private Collider2D _trigger = null;

	public void Awake()
	{
		_trigger = GetComponent<Collider2D>();
	}

	public void Update()
	{
		if (_open == false && (Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.UpArrow)) && isTouchedByPlayer())
		{
			open();
		}
	}

	public virtual void open()
	{
		_open = true;
	}

	public virtual void close()
	{
		_open = false;
	}

	// Any part of the player counts, weapon included: an exit event only says that one of them has left.
	private bool isTouchedByPlayer()
	{
		Rigidbody2D playerRigidbody = GameManager.instance.playerBehaviour.player.attachedRigidbody;
		return playerRigidbody.IsTouching(_trigger);
	}
}
