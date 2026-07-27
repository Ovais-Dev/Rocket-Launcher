using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullets : MonoBehaviour
{
    Rigidbody2D rb2D;
    public float force = 10f;
    public float angle;
    Vector2 shootDir;

    public float destroyTime = 2f;
    [Header("Spawn Effect")]
    public GameObject blastEffect;
    public float blastRadius = 2f;

    public GameObject deathSoundEffectGameObject;
    // Start is called before the first frame update
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        shootDir = new Vector2(Mathf.Cos(angle*Mathf.Deg2Rad), Mathf.Sin(angle*Mathf.Deg2Rad)).normalized;
        rb2D.AddForce(shootDir * force,ForceMode2D.Impulse);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnDestroy()
    {
        SpawnEffect();
        RangeBlast(blastRadius);
    }
    void RangeBlast(float radius)
    {
        Collider2D[] col = Physics2D.OverlapCircleAll(transform.position, radius);
        if (col.Length == 0)
            return;
        foreach (var enemy in col)
        {
            if (enemy.GetComponent<Enemy>() != null)
            {
                Destroy(enemy.gameObject);
                Instantiate(deathSoundEffectGameObject, enemy.transform.position, Quaternion.identity);
                GameManager.instance.score++;
            }
        }
    }
    void SpawnEffect()
    {
        Instantiate(blastEffect, transform.position, Quaternion.identity);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
       // DestroyImmediately(gameObject);
        Destroy(gameObject);
    }
}
