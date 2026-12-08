using UnityEngine;
using UnityEngine.InputSystem;
public class TiltSensorTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Accelerometer.current !=null)
        {
            InputSystem.EnableDevice(Accelerometer.current);

            Vector3 tilt = Accelerometer.current.acceleration.ReadValue();

            Debug.Log(tilt);
        }
    }
}
