using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
	public static DebugLevel DEBUG_LEVEL = DebugLevel.INFO;

	public PlayerBehaviour playerBehaviour;
	public InputManager inputManager;
	public ScoreBehaviour scoreBehaviour;
	public EnemyManager enemyManager;
	public LifeBehaviour lifeBehaviour;
	public BulletManager bulletManager;
	public LootManager lootManager;
	public WeaponManager weaponManager;
	public LevelManager levelManager;
	public GameCameraManager gameCameraManager;
	public ViewManager viewManager;
	public ParticleManager particleManager;
	
	private bool _pause;
	public bool pause
	{
		get
		{
			return _pause;
		}
	}
	
	public enum DebugLevel
	{
		ERROR,
		WARNING,
		DEBUG_UPDATE,
		DEBUG,
		INFO
	}
	
	public string PLAYER_LAYER;

	private GameManager()
	{
	}

	public void Start()
	{
		weaponManager.init();
		weaponManager.equipRange(weaponManager.rangeWeapons[2]);
		weaponManager.equipCC(weaponManager.ccWeapons[2]);
		//setView(ViewName.StartView);
		// debug
		levelManager.startLevel(levelManager.startingLevel);
		viewManager.setView(ViewManager.ViewName.InGameView);
	}

	
	public void lose()
	{
		lifeBehaviour.life = 5;
		scoreBehaviour.score = 0;
		levelManager.setPlayerToStartPosition();
	}
	
	public void pauseGame(bool pause)
	{
		_pause = pause;
		if (pause)
		{
			viewManager.setView(ViewManager.ViewName.StartView);
			Time.timeScale = 0;
		}
		else
		{
			viewManager.setView(ViewManager.ViewName.InGameView);
			Time.timeScale = 1;
		}
	}
}


