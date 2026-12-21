using UnityEngine;
using System.Collections;

public class ChestBehaviour : MonoBehaviour {
	private bool _usable = false;
	private bool _open = false;

	public SpriteRenderer spriteRenderer;
	public LootManager.LootLevel lootLevel;
	public LootManager.ChestType chestType;
	public BoxCollider2D boxCollider;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		if (_usable && !_open && (Input.GetKey (KeyCode.Z) || Input.GetKey (KeyCode.UpArrow)))
		{
			Debug.Log (" Opening chest");
			open();
		}
	}
	
	
	public void open()
	{
		_open = true;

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
		boxCollider.size = new Vector2(sprite.texture.width, sprite.texture.height);
		boxCollider.offset = new Vector2(sprite.texture.width * 0.5f , - sprite.texture.height * 0.5f);
		
		//spriteRenderer.gameObject.transform.localPosition = new Vector3(sprite.texture.width * 0.5f , - sprite.texture.height * 0.5f , 0);

		float deb = gameObject.transform.position.x + (sprite.texture.width * 0.5f) / Constants.PIXELS_PER_UNIT;
		Debug.Log (deb);

		Vector3 lootPos = new Vector3(deb,
		                              gameObject.transform.position.y ,
									  0);

		GameManager.instance.lootManager.drop(lootLevel, lootPos);
	}


	public void close()
	{
		_open = false;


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
		boxCollider.size = new Vector2(sprite.texture.width, sprite.texture.height);
		boxCollider.offset = new Vector2(sprite.texture.width * 0.5f , - sprite.texture.height * 0.5f);

	}
	
	
	void OnTriggerEnter2D( Collider2D col )
	{
		_usable = true;
		Debug.Log (col.gameObject.name + " started trigger with chest ");
	}
	
	void OnTriggerExit2D( Collider2D col )
	{
		_usable = false;
		Debug.Log (col.gameObject.name + " ended trigger with chest ");
	}
}
