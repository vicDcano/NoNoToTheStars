using UnityEngine;

public class GreenBulletCollide : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("GreenBullet"))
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
