using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class Enemy3Spawner : EnemySpawner
{
    [SerializeField] private GameObject enemy3prefab;

    public override Enemy SpawnEnemy(Vector3 position)
    {
        GameObject obj = Instantiate(enemy3prefab, position, Quaternion.identity);
        return obj.GetComponent<Enemy>();
    }

   
}
