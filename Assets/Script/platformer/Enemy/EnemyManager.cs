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
	
	public static Type getEnemyType(string type)
	{
		Type result = Type.BAT;
		switch (type)
		{
			case Constants.BAT_ENEMY:
				result = Type.BAT;
				break;
		case Constants.SLIME_ENEMY:
				result = Type.SLIME;
				break;
		}
		return result;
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
}
