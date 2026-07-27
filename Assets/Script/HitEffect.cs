using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem hitEffect;
    [SerializeField] private GameObject halfPart;
    [SerializeField] private Transform spawnPointOfPart;

    Anchor anchor;
    // Start is called before the first frame update
    void Start()
    {
        anchor = GetComponent<Anchor>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void HitEffectClass()
    {
        if(hitEffect.isStopped)
             hitEffect.Play();
    }
    public void HalfPartSpawner()
    {
        GameObject half = Instantiate(halfPart, spawnPointOfPart.position, Quaternion.identity);
        float angle = anchor.angle;
        half.LeanRotateZ(angle, 0.1f);

    }
}
