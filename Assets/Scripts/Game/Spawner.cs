using UnityEngine;

public class BananaSpawner : MonoBehaviour
{
    public GameObject bananaPrefab;
    public GameObject bombPrefab; 

    public float spawnIntervalPortrait = 1.5f;
    public float spawnIntervalLandscape = 1.0f;

    [Range(0f, 1f)]
    public float bombChancePortrait = 0.2f;     
    [Range(0f, 1f)]
    public float bombChanceLandscape = 0.4f;    

    public float spawnXMinPortrait = -3.5f;
    public float spawnXMaxPortrait = 3.5f;

    public float spawnXMinLandscape = -7f;
    public float spawnXMaxLandscape = 7f;

    public float spawnY = 6f;

    private float spawnTimer = 0f;
    private bool spawningActive = false;

    public void StartSpawning()
    {
        spawnTimer = 0f;
        spawningActive = true;
    }

    void Update()
    {
        if (!spawningActive) return;

        // Kiểm tra hướng màn hình hiện tại
        bool isPortrait = Screen.width < Screen.height;

        float currentInterval = isPortrait ? spawnIntervalPortrait : spawnIntervalLandscape;
        float currentBombChance = isPortrait ? bombChancePortrait : bombChanceLandscape;

        spawnTimer += Time.deltaTime;
        
        if (spawnTimer >= currentInterval)
        {
            spawnTimer = 0f;

            // Lấy vị trí spawn theo hướng màn hình
            float minX = isPortrait ? spawnXMinPortrait : spawnXMinLandscape;
            float maxX = isPortrait ? spawnXMaxPortrait : spawnXMaxLandscape;

            float randomX = Random.Range(minX, maxX);
            Vector3 spawnPosition = new Vector3(randomX, spawnY, 0);

            // Chọn bom hoặc chuối
            GameObject prefabToSpawn = Random.value < currentBombChance ? bombPrefab : bananaPrefab;
            Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
        }
    }
}
