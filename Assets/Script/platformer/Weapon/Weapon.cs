using UnityEngine;
using System.Collections;

public class Weapon {

	public WeaponManager.Type type;
	public float damage;
	public float knockback;
	public WeaponManager.WeaponName name;

	protected float _recoveryTime;
	public float recoveryTime
	{
		get {return _recoveryTime;}
	}

	
	public Weapon(WeaponManager.WeaponName weaponName , float weaponDamage, float recoveryTime)
	{
		name = weaponName;
		_recoveryTime = recoveryTime;
		damage = weaponDamage;
	}
	
	public Weapon(WeaponManager.WeaponName weaponName , float weaponDamage, float weaponKnockback, float recoveryTime) :
		this (weaponName, weaponDamage, recoveryTime)
	{
		knockback = weaponKnockback;
	}
}
