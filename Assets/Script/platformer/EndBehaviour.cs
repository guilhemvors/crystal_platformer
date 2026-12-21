using UnityEngine;
using System.Collections;

public class EndBehaviour : MonoBehaviour {
	private bool _usable = false;
	private bool _open = false;


	public void Update()
	{
		if (_usable && !_open && (Input.GetKey (KeyCode.Z) || Input.GetKey (KeyCode.UpArrow)))
		{
			Debug.Log (" Opening Door");
			open();
		}
	}


	public void open()
	{
		_open = true;
		_usable = false;
		GameManager.instance.levelManager.startingLevel = (GameManager.instance.levelManager.startingLevel + 1) % GameManager.instance.levelManager.levels.Count;
		GameManager.instance.viewManager.setView(ViewManager.ViewName.WeaponSelectionView);
	}

	public void close()
	{
		_open = false;
	}


	public void OnTriggerEnter2D( Collider2D col )
	{
		_usable = true;
	}


	public void OnTriggerExit2D( Collider2D col )
	{
		_usable = false;
	}
}
