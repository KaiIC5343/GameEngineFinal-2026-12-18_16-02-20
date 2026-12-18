using UnityEngine;

public class Enemy2Spawner : EnemySpawner
{

    [SerializeField] private GameObject enemy2prefab;
    public override Enemy SpawnEnemy(Vector3 position)
    {
        GameObject obj = Instantiate(enemy2prefab, position, Quaternion.identity);
        return obj.GetComponent<Enemy>();
    }
}
