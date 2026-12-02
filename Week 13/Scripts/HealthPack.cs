using UnityEngine;

public class HealthPack : MonoBehaviour
{
    private PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player")
            .GetComponent<PlayerHealth>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (playerHealth != null)
            {
                playerHealth.health += 10;
                Destroy(gameObject);
            }
        }
    }
}
