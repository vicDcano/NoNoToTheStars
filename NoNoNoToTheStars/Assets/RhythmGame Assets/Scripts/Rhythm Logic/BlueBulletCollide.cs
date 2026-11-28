using UnityEngine;

public class BulletCollide : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("BlueBullet"))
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
