using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class Shoot : MonoBehaviour
{
    public GameObject bullet;
    public Transform spawnPoint;

    public Transform parentFolder;
    [Header("Force Handler")]
    public float minForce = 10f;
    public float maxForce = 15f;
    public float forceTransitionSpeed = 4f;
    public Slider powerSlider;
    float force;
    
    Anchor anchor;

    /*[Header("Making Trajectory")]
    public LineRenderer trajectoryLine;
    public float timeStep = 0.3f;
    public float flightTime = 5f;*/
    // Start is called before the first frame update
    void Start()
    {
        anchor = GetComponent<Anchor>();
        force = minForce;
        powerSlider.maxValue = maxForce;
        powerSlider.minValue = minForce;
        powerSlider.value = force;
        //trajectoryLine.positionCount = (int)(flightTime / timeStep);
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.gameState == GameManager.GAME_STATE.OVER)
            return;
        if (Input.GetMouseButtonUp(0))
        {
            CursorManager.instance.Idle();
            ShootBullet();
            force = minForce;
            SoundManager.instance.PlayCannonEffect();
            //powerSlider.value = force;
        }
        if (Input.GetMouseButton(0)&&force<maxForce)
        {
            CursorManager.instance.Pressed();
            force += forceTransitionSpeed*Time.deltaTime;
            
        }
        powerSlider.value = force;
       /* for (float time = 0; time <= flightTime; time += timeStep)

        {

            float x = spawnPoint.transform.position.x + (force * Mathf.Cos(anchor.angle) * time);

            float y = spawnPoint.transform.position.y + (force * Mathf.Sin(anchor.angle) * time) - (0.5f * Physics.gravity.y * time * time);



            trajectoryLine.SetPosition((int)(time), new Vector3(x, y, 0));

        }*/
    }
    public void ShootBullet()
    {
        GameObject bull = Instantiate(bullet, spawnPoint.position,Quaternion.identity);
        bull.GetComponent<Bullets>().angle = anchor.angle;
        bull.GetComponent<Bullets>().force = force;
    }
}
