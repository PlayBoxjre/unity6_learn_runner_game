using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{   // 生成平台的预制体
    [SerializeField] GameObject plantform_chunk;
    // 生成平台的父物体
    [SerializeField] Transform chunk_parent;
    // 初始化chunk平台的数量
    [SerializeField] int initChunkCount = 12 ;

    [SerializeField] private float moveSpeed = 5f;

    List<GameObject> chunkList = new List<GameObject>();

    float chunkLength = 10f;
    GameObject lastChunk ;
    GameObject firstChunk ;
    int _indexFirst = 0;

    private void Start()
    {
        ChunkStartGenerate();
        firstChunk = chunkList[0];
        lastChunk = chunkList[chunkList.Count - 1];
    }

    private void Update()
    {
        MoveChunk();
    }

    private void MoveChunk()
    {
        for(int i = 0; i< chunkList.Count; i++)
        {
            chunkList[i].transform.Translate(Vector3.back * (moveSpeed * Time.deltaTime));
        }

        if (firstChunk.transform.position.z < -chunkLength)
        {
            firstChunk.transform.position = new Vector3(
                lastChunk.transform.position.x,
                lastChunk.transform.position.y,
                lastChunk.transform.position.z + chunkLength);
            lastChunk = firstChunk;
            firstChunk = chunkList[++_indexFirst % chunkList.Count];
        }
    }

    void ChunkStartGenerate()
    {
        for (int i = 0; i < initChunkCount; i++)
        {
            Vector3 chunkPosZ = new Vector3(
                transform.position.x, 
                transform.position.y, 
                transform.position.x + (i * chunkLength));
            GameObject chunk = Instantiate(plantform_chunk, chunkPosZ, Quaternion.identity, chunk_parent);
            chunkList.Add(chunk);
        }
    }

}
