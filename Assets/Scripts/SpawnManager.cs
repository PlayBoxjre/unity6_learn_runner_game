using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject  enemyGamebody;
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
            Instantiate(enemyGamebody, transform.position, Random.rotation);
        }
    }

}
