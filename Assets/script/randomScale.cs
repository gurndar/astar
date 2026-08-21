using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class randomScale : MonoBehaviour
{
    Vector3 size;
    int a;
    int b;
    // Start is called before the first frame update
    void Start()
    {
        a = Random.Range(1, 8);
        b = Random.Range(1, 8);
        size = new Vector3(a,1,b);
        transform.localScale = size;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
