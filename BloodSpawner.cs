using UnityEngine;
using System.Collections;

public class BloodSpawner : MonoBehaviour
{
    public GameObject[] bloodPrefabs;  // hand prefab
    public int numberToSpawn = 5;
    public Vector3 areaSize = new Vector3(10f, 0f, 10f);  // spawn area on xyz
    public float minScale = 0.5f;
    public float maxScale = 1.5f;
    public float spawnInterval = 0.2f;  // delay between spawns

    void Start()
    {
        StartCoroutine(SpawnBloodOverTime());
    }

    IEnumerator SpawnBloodOverTime()
    {
        for (int i = 0; i < numberToSpawn; i++)
        {
            SpawnOneBlood();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnOneBlood()
    {
        Vector3 spawnPos = GetRandomPosition();
        GameObject prefab = bloodPrefabs[Random.Range(0, bloodPrefabs.Length)];

        GameObject blood = Instantiate(prefab, spawnPos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));

        float scale = Random.Range(minScale, maxScale);
        blood.transform.localScale = new Vector3(scale, scale, scale);

        Destroy(blood, 2f);  // destroy hand after 2 seconds
    }

    Vector3 GetRandomPosition()
    {
        return transform.position + new Vector3(
            Random.Range(-areaSize.x / 2f, areaSize.x / 2f),
            0f,
            Random.Range(-areaSize.z / 2f, areaSize.z / 2f)
        );
    }
}