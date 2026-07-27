using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trajectory : MonoBehaviour
{
    //y = xtan0-gx^2/2v^2cos^20
    //range = initial v^2*sin(20)/g
    //v(ini) = V(f)-at (a = gravity, t = time to land)
    //t = sqrRoot(2h/g)
    // h = height of spawn point from land surface

    float landSurfaceXPoint = -3.5f; //  dist will be positive as h needed in positive
    public Transform spawnPoint;

    float h;
    float t1,t2;
    float range;
   public float angle;
    public float Vx, Vy; // initial velocity

    int i = 0;
    

    LineRenderer lineRenderer;
    public int length;
    Vector3[] segments;
    Vector3[] referenceSegment;
    // Start is called before the first frame update
    void Start()
    {
        segments = new Vector3[length];
        referenceSegment = new Vector3[length];
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = length;
        
    }

    // Update is called once per frame
    void Update()
    {
        //t1 = Vy / 4.9f;
        h = spawnPoint.position.y - landSurfaceXPoint; // calculating height
        t2 = (Mathf.Sqrt(Mathf.Pow(Vy, 2) + 2 * 9.8f * h) - (Vy)) / 9.8f;

        range = Vx*(/*t1 +*/ t2);
        //segments[0] = spawnPoint.position;
        for (int i = 1; i < length; i++)
        {
            float x = segments[i - 1].x + 0.3f;
            float yPos = ReturnYPos(GetVelocityMagnitude(Vx, Vy), x, angle);
            segments[i] = new Vector2(x, yPos);
            referenceSegment[i] = segments[i] - spawnPoint.position;

        }
        lineRenderer.SetPositions(referenceSegment);
    }
    float ConversionToRadian(float angle)
    {
        return angle * Mathf.Deg2Rad;
    }
    float ReturnYPos(float vel,float xPos,float angle)
    {
        float calculateYcord = xPos * Mathf.Tan(ConversionToRadian(angle)) - (4.9f * Mathf.Pow(xPos, 2)) / Mathf.Pow(vel * Mathf.Cos(ConversionToRadian(angle)), 2);
        return calculateYcord;
    }
    float GetVelocityMagnitude(float vx,float vy)
    {
        return Mathf.Sqrt(Mathf.Pow(vx, 2) + Mathf.Pow(vy, 2));
    }
}
