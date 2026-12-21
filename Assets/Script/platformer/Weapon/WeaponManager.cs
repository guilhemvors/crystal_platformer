using UnityEngine;
using System.Collections.Generic;

public class WeaponManager : MonoBehaviour {

	public WeaponBehaviour weaponRangeBehaviour;
	public WeaponBehaviour weaponCCBehaviour;
	
	private RangeWeapon _rangeWeaponEquipped;
	private CloseCombatWeapon _ccWeaponEquipped;
	
	public List<RangeWeapon> rangeWeapons = new List<RangeWeapon> ();
	public List<CloseCombatWeapon> ccWeapons = new List<CloseCombatWeapon> ();
	

	private List<RangeWeapon> _unlockedRangeWeapons = new List<RangeWeapon> ();
	private List<CloseCombatWeapon> _unlockedCCWeapons = new List<CloseCombatWeapon> ();

	private float _recoveringTime;

	public enum Type
	{
		Range,
		CC
	}


	public enum WeaponName
	{
		Dagger,
		Sword,
		Katana,
		Gun,
		MachineGun,
		Shotgun
	}
	
	public BoxCollider2D closeCombatAttackBox;

	// Use this for initialization
	void Start () {

	}
	
	public void init()
	{
		ccWeapons.Clear();
		ccWeapons.Add (new CloseCombatWeapon(WeaponName.Dagger, 1f, 10f, 0.2f,0.2f,0.9f));
		ccWeapons.Add (new CloseCombatWeapon(WeaponName.Sword, 3f, 20f, 1f,0.1f,1f));
		ccWeapons.Add (new CloseCombatWeapon(WeaponName.Katana, 5f, 20f, 5f,0f,1f));
		
		rangeWeapons.Clear();
		rangeWeapons.Add(new RangeWeapon(WeaponName.MachineGun, 1f, 5f, 0.05f));
		rangeWeapons[0].dispersion = 2;
		rangeWeapons.Add(new RangeWeapon(WeaponName.Gun, 2f, 10f, 0.5f));
		rangeWeapons.Add(new RangeWeapon(WeaponName.Shotgun, 1f, 30f, 1f));
		rangeWeapons[2].dispersion = 10;
		rangeWeapons[2].numberOfBullet = 10;
		rangeWeapons[2].bulletLateness = 0.5f;

		unlockWeapon(rangeWeapons[0].name);
		unlockWeapon(rangeWeapons[1].name);
		unlockWeapon(rangeWeapons[2].name);
		unlockWeapon(ccWeapons[0].name);
	}
	
	// Update is called once per frame
	void Update () {
		
		// FIXME: check for start/end of attack frame (startHitTime and endHitTime)
		if (GameManager.instance.playerBehaviour.isAttackinCC)
		{
			closeCombatAttackBox.enabled = true;
		}
		else
		{
			closeCombatAttackBox.enabled = false;
		}
	}
	
	public bool isRangeRecovering()
	{
		return weaponRangeBehaviour.isRecovering();
	}
	
	public bool isCCRecovering()
	{
		return weaponCCBehaviour.isRecovering();
	}
	
	public void equipRange(RangeWeapon weapon)
	{
		_rangeWeaponEquipped = weapon;
		weaponRangeBehaviour.weapon = weapon;
	}
	
	public void equipCC(CloseCombatWeapon weapon)
	{
		_ccWeaponEquipped = weapon;
		weaponCCBehaviour.weapon = weapon;
	}
	
	public void equip(Weapon weapon)
	{
		// FIXME remove this SHIT
		switch (weapon.type)
		{
			case Type.Range:
				equipRange(weapon as RangeWeapon);
				break;
			case Type.CC:
				equipCC(weapon as CloseCombatWeapon);
				break;
		}
	}
	
	public void shoot(Vector2 position, Vector2 direction)
	{
		weaponRangeBehaviour.recoverActive = true;
		
		for (int i = 0; i < _rangeWeaponEquipped.numberOfBullet; ++i)
		{
			GameManager.instance.bulletManager.createBullet(position, direction, _rangeWeaponEquipped);
		}
	}
	
	public void attack()
	{
		weaponCCBehaviour.recoverActive = true;
	}

	public bool hasRangeWeaponEquipped()
	{
		return _rangeWeaponEquipped != null;
	}

	public bool hasCloseCombatWeaponEquipped()
	{
		return _ccWeaponEquipped != null;
	}


	public void unlockWeapon(WeaponName weaponName)
	{
		Weapon weapon = getWeapon(weaponName);

		if (!isUnlocked(weaponName))
		{
			// FIXME remove this SHIT
			switch (weapon.type)
			{
			case Type.Range:
					_unlockedRangeWeapons.Add(weapon as RangeWeapon);
				break;
			case Type.CC:
					_unlockedCCWeapons.Add(weapon as CloseCombatWeapon);
				break;
			}
		}
	}

	public bool isUnlocked(WeaponName weaponName)
	{
		for (int i=0; i<_unlockedCCWeapons.Count; ++i)
		{
			if (_unlockedCCWeapons[i].name == weaponName)
			{
				return true;
			}
		}
		for (int i=0; i<_unlockedRangeWeapons.Count; ++i)
		{
			if (_unlockedRangeWeapons[i].name == weaponName)
			{
				return true;
			}
		}
		return false;
	}

	public Weapon getWeapon(WeaponName name)
	{
		for (int i = 0; i<ccWeapons.Count; ++i)
		{
			if (ccWeapons[i].name == name)
			{
				return ccWeapons[i];
			}
		}
		for (int i = 0; i<rangeWeapons.Count; ++i)
		{
			if (rangeWeapons[i].name == name)
			{
				return rangeWeapons[i];
			}
		}

		return null;
	}
}
