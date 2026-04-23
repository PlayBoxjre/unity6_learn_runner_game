using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] private GameObject fencePrefab;
    [SerializeField] private float[] lanes = {-2.5f , 0 , 2.5f };

    private void Start()
    {
        Vector3 fencePos = new Vector3(lanes[Random.Range(0, lanes.Length)], transform.position.y, transform.position.z);
        Instantiate(fencePrefab, fencePos, transform.rotation, this.transform);
    }
}
