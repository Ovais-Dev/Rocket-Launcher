using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("EnemySpawnPooling")]
    public GameObject enemyObj;

    //List<GameObject> enemies = new List<GameObject>();

    public Vector2 maxMinYPos;
   // float angleInDegree = 360f;

    //System.Random rand = new System.Random();

    //[Header("Spawning Property")]
    float rate;
    float timeBetweenEnemy;

    [Header("Rate Increment")]
    float rateIncrementTime= 0;
    public float maxTimeRate = 300f;
    public AnimationCurve rateCurve;
    // Start is called before the first frame update

    void Start()
    {
        rate = rateCurve.Evaluate(rateIncrementTime);

        timeBetweenEnemy = 1 / rate;
    }
    
    // Update is called once per frame
    void LateUpdate()
    {

       
        
    }
    private void Update()
    {
        if (GameManager.instance.gameState == GameManager.GAME_STATE.OVER)
            return;
        if (rateIncrementTime < maxTimeRate)
        {
            rateIncrementTime = Time.time;
            rate = rateCurve.Evaluate(rateIncrementTime);
        }
        SpawnProperty();
    }
    void SpawnProperty()
    {
        if (timeBetweenEnemy <= 0)
        {

            SpawnEnemy();
            timeBetweenEnemy = 1 / rate;
        }
        else
        {
            timeBetweenEnemy -= Time.deltaTime;
        }
    }
    
   
    
    void SpawnEnemy()//instantiate enemy when insufficient in enemies list
    {
        Instantiate(enemyObj, RandomCoordinates(), Quaternion.identity, transform);
        
    }
    Vector2 RandomCoordinates()
    {
        Vector2 newCoordinates = new Vector2(transform.position.x, Random.Range(transform.position.y+maxMinYPos.x,transform.position.y+ maxMinYPos.y));
        return newCoordinates;
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(transform.position, new Vector3(0.3f, maxMinYPos.y - maxMinYPos.x, 0f));
    }
}
