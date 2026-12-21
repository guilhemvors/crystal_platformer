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
			Graphics.DrawTexture(box, texture, material);
		}
	}
	
	public void Update()
	{
		lifeText.text = "Life : " + life;
		
		material.SetFloat("_Cutoff", 1-life/maxLife + 0.001f);
	}
}
