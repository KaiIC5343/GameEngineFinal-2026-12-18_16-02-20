using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public int Score { get; private set; }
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
       
    }

    
    


    public void SpawnEnemy(Vector3 position)
    {
        Enemy enemy = spawner.SpawnEnemy(position);
        Debug.Log("Spawned: " + enemy.name);
    }

    public void AddScore(int amount)
    {
        Score += amount;
    }

   
}



//GameManager.Instance.SpawnEnemy(Transform.position);
//GameManager.Instance.AddScore(100);
//GameManager.Instance.PlayerDamage;