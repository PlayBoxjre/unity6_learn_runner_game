using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] private GameObject fencePrefab;
    [SerializeField] private float[] lanes = {-2.5f , 0 , 2.5f };

    private void Start()
    {   
        int blank = Random.Range(0,lanes.Length);
        for (int i = 0; i < lanes.Length; i++)
        {
            if(i != blank)
            {
                Vector3 fencePos = new Vector3(lanes[i], transform.position.y, transform.position.z);
                Instantiate(fencePrefab, fencePos, transform.rotation, this.transform);
            }
        }
      
    }
}
