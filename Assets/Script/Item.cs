using UnityEngine;

public class Item : MonoBehaviour
{

    public AudioSource _loseSfx;

    void OnCollisionEnter2D(Collision2D collision)
    {
        ScoreController scoreController = FindFirstObjectByType<ScoreController>();

        if (collision.collider.CompareTag("Player"))
        {
            scoreController.AddScore(1);

            Destroy(gameObject);
        }
        else
        {
            scoreController.GameOver();

            _loseSfx.Play();

            PlayerController playerController = FindFirstObjectByType<PlayerController>();
            playerController.GameOver();

            SpawnerItem spawner = FindFirstObjectByType<SpawnerItem>();
            spawner.GameOver();
        }
    }

}
