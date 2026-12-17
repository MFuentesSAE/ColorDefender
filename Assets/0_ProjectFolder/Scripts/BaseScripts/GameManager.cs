using DG.Tweening.Core.Easing;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public CharacterPlayer player;
    public Color red, blue;

    [SerializeField]
    private GameObjectPool enemyPool;
    public List<Transform> enemySpawnPoints;

    [SerializeField] 
    private TextMeshProUGUI textScore;
    public int score;

	[SerializeField, Range(5, 100)]
	private int scoreDifficultyThreshold = 10;

	[SerializeField]
    private List<Transform> availableSpawnPoints = new List<Transform>();
    private bool canSpawn = true;
    
    public Vector2 enemySpawnSecondsRange;
    public int spawnDecrementFactor = 4;
    private float spawnDecrementTime = 0.25f;

    [Space(20)]
    public Vector2 enemyMovementTimeRange;
    public float movementDecrementTime = 0.3f;
    
    [SerializeField]
    private float currentMovementTime;
    
    [SerializeField]
    private float enemySpawnTime, currentTime;
    private int spawnedEnemies;

    [SerializeField] 
    public SoundManager soundManagerBgm, soundManagerAmbience;

    public List<ShootButton> shootButtonList
    {
        get
        {
            if(_shootButtonList == null)
            {
				_shootButtonList = new List<ShootButton>();
			}

            return _shootButtonList;
        }

        set
        {
            _shootButtonList = value;
		}
	}

    private List<ShootButton> _shootButtonList;

    
    public event Action onGameOverEvent;
    //public List<IAssingSoundManager> ambienceRecievers;

    public static GameManager instance; 
    
    private const string MAIN_MENU = "Scene_MainMenu";
    private const string SCORE_PREFIX = "Score: ";
    private const string GAME_THEME = "GameTheme";


	private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    
    private void Start()
    {
        RefillSpawnPointList();
        enemySpawnTime = enemySpawnSecondsRange.y;
        currentMovementTime = enemyMovementTimeRange.y;
        textScore.text = SCORE_PREFIX + score.ToString();
        enemyPool = PoolManager.instance.poolEnemy;

        soundManagerBgm?.FadeSoundIn(GAME_THEME);
	}
    
    private void Update()
    {
        if (!canSpawn)
        {
            return;
        }
        
        currentTime += Time.deltaTime;
        if (currentTime >= enemySpawnTime)
        {
            SpawnEnemy();
            currentTime = 0;
        }
    }

    private void RefillSpawnPointList()
    {
        for (int i = 0; i < enemySpawnPoints.Count; i++)
        {
            availableSpawnPoints.Add(enemySpawnPoints[i]);
        }

    }

    private void DecrementSpawnRate()
    {
        if (spawnedEnemies % spawnDecrementFactor == 0)
        {
            enemySpawnTime -= spawnDecrementTime;
            enemySpawnTime = Mathf.Clamp(enemySpawnTime, enemySpawnSecondsRange.x, enemySpawnSecondsRange.y);

            currentMovementTime -= movementDecrementTime;
            currentMovementTime = Mathf.Clamp(currentMovementTime, enemyMovementTimeRange.x, enemyMovementTimeRange.y);
        }
    }

    public EColorType SetRandomColorToRenderer(Renderer renderer, string property)
    {
		EColorType colorType = (EColorType)Random.Range(0, System.Enum.GetValues(typeof(EColorType)).Length);
        Debug.Log("EnemyColor: " + colorType);
		Color color = GetColor(colorType);
		renderer.material?.SetColor(property, color);
        return colorType;
	}

    public Color GetColor(EColorType colorType)
    {
        switch (colorType)
        {
            case EColorType.Red:
                return red;
            
            case EColorType.Blue:
                return blue;
        }
        
        return Color.white;
    }

	public void SetShootButtonFeedbacks(ShootButton button)
    {
        for(int i = 0; i < shootButtonList.Count; i++)
        {
			bool toggle = shootButtonList[i] == button;
            shootButtonList[i].ToggleButtonFeedback(toggle);

		}
    }

    public void SpawnEnemy()
    {
        if (availableSpawnPoints.Count <= 0)
        {
            RefillSpawnPointList();
        }
        
        int randomIndex = Random.Range(0, availableSpawnPoints.Count);
        Transform spawnPoint = availableSpawnPoints[randomIndex];
        availableSpawnPoints.Remove(spawnPoint);


        GameObject enemyObject = enemyPool.GetGameObjectFromPool(spawnPoint.position, spawnPoint.rotation);
        CharacterEnemy enemy = enemyObject.GetComponent<CharacterEnemy>();//Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);

		if (enemy == null)
		{
            return;
		}

		enemy.Move(currentMovementTime);
        spawnedEnemies++;
        DecrementSpawnRate();
    }

    public void AddScore()
    {
        score += 1;
        textScore.text = SCORE_PREFIX + score.ToString();
    }

    public void EndGame()
    {
        canSpawn = false;
        onGameOverEvent?.Invoke();
        StartCoroutine(ReturnToMainMenu());
    }

    public bool OverDifficultyThreshold()
    {
        return score >= scoreDifficultyThreshold;
    }

    IEnumerator ReturnToMainMenu()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(MAIN_MENU);
    }
}
