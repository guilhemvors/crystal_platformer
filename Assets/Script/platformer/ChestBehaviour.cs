using UnityEngine;
using System.Collections;

public class ChestBehaviour : OpenableBehaviour {
	public SpriteRenderer spriteRenderer;
	public LootManager.LootLevel lootLevel;
	public LootManager.ChestType chestType;

	// Use this for initialization
	void Start () {
	
	}
	
	public override void open()
	{
		base.open();
		Debug.Log (" Opening chest");

		Sprite sprite = Resources.Load<Sprite>("chest_basic_open3_1");
		
		switch(chestType)
		{
			case LootManager.ChestType.basic:
			sprite = Resources.Load<Sprite>("chest_basic_open3_1");
			break;
			case LootManager.ChestType.gold:
			sprite = Resources.Load<Sprite>("chest_gold_open3_1");
			break;
		}

		spriteRenderer.sprite = sprite;
		
		//spriteRenderer.gameObject.transform.localPosition = new Vector3(sprite.texture.width * 0.5f , - sprite.texture.height * 0.5f , 0);

		float deb = gameObject.transform.position.x + (sprite.texture.width * 0.5f) / Constants.PIXELS_PER_UNIT;
		Debug.Log (deb);

		Vector3 lootPos = new Vector3(deb,
		                              gameObject.transform.position.y ,
									  0);

		GameManager.instance.lootManager.drop(lootLevel, lootPos);
	}


	public override void close()
	{
		base.close();


		Sprite sprite = Resources.Load<Sprite>("chest_basic_1");
		
		switch(chestType)
		{
		case LootManager.ChestType.basic:
			sprite = Resources.Load<Sprite>("chest_basic_1");
			break;
		case LootManager.ChestType.gold:
			sprite = Resources.Load<Sprite>("chest_gold_1");
			break;
		}

		spriteRenderer.sprite = sprite;

	}
}
