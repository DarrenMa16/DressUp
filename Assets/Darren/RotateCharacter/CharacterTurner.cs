using UnityEngine;
using UnityEngine.EventSystems;

public class CharacterTurner : MonoBehaviour
{
[Header("Rotation Settings")]
    public float rotationSpeed = 0.4f;
    public float damping = 10f;
    public bool invertDirection = true;
    public bool canTurn = true;

    private float targetYAngle;
    private float lastMouseX;
    private bool isDragging;

    private void Start()
    {
        //Start at whatever Y angle the character currently has
        targetYAngle = transform.eulerAngles.y;
    }

    private void Update()
    {
        if (canTurn)
        {
            if(Input.GetMouseButtonDown(0))
            {
                //Prevents spinning when clicking on UI elements
                if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                    return;

                isDragging = true;
                lastMouseX = Input.mousePosition.x;
            }

            if(Input.GetMouseButton(0) && isDragging)
            {
                //Calculate how many pixels the mouse moved since the last frame
                float deltaX = Input.mousePosition.x - lastMouseX;
                lastMouseX = Input.mousePosition.x;

                //Apply direction and speed to the target angle
                float direction = invertDirection ? -1f : 1f;
                targetYAngle += deltaX * rotationSpeed * direction;
            }

            if(Input.GetMouseButtonUp(0))
            {
                isDragging = false;
            }
        }
        else
        {
            isDragging = false;
        }

        //Smoothly rotate towards the target angle
        Quaternion targetRotation = Quaternion.Euler(0f, targetYAngle, 0f);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * damping);
    }

    public void SetRotation(float yAngle)
    {
        isDragging = false;
        targetYAngle = yAngle;
        transform.rotation = Quaternion.Euler(0f, yAngle, 0f);
    }
}
