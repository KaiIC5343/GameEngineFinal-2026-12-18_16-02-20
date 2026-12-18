using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public int Score { get; private set; }
        public int PlayerLives { get; private set; }
    [SerializeField] private EnemySpawner spawner;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    private void Start()
    {
        Score = 0;
        PlayerLives = 3;
    }
    public void SpawnEnemy(Vector3 position)
    {
       // Enemy enemy = EnemySpawner.SpawnEnemy(position);
        //Debug.Log("Spawned: " + enemy.name);
    }

    public void AddScore(int amount)
    {
        Score += amount;
    }

    public void PlayerDamage()
    {
        PlayerLives--;
        if (PlayerLives <= 0)
        {
            //state to dead
        }
    }
}



//GameManager.Instance.SpawnEnemy(Transform.position);
//GameManager.Instance.AddScore(100);
//GameManager.Instance.PlayerDamage;