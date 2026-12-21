using UnityEngine;
using System.Collections;

public class RangeWeapon : Weapon {
	
	// Default number of bullet is 1
	public int numberOfBullet = 1;
	// Default dispersion (guns ... is 0)
	public float dispersion = 0;
	// represents the fact that bullets are not spawned at the exact same place when firing,
	// more bullet lateness means longer span of bullet, only really usefull for multiple bullet shooting
	// weapons (think of shotgun)
	public float bulletLateness =  0f;
	// correction to lateness, kind of a magic number
	public const float LATENESS_CORRECTION = -0.2f;

	public RangeWeapon(WeaponManager.WeaponName name, float damage, float knockback, float recoveryTime) : base(name, damage, knockback, recoveryTime)
	{
		type = WeaponManager.Type.Range;
	}
	
}
