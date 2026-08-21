using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnObs : MonoBehaviour
{
    public GameObject obstacle;
    private BoxCollider area;
    public int count;
    // Start is called before the first frame update
    void Start()
    {
        count = Random.Range(1, 7);
        area = GetComponent<BoxCollider>();

        for(int i = 0; i < count; ++i)
        {
            spawn();
        }

        area.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private Vector3 randomPos()
    {
        Vector3 basePos = transform.position;
        Vector3 size = area.size;

        float posX = basePos.x + Random.Range(-size.x / 2f, size.x / 2f);
        float posZ = basePos.z + Random.Range(-size.z / 2f, size.z / 2f);

        Vector3 spawnPos = new Vector3(posX, 0, posZ);
        return spawnPos;
    }

    void spawn()
    {
        Vector3 spawnPos = randomPos();

        GameObject instance = Instantiate(obstacle, spawnPos, Quaternion.identity);

    }
}
