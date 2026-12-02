using UnityEngine;
using UnityEngine.Splines;

public class RacePosition : MonoBehaviour
{
    public SplineContainer spline;
    public float progress = 0f;
    private carmovement1 car;

    public float getProgress()
    {
        return progress;
    }

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        car = GetComponent<carmovement1>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    float speed = car.getSpeed();
}
