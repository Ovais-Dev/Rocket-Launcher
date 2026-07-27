using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public AudioSource blastSfx;
    public AudioSource gameOverSfx;
    public AudioSource cannonShootSfx;
    // Start is called before the first frame update
    void Start()
    {
        instance = this;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlayBlastEffect()
    {
        blastSfx.Play();
    }
    public void PlayGameOverEffect()
    {
        gameOverSfx.Play();
    }
    public void PlayCannonEffect()
    {
        cannonShootSfx.Play();
    }

}
