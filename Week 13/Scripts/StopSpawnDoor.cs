using UnityEngine;

public class StopSpawnDoor : MonoBehaviour
{
    public SpawnEnemy spawner; // drag your spawner object here in the Inspector

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (spawner != null)
            {
                spawner.isSpawning = false;   // stops the loop from continuing
                spawner.StopAllCoroutines();  // cancels the spawn coroutine right now
            }
        }
    }
}