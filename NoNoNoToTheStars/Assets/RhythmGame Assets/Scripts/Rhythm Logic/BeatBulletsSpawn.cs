using UnityEngine;
using System.Collections;

public class BeatBulletsSpawn : MonoBehaviour
{
    [Header("Tempo Settings")]
    public float  tempo = 120f; // BPM (Beats Per Minute)
    public float speed = 7f; // Speed of the bullets
    public float spawnInterval; // Time interval between bullet spawns

    [Header("Bullet Spawn Points")]
    public GameObject bulletSpawnPoint;

    [Header("Bullet Prefabs")]
    public Rigidbody2D[] bulletPrefabs;
    public GameObject redBulletPrefab;
    public GameObject greenBulletPrefab;
    public Rigidbody2D blueBulletPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StartSpawn());
    }

    private int GetRandomBulletIndex()
    {
        return Random.Range(0, bulletPrefabs.Length);
    }

    public IEnumerator StartSpawn()
    {
        while(true)
        {
            int randomIndex = GetRandomBulletIndex();
            Rigidbody2D obj = Instantiate(bulletPrefabs[randomIndex], bulletSpawnPoint.transform.position, Quaternion.identity);
            obj.linearVelocity = Vector2.left * speed;
            yield return new WaitForSeconds(90f / tempo); // Calculate the spawn interval based on the tempo
        }
        
    }
}
