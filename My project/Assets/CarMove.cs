
using UnityEngine;
using UnityEngine.Splines;

public class CarMove : MonoBehaviour
{
    
    public SplineContainer Spline;

    public int TotalLaps = 5;
    public int CurrentLap = 0;

    public float Speed = 0f;
    public float progress = 0f;

    private bool Moving = false;

    public bool finish = false;

    public GameObject Car2;
    public bool opp = false;

    void Update()
    {
        if (!Moving || finish)
        {
            return;

        }

        MoveCar();

        float distance = Vector3.Distance(transform.position,Car2.transform.position);

        if (distance < 15f)
        {
            opp = true;
            Debug.Log("Opponent nearby");
        }
    }

    void MoveCar()
    {
        float splineLength = Spline.CalculateLength();

        progress += (Speed / splineLength) * Time.deltaTime;

        
        while (progress >= 1f)
        {
            progress -= 1f;
            CurrentLap++;

            if (CurrentLap >= TotalLaps)
            {
                FinishRace();
                return;
            }
        }

        transform.position = Spline.EvaluatePosition(progress);
        
        Vector3 tangent = Spline.EvaluateTangent(progress);

        if (tangent.sqrMagnitude > 0.001f)
        {
            //transform.rotation = Quaternion.LookRotation(tangent.normalized, Vector3.up);
            transform.rotation =Quaternion.LookRotation(tangent.normalized, Vector3.up)* Quaternion.Euler(0f, -180f, 0f);
        }

        Debug.DrawRay(transform.position,tangent.normalized * 5f,Color.green);

        Debug.DrawRay(transform.position,transform.forward * 5f,Color.red);
    }

    public void StartDriving()
    {
        Moving = true;
    }

    public void SetSpeed(float speed)
    {
        Speed = speed;
    }

    public void StopCar()
    {
        Moving = false;
        Speed = 0f;
    }

    void FinishRace()
    {
        finish = true;
        StopCar();
    }

    public bool opponent()
    {
        return opp;
    }
    public float GetRaceProgress()
    {
        return CurrentLap + progress;
    }
}
