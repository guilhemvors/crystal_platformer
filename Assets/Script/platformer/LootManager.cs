using UnityEngine;
using System.Collections;

public class LootManager : MonoBehaviour {
	
	public GameObject parentContainer;
	
	public enum LootLevel
	{
		basic,
		good,
		awesome
	}
	
	
	public enum ChestType
	{
		basic,
		gold
	}
	
	public GameObject potionPrefab;
	public GameObject weaponPrefab;

	// Use this for initialization
	void Start () {
		Random.seed = System.DateTime.Now.Millisecond * 31;
	}
	
	// Update is called once per frame
	void Update () {
	
	}
	
	public void drop(LootLevel lootLevel, Vector3 position)
	{
//		float random = Random.value;
//		Debug.Log (" Random :" + random);
//		if (random <= 0.01f)
//		{
//			if (GameManager.DEBUG_LEVEL <= GameManager.DebugLevel.DEBUG)
//				Debug.Log ("Drop occured: " + lootLevel.ToString());
//			
//			
//			GameObject potion = Instantiate(potionPrefab, position, Quaternion.identity) as GameObject;
//			potion.transform.parent = parentContainer.transform;
//			potion.layer = LayerMask.NameToLayer("Ghost");
//			potion.SetActive(true);
//		}
//		else if (random <= 1f)
//		{
//			GameObject weapon = Instantiate(weaponPrefab, position, Quaternion.identity) as GameObject;
//			weapon.transform.parent = parentContainer.transform;
//			weapon.layer = LayerMask.NameToLayer("Ghost");
//			weapon.SetActive(true);
//		}
		switch (lootLevel)
		{
		case LootLevel.basic:
			GameObject potion = Instantiate(potionPrefab, position, Quaternion.identity) as GameObject;
			potion.transform.parent = parentContainer.transform;
			potion.layer = LayerMask.NameToLayer("Ghost");
			potion.SetActive(true);
			break;
		case LootLevel.good:
			GameObject weapon = Instantiate(weaponPrefab, position, Quaternion.identity) as GameObject;
			weapon.transform.parent = parentContainer.transform;
			weapon.layer = LayerMask.NameToLayer("Ghost");
			weapon.SetActive(true);
			
			WeaponLootBehaviour wlb = weapon.GetComponent<WeaponLootBehaviour> ();
			wlb.weaponName = WeaponManager.WeaponName.Dagger;
			break;
		default:
			break;
		}
	}
	
	
	public static LootManager.LootLevel getLootLevel(string level)
	{
		LootLevel result = LootLevel.basic;
		switch (level)
		{
			case "basic":
				result = LootLevel.basic;
				break;
			case "good":
				result = LootLevel.good;
				break;
		}
		return result;
	}
}
