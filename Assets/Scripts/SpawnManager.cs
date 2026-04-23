using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject  enemyGamebody;
    [SerializeField] private int spawnIntervalSeconds = 1; 
    int count = 5; 

    private void Start()
    {
        StartCoroutine(Spawn());
        //InvokeRepeating("Spawn", 1f, 1f);

    }

    IEnumerator Spawn()
    {
        while(count > 0) {
            yield return new WaitForSeconds(spawnIntervalSeconds); 
            Instantiate(enemyGamebody, transform.position, Quaternion.identity);
            count--;
        }
    }

}
