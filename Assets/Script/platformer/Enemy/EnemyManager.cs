using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour 
{
	public GameObject parentContainer;
	public GameObject batPrefab;
	public GameObject slimePrefab;
	private List<GameObject> enemies = new List<GameObject> ();
	
	public enum Type
	{
		BAT,
		SLIME
	}
	
	// list of enemy spawn gameobjects
	private List<SpawnEnemyBehaviour> _enemySpawns = new List<SpawnEnemyBehaviour> ();
	public List<SpawnEnemyBehaviour> enemySpawns
	{
		get{return _enemySpawns;}
		set{_enemySpawns = value;}
	}

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		for (int i = 0; i<_enemySpawns.Count; ++i)
		{
			SpawnEnemyBehaviour spawn = _enemySpawns[i];
			spawnEnemy(spawn);
		}
	}
	
	
	public void spawnEnemy(SpawnEnemyBehaviour spawn)
	{
		if (spawn.numberEnemySpawned < spawn.max)
		{
			spawn.numberEnemySpawned ++;
			switch (spawn.type)
			{
			case Type.BAT:
				GameObject bat = Instantiate(batPrefab, spawn.transform.position, Quaternion.identity) as GameObject;
				bat.transform.parent = parentContainer.transform;
				bat.SetActive(true);
				bat.GetComponent<BatBehaviour> ().spawner = spawn;
				enemies.Add (bat);
				break;
			default: 
				GameObject slime = Instantiate(slimePrefab, spawn.transform.position, Quaternion.identity) as GameObject;
				slime.transform.parent = parentContainer.transform;
				slime.SetActive (true);
				slime.GetComponent<SlimeBehaviour> ().spawner = spawn;
				enemies.Add(slime);
				break;
			}
		}
	}
	
	
	public void destroy(EnemyBehaviour enemy)
	{
		enemy.spawner.numberEnemySpawned --;
		enemies.Remove(enemy.gameObject);
	}


	public void destroyAll()
	{
		// An enemy riding a platform is a child of that platform, not of parentContainer.
		foreach (GameObject enemy in enemies)
		{
			Destroy(enemy);
		}
		enemies.Clear();

		foreach (SpawnEnemyBehaviour spawn in _enemySpawns)
		{
			spawn.numberEnemySpawned = 0;
		}
	}
}
