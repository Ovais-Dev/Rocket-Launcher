using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelayDestroy : MonoBehaviour
{
    public float delayDestroy = 5f;
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, delayDestroy);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
