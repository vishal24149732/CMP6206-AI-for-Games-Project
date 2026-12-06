using UnityEngine;
using UnityEngine.Splines;

public class RacePosition : MonoBehaviour
{
    public SplineContainer spline;
    public float progress = 0f;
    public carmovement1 car;

    public float getProgress()
    {
        return progress;
    }

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //car = GetComponent<carmovement1>();
        float speed = car.getSpeed();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
}
