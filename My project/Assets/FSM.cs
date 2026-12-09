
using UnityEngine;

public class FSMController : MonoBehaviour
{
    public enum State
    {
        Waiting,
        Racing,
        Overtaking,
        Finished
    }

    
    public State currentState = State.Waiting;

    public float minSpeed = 8f;
    public float maxSpeed = 10f;

    public float countdown = 3f;

    private float timer;

    private CarMove carController;

    void Start()
    {
        carController = GetComponent<CarMove>();

        timer = countdown;
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Waiting:
                WaitingState();
                break;

            case State.Racing:
                RacingState();
                break;

            case State.Overtaking:
                Overtaking();
                break;

            case State.Finished:
                FinishedState();
                break;
        }
    }

    void WaitingState()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            ChangeState(State.Racing);
        }
    }

    void RacingState()
    {
        if(carController.opp)
        {
            ChangeState(State.Overtaking);
        }

        if (carController.finish)
        {
            ChangeState(State.Finished);
        }
    }

    void Overtaking()
    {
        
    }

    void FinishedState()
    {
        // Race completed.
    }

    void ChangeState(State newState)
    {
        currentState = newState;

        switch (newState)
        {
            case State.Racing:

                float speed = Random.Range(minSpeed, maxSpeed);

                carController.SetSpeed(speed);
                carController.StartDriving();
                break;

            case State.Overtaking:


            case State.Finished:

                carController.StopCar();
                break;
        }
    }
}
