using UnityEngine;
using System.Collections.Generic;

public class BulletManager : MonoBehaviour {


	public GameObject bulletPrefab;	
	public GameObject parentContainer;
	private List<GameObject> bullets = new List<GameObject> ();
	
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}
	
	public GameObject createBullet(Vector2 position, Vector2 direction, RangeWeapon shootingWeapon)
	{
		GameObject bullet = Instantiate(bulletPrefab, new Vector3(position.x, position.y, 0), Quaternion.identity) as GameObject;
		BulletBehaviour bulletBehaviour = bullet.GetComponent<BulletBehaviour> ();
		bulletBehaviour.direction = direction;
		bulletBehaviour.shootingWeapon = shootingWeapon;
		
		bulletBehaviour.damageDealer.damage = shootingWeapon.damage;
		bulletBehaviour.damageDealer.knockback = shootingWeapon.knockback;
		
		bullet.transform.parent = parentContainer.transform;//GameManager.instance.playerBehaviour.gameObject.transform; //container.transform;
		bullet.SetActive(true);
		bullets.Add(bullet);
		
		return bullet;
	}
	
	public void destroy(GameObject enemy)
	{
		bullets.Remove(enemy);
	}
}
