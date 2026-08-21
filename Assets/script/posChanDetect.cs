using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class posChanDetect : MonoBehaviour
{
    public Vector3 lastPos;
    Grid grid;
    public bool posChan = false;

    // Start is called before the first frame update
    void Start()
    {
        grid = GetComponent<Grid>();
    }

    // Update is called once per frame
    void Update()
    {
        checkPos();
    }

    public void checkPos()
    {
        if(lastPos != transform.localPosition)
        {
            lastPos = transform.localPosition;
            
            
        }
    }
}
