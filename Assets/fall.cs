using UnityEngine;

public class fall : MonoBehaviour
{
    public float fallSpeed = 6f;
    public AudioClip collectSound;

    void Update()
    {
        transform.Translate(Vector2.down * fallSpeed * GameManager.instance.speedMultiplier * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(collectSound, Vector3.zero);
            GameManager.instance.AddScore(1);
            Destroy(gameObject);
        }

        if (other.CompareTag("Ground"))
        {
            GameManager.instance.GameOver();
            Destroy(gameObject);
        }
    }
}
