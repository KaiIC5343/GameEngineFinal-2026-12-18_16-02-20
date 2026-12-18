using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
  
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
  

    
    


    public void SpawnEnemy(Vector3 position)
    {
        Enemy enemy = spawner.SpawnEnemy(position);
        Debug.Log("Spawned: " + enemy.name);
    }

    

   
}

