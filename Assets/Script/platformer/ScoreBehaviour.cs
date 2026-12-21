using UnityEngine;

public class ScoreBehaviour : MonoBehaviour
{
	public int score;
	public UnityEngine.UI.Text scoreText;
	
	
	public void add(int s)
	{
		score += s;
	}
	
	
	public void Update()
	{
		scoreText.text = "Score : " + score;
	}
	
}

