using UnityEngine;

public class BottomBoundary : MonoBehaviour
{
    public Transform respawnPoint;
    public AudioClip fallSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            if (fallSound != null)
                audioSource.PlayOneShot(fallSound);

            col.transform.position = respawnPoint.position;
            col.gameObject.GetComponent<PlayerHealth>()?.TakeDamage(1);
        }
    }
}