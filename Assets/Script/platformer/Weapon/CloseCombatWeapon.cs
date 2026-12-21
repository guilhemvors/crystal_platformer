using UnityEngine;
using System.Collections;

public class CloseCombatWeapon : Weapon {
	protected float _startHitTime;
	public float startHitTime
	{
		get {return _startHitTime;}
	}
	protected float _endHitTime;
	public float endHitTime
	{
		get {return _endHitTime;}
	}
	
	/// <summary>
	/// Initializes a new instance of the <see cref="CloseCombatWeapon"/> class.
	/// </summary>
	/// <param name="recoveryTime">Recovery time.</param>
	/// <param name="startHitTime">Start hit time, It represent the percentage of attack animation that have to be 
	/// completed before the weapon actually hit</param>
	/// <param name="endHitTime">End hit time, It represent the percentage of atttck animation that have to be 
	/// completed before the weapon stops hitting</param>
	public CloseCombatWeapon(WeaponManager.WeaponName name, float damage, float knockback, float recoveryTime, float startHitTime, float endHitTime) :
	 base(name, damage, knockback, recoveryTime)
	{
		type = WeaponManager.Type.CC;
		_startHitTime = startHitTime;
		_endHitTime = endHitTime;
	}
}
