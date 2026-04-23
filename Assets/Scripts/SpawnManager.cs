using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject[]  enemyGamebody;
    [SerializeField] private Transform obstacleParent;
    [SerializeField] private float spawnWidth = 4; 
    [SerializeField] private int spawnIntervalSeconds = 1; 
    [SerializeField] private bool spawnOnStart = true;


    private void Start()
    {
        StartCoroutine(Spawn());
    }

    IEnumerator Spawn()
    {
        while(spawnOnStart) {
            yield return new WaitForSeconds(spawnIntervalSeconds);
            Vector3 spawnPostion = new Vector3(Random.Range(-spawnWidth, spawnWidth), transform.position.y, transform.position.z);
            Instantiate(enemyGamebody[Random.Range(0, enemyGamebody.Length)], spawnPostion, Random.rotation, obstacleParent);
        }
    }

}
