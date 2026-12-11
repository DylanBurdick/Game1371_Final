using UnityEngine;

/// <summary>
/// Tracks the score, spawns enemies at the spawn points, and ends the game
/// when the player wins (reaches winScore) or loses (dies).
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    [SerializeField] private int winScore = 50;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private float enemySpawnOffset = 1.5f;

    [SerializeField] private Transform[] spawnLocations;
    
    private int score = 0;
    private float spawnTimer = 0f;
    private bool isGameOver = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static GameManager GetInstance()
    {
        return instance;
    }

    void Start()
    {
        // TODO: Fill spawnLocations with every spawn point in the scene.
        //foreach (GameObject spawnPoint in )
        //       Hint: Finding objects by their tag gives you GameObjects, but spawnLocations holds Transforms.
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }

        InvokeRepeating(nameof(SpawnEnemy), 0.0f, 2.0f);

        
    }

    void Update()
    {
        // TODO: Call SpawnEnemy() every spawnInterval seconds until the game is over.
        //       Hint: Use spawnTimer to count up the time that has passed, and reset it after each spawn.
    }

    /// <summary>
    /// Called by the player whenever they pick up a coin.
    /// </summary>
    public void AddScore(int value)
    {
        // TODO: Add value to the score and log it.
        score += value;
        Debug.Log(score);
        // TODO: Call WinGame() when the score reaches winScore.
        if (score >= winScore)
        {
            WinGame();
        }
    }

    /// <summary>
    /// Spawns one random enemy at one random spawn point and points it at the player.
    /// </summary>
    public void SpawnEnemy()
    {
        // TODO: Spawn a random enemy from enemyPrefabs at a random spawn location.
        //       Hint: With ints, Random.Range never returns its max value, so the array's Length is safe to use.
        if (!isGameOver)
        {
            int randomSpawnPointIndex = Random.Range(0, spawnLocations.Length);
            Transform spawnPoint = spawnLocations[randomSpawnPointIndex];
            Instantiate(enemyPrefab, spawnPoint.position + Vector3.up * enemySpawnOffset, spawnPoint.rotation);
        }
        
        // TODO: Set the new enemy's target to the player.
    }

    /// <summary>
    /// Called by the player when their health reaches zero.
    /// </summary>
    public void PlayerDied()
    {
        // TODO: End the game and log that the player lost.
        isGameOver = true;
        Debug.Log("You lose!");
    }

    private void WinGame()
    {
        // TODO: End the game and log that the player won.
        isGameOver = true;
        Debug.Log("You win!");
        GameObject playerObject = GameObject.FindWithTag("Player");
        ThirdPersonController player = playerObject.GetComponent<ThirdPersonController>();
        player.DisableActions();

    }

    public Transform GetPlayerTransform()
    {
        return playerTransform;
    }

    public int GetScore()
    {
        return score;
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
}
