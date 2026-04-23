using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] private GameObject fencePrefab;
    [SerializeField] private GameObject applePrefab;
    [SerializeField] private GameObject cionPrefab;
    [SerializeField] private float[] lanes = {-2.5f , 0 , 2.5f };
    [SerializeField] private float appleSpawnChance = 0.3f;
    [SerializeField] private float cionSpawnChance = 0.5f;

    List<int> avaliableIndexList = new List<int> { 0, 1, 2 };
    float chunkLength;

    private void Awake()
    {
        var renderer = this.GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            chunkLength = renderer.bounds.size.z;

        }
        else
        {
            var collider = this.GetComponentInChildren<Collider>();
            if (collider != null)
                chunkLength =  collider.bounds.size.z;
        }
    }
      
   

    private void Start()
    {
        SpawnFence();
        if (!SpawnApple())
        {
            SpawnCion();
        }
    }

    private void SpawnCion()
    {
       if (Random.value > cionSpawnChance)
       {
            int maxCionCount = 5;
            int cionCount = Random.Range(1, maxCionCount + 1);
            int laneIndex = selectLine();
            Debug.Log($"Spawn {cionCount} cions in lane {laneIndex}");
            for (int i = 0; i < cionCount; i++)
            {   
                float offset = i * (chunkLength / maxCionCount);
                Vector3 applePos = new Vector3(lanes[laneIndex], cionPrefab.transform.position.y, transform.position.z + (chunkLength / 2 ) - offset);
                Instantiate(cionPrefab, applePos, Quaternion.identity, this.transform);
            }

        }
    }

    private bool SpawnApple()
    {
        if (Random.value > appleSpawnChance)
        {
            int laneIndex = selectLine();
            Vector3 applePos = new Vector3(lanes[laneIndex], applePrefab.transform.position.y, transform.position.z);
            Instantiate(applePrefab, applePos, Quaternion.identity, this.transform);
            return true;
        }
        return false;
    }

    private void SpawnFence()
    {   // 生成随机数量的障碍物 [0,3) = {0,1,2}
        int genCount = Random.Range(0, lanes.Length);
        for (int i = 0; i < genCount; i++)
        {
            int laneIndex = selectLine();
            Vector3 fencePos = new Vector3(lanes[laneIndex], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, fencePos, Quaternion.identity, this.transform);
        }
    }

    private  int selectLine()
    {
        int index = Random.Range(0, avaliableIndexList.Count);
        int laneIndex = avaliableIndexList[index];
        avaliableIndexList.RemoveAt(index);
        return laneIndex;
    }
}
