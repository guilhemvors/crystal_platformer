using UnityEngine;

public class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
	protected static T _instance;
	
	private static int _instanceCounter = 0;
	
	
	/**
        Returns the instance of this singleton.
    */
	public static T instance
	{
		get
		{
			if (_instance == null)
			{
				// NB: For performance optimization, we search for the component on a specific GameObject.
				// Other possibilities could be:
				//    - search for the component in the whole scene
				//    - automatically add the component to a game object on the scene if it is not found.
				// But for now those features are not welcome (not needed, and more prone to issues).
				
				foreach(GameObject obj in GameObject.FindGameObjectsWithTag(Constants.MANAGER))
				{
					_instance = obj.GetComponent<T>();
					if(_instance!=null)
					{
						break;
					}
				}
				
				if (_instance == null)
				{
					Debug.Log("An instance of " + typeof(T) + " is needed in the scene, but there is none.");
				}
			}
			return _instance;
		}
	}
	
	// NB: I tried to use a constructor instead of Awake, but it was called multiple times with no reason.
	// The Unity documentation explains that this is a "feature" of MonoBehaviour scripts : the constructor
	// will be called at unexpected times and should never be used. Awake should be used instead.
	public void Awake()
	{
		if (_instanceCounter > 0)
		{
			Debug.Log ("ERROR while creating instance " + typeof(T));
		}
		_instanceCounter++;
		onAwake();
	}
	
	// This method can be overriden in children classes, and will be called by Awake()
	public virtual void onAwake()
	{
	}
}