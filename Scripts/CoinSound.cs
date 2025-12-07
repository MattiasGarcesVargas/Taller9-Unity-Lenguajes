using UnityEngine;

public class Coin : MonoBehaviour
{
    public AudioClip collectSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si el que toca la moneda es el jugador AND el objeto tiene el tag de item bueno
        if (collision.CompareTag("Player") && this.CompareTag("ItemGood"))
        {
            // Reproduce el sonido aunque destruyamos la moneda
            AudioSource.PlayClipAtPoint(collectSound, transform.position);

            // Destruye la moneda
            Destroy(gameObject);
        }
    }
}
