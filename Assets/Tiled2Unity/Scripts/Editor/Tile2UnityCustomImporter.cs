using UnityEngine;
using System.Collections.Generic;
using System;
using System.Globalization;

[Tiled2Unity.CustomTiledImporter]
class Tile2UnityCustomImporter : Tiled2Unity.ICustomTiledImporter
{
	public void HandleCustomProperties(GameObject gameObject,
	                                   IDictionary<string, string> keyValuePairs)
	{
//		PropertyContainer propContainer = gameObject.AddComponent<PropertyContainer> ();
//		
//		foreach(KeyValuePair<string, string> pair in keyValuePairs)
//		{
//			propContainer.privatePropsList.Add(pair.Key + ":" + pair.Value);
//		}


		if (gameObject.name == Constants.ENEMY_SPAWN)
		{
			SpawnEnemyBehaviour spawnBehaviour = gameObject.AddComponent<SpawnEnemyBehaviour> ();
			spawnBehaviour.type = EnemyManager.getEnemyType(keyValuePairs[Constants.TYPE]);
			spawnBehaviour.max = Convert.ToInt32(keyValuePairs[Constants.MAX], CultureInfo.InvariantCulture);
		}
		else if (gameObject.name == Constants.TRAP)
		{
			if (keyValuePairs[Constants.TYPE] == Constants.SPIKE_TRAP)
			{

				// FIX ME !! 
				// need to be done before adding TrapBehaviour
				DamageDealer damageDealer = gameObject.AddComponent<DamageDealer> ();
				damageDealer.damage = 3;
				damageDealer.knockback = 3;
				damageDealer.damageTakerMask = (1 << LayerMask.NameToLayer("Player")) | (1 << LayerMask.NameToLayer("Enemy"));
				damageDealer.boxCollider = gameObject.GetComponent<BoxCollider2D> ();
				
				SpikeTrapBehaviour trapBehaviour = gameObject.AddComponent<SpikeTrapBehaviour>();
				gameObject.GetComponent<BoxCollider2D> ().isTrigger = true;
//				trapBehaviour.damage = SpikeTrapBehaviour.SPIKE_TRAP_DAMAGE;
			}
		}
		else if (gameObject.name == Constants.PLATFORM)
		{
			PlatformBehaviour platformBehaviour = gameObject.AddComponent<PlatformBehaviour>();
			gameObject.AddComponent<CharacterControllerCollider> ();
			
			// FIXME we need to set negative values because top left anchor of the level is at 0, 0 while in tiled it's 
			// bottom left
			Vector2 minPos = new Vector2(System.Convert.ToInt32 (keyValuePairs[Constants.MIN_TILE_X], CultureInfo.InvariantCulture) * Constants.TILE_SIZE,
			                             -System.Convert.ToInt32 (keyValuePairs[Constants.MIN_TILE_Y], CultureInfo.InvariantCulture) * Constants.TILE_SIZE);
			
			Vector2 maxPos = new Vector2(System.Convert.ToInt32 (keyValuePairs[Constants.MAX_TILE_X], CultureInfo.InvariantCulture) * Constants.TILE_SIZE,
			                             -System.Convert.ToInt32 (keyValuePairs[Constants.MAX_TILE_Y], CultureInfo.InvariantCulture) * Constants.TILE_SIZE);
			
			platformBehaviour.minPos = minPos/100;
			platformBehaviour.maxPos = maxPos/100;
			platformBehaviour.velocity = System.Convert.ToSingle(keyValuePairs[Constants.VELOCITY], CultureInfo.InvariantCulture);
			
			// adding graphics to platform
			GameObject go = new GameObject();
			go.transform.parent = gameObject.transform;
			go.name = "platformSprite";
			// FIXME need to scale up because unity's point to pixel is 100
			// and exporting tiled map create maps 100 times too big so the map 
			// have a localScale of 0.01
//			go.transform.localScale = new Vector3(100, 100, 1);
			SpriteRenderer platformSpriteRenderer = go.AddComponent<SpriteRenderer> ();
			platformSpriteRenderer.sortingLayerName = Constants.GROUND;
			//BoxCollider2D boxCollider = platformBehaviour.GetComponent<BoxCollider2D> ();
			platformBehaviour.spriteRenderer = platformSpriteRenderer;
			
			// Note that this sprite is only to see roughtly where the platform are in the scene. The real
			// sprite creation is done at runtime (because we need to create a tiled sprite that is not saved anywhere)
			Sprite sprite = Resources.Load<Sprite>("platformTile");
			platformSpriteRenderer.sprite = sprite;
			//go.transform.localPosition = new Vector3(sprite.texture.width * 0.5f , - sprite.texture.height * 0.5f , 0);
			go.transform.localPosition = Vector3.zero;
		}
		else if (gameObject.name == Constants.CHEST)
		{
			ChestBehaviour chestBehaviour = gameObject.AddComponent<ChestBehaviour>();
			chestBehaviour.lootLevel =  LootManager.getLootLevel(keyValuePairs[Constants.LOOT_LEVEL]);
			
			GameObject go = new GameObject();
			go.transform.parent = gameObject.transform;
			go.name = "chestSprite";
//			go.transform.localScale = new Vector3(100, 100, 0);
//			go.transform.localPosition = new Vector3()
			
			SpriteRenderer chestSpriteRenderer = go.AddComponent<SpriteRenderer> ();
			chestSpriteRenderer.sortingLayerName = Constants.BACKGROUND;
			chestBehaviour.spriteRenderer = chestSpriteRenderer;
			BoxCollider2D boxCollider = chestBehaviour.GetComponent<BoxCollider2D> ();
			boxCollider.isTrigger = true;
			chestBehaviour.boxCollider = boxCollider;
			
			Sprite sprite = Resources.Load<Sprite>("chest_basic_1");
			if (keyValuePairs[Constants.TYPE] == LootManager.ChestType.basic.ToString())
			{
				sprite = Resources.Load<Sprite>("chest_basic_1");
				chestBehaviour.chestType = LootManager.ChestType.basic;
			}
			else if (keyValuePairs[Constants.TYPE] == LootManager.ChestType.gold.ToString())
			{
				sprite = Resources.Load<Sprite>("chest_gold_1");
				chestBehaviour.chestType = LootManager.ChestType.gold;
			}
			
			boxCollider.size = new Vector2(sprite.texture.width * 0.01f, sprite.texture.height * 0.01f);
			boxCollider.offset = new Vector2(sprite.texture.width * 0.5f *0.01f , -sprite.texture.height * 0.5f * 0.01f);
			
			go.transform.localPosition = new Vector3(0 , - sprite.texture.height *0.01f , 0);
			chestSpriteRenderer.sprite = sprite;
		}
		else if (gameObject.name == Constants.END)
		{
			EndBehaviour endBehaviour = gameObject.AddComponent<EndBehaviour> ();
			BoxCollider2D boxCollider = endBehaviour.GetComponent<BoxCollider2D> ();
			boxCollider.isTrigger = true;
			
			Sprite sprite = Resources.Load<Sprite>("door0");
			
			GameObject go = new GameObject();
			go.transform.parent = gameObject.transform;
			go.name = "doorSprite";
//			go.transform.localScale = new Vector3(100, 100, 0);
			
			SpriteRenderer doorSpriteRenderer = go.AddComponent<SpriteRenderer> ();
			doorSpriteRenderer.sortingLayerName = Constants.GROUND;
			doorSpriteRenderer.sprite = sprite;
			boxCollider.size = new Vector2(sprite.texture.width*0.01f, sprite.texture.height*0.01f);
			boxCollider.offset = new Vector2(sprite.texture.width * 0.5f * 0.01f , - sprite.texture.height * 0.5f * 0.01f);
			
			go.transform.localPosition = new Vector3(0 , - sprite.texture.height * 0.01f , 0);
		}
		Debug.Log (gameObject.name);
	}
	
	public void CustomizePrefab(GameObject prefab)
	{
		Debug.Log("Customize prefab");
		


	}
}