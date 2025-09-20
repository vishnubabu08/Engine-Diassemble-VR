using UnityEngine;

public class HydraulicLift : MonoBehaviour
{
    [SerializeField] private Transform car;
    [SerializeField] private float liftHeight = 2f;
    [SerializeField] private float liftSpeed = 1f;

    private bool lifting = false;

    public void StartLift()  // called when poke starts
    {
        lifting = true;
    }

    public void StopLift()   // called when poke ends
    {
        lifting = false;
    }

    private void Update()
    {
        if (lifting && car.position.y < liftHeight)
        {
            car.position += Vector3.up * liftSpeed * Time.deltaTime;
        }
        else if (!lifting && car.position.y > 0)
        {
            car.position += Vector3.down * liftSpeed * Time.deltaTime;
        }
    }
}
