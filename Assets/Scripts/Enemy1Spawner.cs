using UnityEngine;

public class Enemy1Spawner : EnemySpawner
{
    [SerializeField] private GameObject enemy1prefab;

    public override Enemy SpawnEnemy(Vector3 position)
    {
        GameObject obj = Instantiate(enemy1prefab, position, Quaternion.identity);
        return obj.GetComponent<Enemy>();
    }
}
