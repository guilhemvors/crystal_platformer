using UnityEngine;
using System.Collections.Generic;

public class PropertyContainer : MonoBehaviour {

// we need a serializable type here so that we can create our custom properties
// directly from the object of the TiledMap.
// after serialized them, at runtime, convert them to a Dictionary
/// <summary>
/// DO NOT USE THIS, use the dictionary instead, this is just for serialization purpose
/// </summary>
	public List<string> privatePropsList = new List<string> ();
	
	/// <summary>
	/// Nice guy, use this one (custom property of tiled map object)
	/// </summary>
	public Dictionary<string, string> props = new Dictionary<string, string> ();
	



	// Use this for initialization
	public void Awake () {
		// put serialized fields into accessible fields (the dictionary)

	}
	
	public void init()
	{
		foreach(string prop in privatePropsList)
		{
			string[] keyValue = prop.Split(':');
			props.Add (keyValue[0], keyValue[1]);
		}
	}
}
