using System.Collections;
using UnityEngine;

public class HealthPackSpawner : MonoBehaviour
{
    public GameObject healthPackPrefab;

    void Start()
    {
        StartCoroutine(SpawnHealthPacks());
    }

    IEnumerator SpawnHealthPacks()
    {
        while (true)
        {
            yield return new WaitForSeconds(15f);

            Vector2 randomPosition = new Vector2(
                Random.Range(-7f, 7f),
                Random.Range(-4f, 4f)
            );

            GameObject pack = Instantiate(
                healthPackPrefab,
                randomPosition,
                Quaternion.identity
            );

            Destroy(pack, 10f);
        }
    }
}

