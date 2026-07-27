using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Property")]
    public Vector2 moveDir;
    public float speed = 5f;

    [Header("Range For Attack")]
    Transform cannon;
    public float minRange, maxRange;
    float newRange;

    [Header("Attack")]
    bool attack = false;
    Vector2 attackDir;
    public float newSpeed;
    [Header("SFX")]
    public AudioSource rocketWhistleSfx;
    
    // Start is called before the first frame update
    void Start()
    {
        cannon = GameObject.FindGameObjectWithTag("Player").transform;
        newRange = Random.Range(minRange, maxRange);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Translate(((attack==false)?moveDir:attackDir) * speed * Time.deltaTime,Space.World);
    }
    private void Update()
    {
        if (GameManager.instance.gameState == GameManager.GAME_STATE.OVER)
            return;
        if (attack)
            return;
        if (Mathf.Abs(transform.position.x - cannon.position.x) <= newRange)
        {
            attack = true;
            rocketWhistleSfx.Play();
            attackDir = cannon.position - transform.position;
            attackDir.Normalize();
            speed = newSpeed;
            float rotationAngle = Mathf.Atan2(attackDir.y, attackDir.x) * Mathf.Rad2Deg - 180f;
            transform.rotation = Quaternion.AngleAxis(rotationAngle, Vector3.forward);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag.Equals("Player"))
        {
            if (GameManager.instance.gameState == GameManager.GAME_STATE.PLAY)
            {
                GameManager.instance.lives--;
                collision.gameObject.GetComponent<HitEffect>().HitEffectClass();
                SoundManager.instance.PlayBlastEffect();
            }
            Destroy(gameObject);
            // do other thing like spawn effect (sparkling)
        }
        if (collision.tag.Equals("Finish"))
            Destroy(gameObject);
    }
}
