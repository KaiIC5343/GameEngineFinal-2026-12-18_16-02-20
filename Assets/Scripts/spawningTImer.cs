using UnityEngine;

public class spawningTImer : MonoBehaviour
{
    private float spawnTimer;
    public Vector3 currentPos;

    private void Start()
    {
        Vector3 currentPos = transform.position;
    }

    private void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >=5)
        {
            //GameManager.Instance.SpawnEnemy(currentPos);
            Debug.Log("spawnedENemy");
            spawnTimer = 0;
        }
    }
}
