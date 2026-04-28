using UnityEngine;

public class MachineInteraction : MonoBehaviour
{
    public float rotationSpeed = 200f;
    public float zoomSpeed = 500f;

    Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        // Rotate machine
        if (Input.GetMouseButton(0))
        {
            float rotX = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            float rotY = Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;

            transform.Rotate(Vector3.up, -rotX, Space.World);
            transform.Rotate(Vector3.right, rotY, Space.World);
        }

        // Zoom camera
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0f)
        {
            cam.transform.Translate(Vector3.forward * scroll * zoomSpeed * Time.deltaTime);
        }
    }
}