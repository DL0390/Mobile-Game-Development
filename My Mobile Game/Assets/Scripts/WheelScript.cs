using UnityEngine;
using UnityEngine.InputSystem;

public class WheelScript : MonoBehaviour
{
    private WheelJoint2D wheel;
    private JointMotor2D motor;
    public float speed = 0f;
    private float currentSpeed = 0f;

    public float accelerationRate = 5f;
    public float coastingRate = 200f;
    public float brakeRate = 1500f;

    InputAction accelerateAction;
    InputAction brakeAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Action references
        wheel = GetComponent<WheelJoint2D>();
        motor = wheel.motor;

        accelerateAction = InputSystem.actions.FindAction("Accelerate");
        accelerateAction.Enable();
        brakeAction = InputSystem.actions.FindAction("Brake");
        brakeAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // Acceleration code
        float hForce = accelerateAction.ReadValue<float>();

        if (hForce > 0)
        {
            currentSpeed += accelerationRate * Time.deltaTime;
        }
        else
        {
            // Makes bike slow down when gas pedal is released
            currentSpeed -= coastingRate * Time.deltaTime;
        }

        // Braking code
        float brakeForce = brakeAction.ReadValue<float>();

        if (brakeForce > 0)
        {
            currentSpeed -= brakeRate * Time.deltaTime;
        }


        currentSpeed = Mathf.Clamp(currentSpeed, 0f, speed); 
        motor.motorSpeed = currentSpeed;
        wheel.motor = motor;
    }

    void OnDisable()
    {
        accelerateAction.Disable();
        brakeAction.Disable();
    }

}
