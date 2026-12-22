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

		// Not in resetLevel(): the M key calls it alone, and the current level still needs these lists.
		_traps.Clear();
		_platforms.Clear();
		_chests.Clear();
		_ends.Clear();
		GameManager.instance.enemyManager.enemySpawns.Clear();
	
		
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
			// Dynamically create tiled sprite for platform
			Texture2D platformTileTexture = Resources.Load<Texture2D>("platformTile");
			Rect tileRectangle = new Rect(0, 0, Constants.TILE_SIZE, Constants.TILE_SIZE);
			// Tiled draw mode needs a Full Rect mesh.
			Sprite platformTileSprite = Sprite.Create(platformTileTexture, tileRectangle, Vector2.zero, Constants.PIXELS_PER_UNIT, 0, SpriteMeshType.FullRect);
			
			foreach(Transform child in platformObjectLayer)
			{
				if (child.name == Constants.PLATFORM)
				{
					PlatformBehaviour platformBehaviour = child.gameObject.GetComponent<PlatformBehaviour>();
					BoxCollider2D boxCollider =  child.gameObject.GetComponent<BoxCollider2D>();
					
					SpriteRenderer platformRenderer = platformBehaviour.spriteRenderer;
					platformRenderer.sprite = platformTileSprite;
					platformRenderer.drawMode = SpriteDrawMode.Tiled;
					platformRenderer.size = new Vector2(boxCollider.size.x, Constants.TILE_WORLD_SIZE);
					platformRenderer.transform.localPosition = new Vector3(0, -Constants.TILE_WORLD_SIZE, 0);
					// The tiled size is in local units, so the sprite must keep a scale of 1.
					platformRenderer.transform.localScale = Vector3.one;
					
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
		
		
		// The pause menu also starts levels, and leaves the game paused.
		GameManager.instance.pauseGame(false);
	}


	public void resetLevel()
	{
		EnemyManager enemyManager = GameManager.instance.enemyManager;
		LootManager lootManager = GameManager.instance.lootManager;
		BulletManager bulletManager = GameManager.instance.bulletManager;


		GameManager.instance.playerBehaviour.resetPlayer();

		enemyManager.destroyAll();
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
