using UnityEngine;
using System.Collections;

public class WeaponBehaviour : MonoBehaviour {

	private Weapon _weapon;
	public Weapon weapon
	{
		get {return _weapon;}
		set {
			_weapon = value;
			if (damageDealer)
			{
				damageDealer.damage = value.damage;
				damageDealer.knockback = value.knockback;
			}
		}
	}
	private float _currentRecovery;
	public bool recoverActive = false;
	
	public DamageDealer damageDealer;
	
	// Use this for initialization
	void Start () {
		
	}
	
	public void Update()
	{
		if (recoverActive)
			_currentRecovery += Time.deltaTime;
		
		if (recoverActive && _currentRecovery >= weapon.recoveryTime)
		{
			recoverActive = false;
			_currentRecovery = 0;
		}
		
	}
	
	public bool isRecovering()
	{
		bool rValue = false;
		if ( recoverActive && _currentRecovery < weapon.recoveryTime)
		{
			rValue = true;	
		}
		return rValue;
	}
	
	void OnTriggerEnter2D(Collider2D col)
	{
		//Debug.Log("WEAPON received on trigger enter");
	}
	
	void OnCollisionEnter2D(Collision2D col)
	{
		Debug.Log("WEAPON received on collision enter");
	}
	
}
