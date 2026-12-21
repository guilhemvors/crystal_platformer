using UnityEngine;
using System.Collections.Generic;

public class ViewManager : MonoBehaviour
{
	
	public List<GameObject> viewList = new List<GameObject> ();
	
	
	public enum ViewName
	{
		InGameView,
		StartView,
		LevelSelectionView,
		WeaponSelectionView
	}
	
	// Use this for initialization
	void Start () {

	}
	
	// Update is called once per frame
	void Update () {
		
	}
	
	public void setView(string name)
	{
		GameObject activeView = getView(name);
		activeView.SetActive(true);
		
		foreach(GameObject view in viewList)
		{
			if (activeView.name != view.name)
				view.SetActive(false);
		}
	}
	

	public void setView(ViewName name)
	{
		GameObject activeView = getView(name);
		activeView.SetActive(true);
		
		foreach(GameObject view in viewList)
		{
			if (activeView.name != view.name)
				view.SetActive(false);
		}
	}
	
	public GameObject getView(ViewName name)
	{
		foreach(GameObject view in viewList)
		{
			if (view.name == name.ToString())
			{
				return view;
			}
		}
		
		return null;
	}
	
	public GameObject getView(string name)
	{
		foreach(GameObject view in viewList)
		{
			if (view.name == name)
			{
				return view;
			}
		}
		
		return null;
	}
	
}
