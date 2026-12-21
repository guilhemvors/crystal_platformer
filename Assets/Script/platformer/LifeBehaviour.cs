using UnityEngine;
using System.Collections;
using TMPro;

public class LifeBehaviour : MonoBehaviour 
{
	public int maxLife;
	public float life;
	public TextMeshProUGUI lifeText;
	
	public float xOffset;
	public float yOffset;
	
	public Texture2D texture;
	public Material material;
	private Material _materialInstance = null;

	public void Awake()
	{
		// SetFloat on the serialized material would change the asset itself, which the Editor then saves.
		_materialInstance = new Material(material);
	}

	public void OnDestroy()
	{
		Destroy(_materialInstance);
	}

	public void add(float l)
	{
		life = Mathf.Min(life + l, maxLife);
		if (life < 0)
		{
			GameManager.instance.lose();
		}
	}
	
	
	public void OnGUI()
	{
		if(Event.current.type.Equals(EventType.Repaint))
		{ //Is the game being drawn?
			Rect box = new Rect(xOffset, yOffset, texture.width*2, texture.height*2);
			Graphics.DrawTexture(box, texture, _materialInstance);
		}
	}
	
	public void Update()
	{
		lifeText.text = "Life : " + life;
		
		_materialInstance.SetFloat("_Cutoff", 1-life/maxLife + 0.001f);
	}
}
