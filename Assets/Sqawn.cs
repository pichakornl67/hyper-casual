using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject gemPrefab;

    public float spawnRate = 1f;
    public float difficultyIncrease = 0.05f;
    public float maxRate = 2f;

    public float xRange = 4f;
    public float spawnY = 6f;

    public float maxStep = 2f; 

    float timer;
    float lastX = 0f; 

    void Update()
    {
        spawnRate += difficultyIncrease * Time.deltaTime;
        spawnRate = Mathf.Min(spawnRate, maxRate);

        timer += Time.deltaTime;

        if (timer >= 1f / spawnRate)
        {
            SpawnGem();
            timer = 0f;
        }
    }

    void SpawnGem()
    {
        float min = Mathf.Max(-xRange, lastX - maxStep);
        float max = Mathf.Min(xRange, lastX + maxStep);

        float x = Random.Range(min, max);

        lastX = x;

        Instantiate(gemPrefab, new Vector2(x, spawnY), Quaternion.identity);
    }
}
