using UnityEngine;
using System.Collections.Generic;

public class ParticleManager : MonoBehaviour {

	public GameObject parentContainer;
	public GameObject impactParticlePrefab;
	// List of active particle systems
	private List<ParticleSystem> _impactParticleSystemList = new List<ParticleSystem> ();


	public void createImpact(Vector2 normal, Vector2 position)
	{
		// compute angle accoding to normal and rotate system accordingly ( flip x if needed)
		
		float angle = Utils.signedAngle(Vector2.right, normal);
	
		Quaternion q = Quaternion.AngleAxis(angle, Vector3.forward);
		ParticleSystem ps = (Instantiate(impactParticlePrefab, new Vector3(position.x, position.y), q) as GameObject).GetComponent<ParticleSystem> ();
		ps.transform.parent = parentContainer.transform;
		_impactParticleSystemList.Add(ps);
	}

	public void Update () {

		for (int i = 0; i< _impactParticleSystemList.Count ; ++i)
		{	
			ParticleSystem ps = _impactParticleSystemList[i];
			if(!ps.IsAlive())
			{	
				Destroy(ps.gameObject);
				_impactParticleSystemList.Remove(ps);
			}
		}
	}
}
