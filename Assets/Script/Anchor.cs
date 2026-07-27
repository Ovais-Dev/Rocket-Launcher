using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Anchor : MonoBehaviour
{
    public Transform anchor;

    Vector2 mousePos;
    Vector2 dir;
    public float angle;
    float newAngle;
    public Vector2 constraint;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.gameState == GameManager.GAME_STATE.OVER)
            return;
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        dir = mousePos - (Vector2)anchor.position;
        dir.Normalize();
        newAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        if (newAngle >= constraint.x && newAngle <= constraint.y)
        {
            angle = newAngle;
            anchor.rotation = Quaternion.AngleAxis(newAngle, Vector3.forward);
        }
    }
}
