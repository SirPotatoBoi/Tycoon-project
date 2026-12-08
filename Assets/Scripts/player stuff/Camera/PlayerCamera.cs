using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class PlayerCamera : MonoBehaviour
{

    public float mouseSens;
    float sensX;
    float sensY;

    public Transform orientation;

    float xRotation;
    float yRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // locks cursor to the middle of the screen
        Cursor.visible = false; // self explanitory
    }

    private void Update()
    {
        //updates mouse sens to match with the slider in the options
        sensX = mouseSens;
        sensY = mouseSens;

        // get mouse input
        float mouseX = Mouse.current.delta.x.ReadValue() * Time.deltaTime * sensX;
        float mouseY = Mouse.current.delta.y.ReadValue() * Time.deltaTime * sensY;

        // it looks backwards but think of it like Pitch / Yaw on plane controls
        // yRotation is += because when you yaw a plane to the right, you push the stick to the right (its technically a pedal)
        yRotation += mouseX;
        // xRotation is -= because when you pitch a plane upwards, you have to pull the stick down
        xRotation -= mouseY;
        // switching += / -= will simply invert the controls

        // prevents player from looking too far up or down
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // rotate camera and orientation
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
