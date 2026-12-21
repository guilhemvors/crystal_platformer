using UnityEngine;
using System.Collections.Generic;
using System;

public class LevelManager : MonoBehaviour 
{
	public int startingLevel;
	public List<GameObject> levels;
	private Vector3 _startPosition;
	public Vector3 startPosition
	{
		get {return _startPosition;}
	}
	
	private List<TrapBehaviour> _traps = new List<TrapBehaviour> ();
	public List<TrapBehaviour> traps
	{
		get {return _traps;}
	}
	
	private List<PlatformBehaviour> _platforms = new List<PlatformBehaviour> ();
	public List<PlatformBehaviour> platforms
	{
		get {return _platforms;}
	}
	
	
	private List<ChestBehaviour> _chests = new List<ChestBehaviour> ();
	public List<ChestBehaviour> chest
	{
		get {return _chests;}
	}


	private List<EndBehaviour> _ends = new List<EndBehaviour> ();
	public List<EndBehaviour> ends 
	{
		get {return _ends;}
	}
	
	public void startLevel()
	{
		startLevel(startingLevel);
	}
	
	// put those init in level creation and not at initialization of runtime (perf gain)
	public void startLevel (int startingLvl) {
		startingLevel = startingLvl;

		resetLevel();
	
		
		//  Activate this level
		for(int i = 0; i<levels.Count; ++i)
		{
			if (i != startingLevel)
			{
				levels[i].SetActive(false);
			}
			else
			{
				levels[i].SetActive (true);
			}
		}

		Transform playerObjectLayer = levels[startingLevel].transform.Find(Constants.PLAYER_OBJECT_LAYER_NAME);
		foreach (Transform child in playerObjectLayer)
		{
			if (child.name == Constants.PLAYER_NAME)
			{
				// there should be only 1 player spawn
				_startPosition = child.position;
				setPlayerToStartPosition();
			}
			else if (child.name == Constants.END)
			{
				EndBehaviour end = child.gameObject.GetComponent<EndBehaviour> ();
				_ends.Add(end);
			}
		}


		
		
		// set enemy spawns
		Transform enemyObjectLayer = levels[startingLevel].transform.Find(Constants.ENEMY_OBJECT_LAYER_NAME);
		if (enemyObjectLayer)
		{
			foreach(Transform child in enemyObjectLayer)
			{
				if (child.name == Constants.ENEMY_SPAWN)
				{
					SpawnEnemyBehaviour spawnBehaviour = child.gameObject.GetComponent<SpawnEnemyBehaviour> ();
					GameManager.instance.enemyManager.enemySpawns.Add (spawnBehaviour);
				}
			}
			}
		
		// set traps
		Transform trapObjectLayer = levels[startingLevel].transform.Find(Constants.TRAP_OBJECT_LAYER_NAME);
		if (trapObjectLayer)
		{
			foreach(Transform child in trapObjectLayer)
			{
				if (child.name == Constants.TRAP)
				{
					SpikeTrapBehaviour trapBehaviour = child.gameObject.GetComponent<SpikeTrapBehaviour>();
					_traps.Add(trapBehaviour);
				}
			}
		}
		
		// set platforms
		Transform platformObjectLayer = levels[startingLevel].transform.Find(Constants.PLATFORM_OBJECT_LAYER_NAME);
		if (platformObjectLayer)
		{
			foreach(Transform child in platformObjectLayer)
			{
				if (child.name == Constants.PLATFORM)
				{
					PlatformBehaviour platformBehaviour = child.gameObject.GetComponent<PlatformBehaviour>();
					
					// Dynamically create tiled sprite for platform
	
					BoxCollider2D boxCollider =  child.gameObject.GetComponent<BoxCollider2D>();
					
					Texture2D texture = Resources.Load<Texture2D>("platformTile");
					texture.wrapMode = TextureWrapMode.Repeat;
	
					float platformSize = boxCollider.size.x * 100 / Constants.TILE_SIZE;
					
					platformBehaviour.spriteRenderer.sprite = Sprite.Create(texture, new Rect(0, 0, platformSize * Constants.TILE_SIZE, Constants.TILE_SIZE), Vector2.zero);
					platformBehaviour.spriteRenderer.gameObject.transform.localPosition = new Vector3(0, - Constants.TILE_SIZE * 0.01f, 0);
					
					_platforms.Add (platformBehaviour);
				}
			}
		}
		
		// set chests
		Transform chestObjectLayer = levels[startingLevel].transform.Find(Constants.TREASURE_OBJECT_LAYER_NAME);
		if (chestObjectLayer)
		{
			foreach(Transform child in chestObjectLayer)
			{
				if (child.name == Constants.CHEST)
				{
					ChestBehaviour chestBehaviour = child.gameObject.GetComponent<ChestBehaviour>();
					_chests.Add (chestBehaviour);
				}
			}
		}
		
		
		GameManager.instance.viewManager.setView(ViewManager.ViewName.InGameView);
	}


	public void resetLevel()
	{
		EnemyManager enemyManager = GameManager.instance.enemyManager;
		LootManager lootManager = GameManager.instance.lootManager;
		BulletManager bulletManager = GameManager.instance.bulletManager;


		GameManager.instance.playerBehaviour.resetPlayer();

		foreach (Transform child in enemyManager.parentContainer.transform)
		{
			Destroy (child.gameObject);
		}
		foreach (Transform child in lootManager.parentContainer.transform)
		{
			Destroy(child.gameObject);
		}
		foreach (Transform child in bulletManager.parentContainer.transform)
		{
			Destroy (child.gameObject);
		}

		for (int i = 0; i<_chests.Count; ++i)
		{
			_chests[i].close();
		}
		for (int i = 0; i<_ends.Count; ++i)
		{
			_ends[i].close();
		}


	}

	
	public void setPlayerToStartPosition()
	{
		GameManager.instance.playerBehaviour.player.transform.position = _startPosition;
		GameManager.instance.gameCameraManager.transform.position = _startPosition;
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
