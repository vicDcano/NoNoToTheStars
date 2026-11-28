using UnityEngine;

public class RedBulletCollide : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("RedBullet"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }

        if(collision.CompareTag("Statue"))
        {
            Destroy(gameObject);
        }
    }
}
