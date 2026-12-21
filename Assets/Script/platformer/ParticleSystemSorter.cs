using UnityEngine;
using System.Collections;

public class ParticleSystemSorter : MonoBehaviour {

	public ParticleSystem ps;

	void Start ()
	{
		//Change Foreground to the layer you want it to display on 
		//You could prob. make a public variable for this
		ps.GetComponent<Renderer>().sortingLayerName = "Foreground";
	}

}
