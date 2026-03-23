using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;
    public WordManager wordManager;
    public TypingManager typingManager;

    public float spawnTime = 2f;

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1f, spawnTime);
    }

    void SpawnEnemy()
    {
        GameObject enemyObj = Instantiate(enemyPrefab, transform.position, Quaternion.identity);

        Enemy enemy = enemyObj.GetComponent<Enemy>();
        string randomWord = wordManager.GetRandomWord();

        enemy.Init(randomWord, player, typingManager);
    }
}