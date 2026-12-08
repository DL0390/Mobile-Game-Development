using UnityEngine;
using UnityEngine.InputSystem;

public class BikeController : MonoBehaviour
{
    public Collider2D frontWheel;
    public Collider2D backWheel;

    public LayerMask groundLayer;

    public bool isGrounded;

    public float rotationStrength = 5f;
    private float neutralTilt;
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Calibrates neutral position of the device when the game starts
        rb = GetComponent<Rigidbody2D>();

        if(Accelerometer.current != null)
        {
            InputSystem.EnableDevice(Accelerometer.current);
            neutralTilt = Accelerometer.current.acceleration.ReadValue().x;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Ground check for wheels to implement bike rotation
        bool frontwheelGrounded = frontWheel.IsTouchingLayers(groundLayer);
        bool rearwheelGrounded = backWheel.IsTouchingLayers(groundLayer);

        isGrounded = frontwheelGrounded || rearwheelGrounded;

        //Debug.Log(isGrounded ? "Grounded" : "Airborne");
    }

    void FixedUpdate()
    {
        // Bike rotation logic
        if(!isGrounded && Accelerometer.current != null)
        {
            float tilt = Accelerometer.current.acceleration.ReadValue().x;
            float rotationInput = tilt - neutralTilt;
            rb.AddTorque(-rotationInput * rotationStrength);
        }
    }
}
