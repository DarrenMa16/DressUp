using UnityEngine;

public class DragRotator : MonoBehaviour
{
    public float startingMousePosition;
    private Vector3 startingEulerAngles;

    public float rotationSpeed;
    public Vector3 rotationVector;
    public Vector2 mouseAxis;
    
    [Min(1)]
    public Vector3 stepAngle;

    private void OnMouseDown()
    {
        startingMousePosition = (Input.mousePosition * mouseAxis).magnitude;
        startingEulerAngles = transform.rotation.eulerAngles;
    }

    private void OnMouseDrag()
    {
        float distance = startingMousePosition - (Input.mousePosition * mouseAxis).magnitude;
        Vector3 newEulerAngles = startingEulerAngles + (rotationVector * distance * rotationSpeed);

        newEulerAngles = new Vector3(
            Mathf.Round(newEulerAngles.x / stepAngle.x) * stepAngle.x,
            Mathf.Round(newEulerAngles.y / stepAngle.y) * stepAngle.y,
            Mathf.Round(newEulerAngles.z / stepAngle.z) * stepAngle.z
        );
        transform.rotation = Quaternion.Euler(newEulerAngles);
    }
}
