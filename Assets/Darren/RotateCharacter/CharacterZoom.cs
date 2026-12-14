using UnityEngine;

public class CharacterZoom : MonoBehaviour
{

    [SerializeField] private Collider zoomArea;
    [SerializeField] private float zoomSpeed = 0.5f;
    [SerializeField] private float lerpSmooth = 8f;
    [SerializeField] private float minZoom = 2.5f;
    [SerializeField] private float maxZoom = 6f;
    [SerializeField] private float camSize = 5f;
    [SerializeField] private GameObject scoring;

    public bool canZoom = true;

    private Camera camera;
    private Vector3 startPosition;
    private float targetSize;
    private Vector3 targetPosition;

    // panning
    private bool isPanning;
    private Vector3 lastMousePos;

    private bool wasPanelOpen = false;
    // private float savedSize;
    // private Vector3 savedPosition;

    [SerializeField] private float panRangeX = 1f;
    [SerializeField] private float panRangeY = 1.5f;

    void Awake()
    {
        camera = GetComponent<Camera>();
        startPosition = transform.position;
        targetSize = camera.orthographicSize;
        targetPosition = startPosition;
    }

    public void ResetZoom(){
        targetSize = maxZoom;
        targetPosition = startPosition;
        camera.orthographicSize = maxZoom;
        transform.position = startPosition;
        isPanning = false;

    }

    //reset camera
    public void MoveToPanel()
    {
        targetPosition = new Vector3(0, 1, -10);
        transform.position = targetPosition;
    }

    // Update is called once per frame
    void Update()
    {

        bool panelOpen = (scoring != null && scoring.activeSelf);

        if(panelOpen && !wasPanelOpen)
        {
            //Reset Camera Size
            targetSize = camSize;
            camera.orthographicSize = camSize;

            //Reset Camera Position
            targetPosition = startPosition;
            transform.position = startPosition;

            isPanning = false;
        }

        wasPanelOpen = panelOpen;

        if(canZoom && zoomArea != null && !panelOpen)
        {
            
            float scroll = Input.mouseScrollDelta.y;

            if(scroll != 0f)
            {
                Ray ray = camera.ScreenPointToRay(Input.mousePosition);
                if(zoomArea.Raycast(ray, out RaycastHit hit, 1000f))
                {
                    float oldSize = targetSize;
    
                   
                    targetSize = Mathf.Clamp(targetSize + scroll * zoomSpeed, minZoom, maxZoom);

                    // shifting target pos so the cursor point stays put
                    float x = (Input.mousePosition.x / Screen.width - 0.5f) * 2f * camera.aspect;
                    float y = (Input.mousePosition.y / Screen.height - 0.5f) * 2f;

                    targetPosition += (transform.right * x + transform.up * y) * (oldSize - targetSize);

                    if(targetSize >= maxZoom)
                    {
                        targetPosition = startPosition;
                    }

                }
            }

        }

        // lerp smoothing
        float t = 1f - Mathf.Exp(-lerpSmooth * Time.deltaTime);
        camera.orthographicSize = Mathf.Lerp(camera.orthographicSize, targetSize, t);
        transform.position = Vector3.Lerp(transform.position, targetPosition, t);

        // if(Mathf.Abs(camera.orthographicSize - targetSize) < 0.1f)
        // {
        //     camera.orthographicSize = targetSize;
        // }

        // if(Vector3.Distance(transform.position, targetPosition) < 0.1f)
        // {
        //     transform.position = targetPosition;
        // }

        // panning stuff

        if (Input.GetMouseButtonDown(0))
        {
            Ray panRay = camera.ScreenPointToRay(Input.mousePosition);
            isPanning = zoomArea.Raycast(panRay, out RaycastHit hit, 1000f);
            lastMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isPanning = false;
        }

        if(!panelOpen && isPanning && Input.GetMouseButton(0) && targetSize < maxZoom)
        {
            Vector3 delta = Input.mousePosition - lastMousePos;
            lastMousePos = Input.mousePosition;

            // converting screen pixels
            float worldPerPixel = (camera.orthographicSize * 2f)/Screen.height;
            targetPosition -= (transform.right * delta.x + transform.up * delta.y) * worldPerPixel;

            Vector3 center = zoomArea.bounds.center;
            targetPosition.x = Mathf.Clamp(targetPosition.x, center.x - panRangeX, center.x + panRangeX);
            targetPosition.y = Mathf.Clamp(targetPosition.y, startPosition.y - panRangeY, startPosition.y + panRangeY);

        }


        // old zoom no lerp

        // if (!canZoom) {
        //     return;
        // }

        // float scroll = Input.mouseScrollDelta.y;
        
        // if(scroll == 0f)
        // {
        //     return;
        // }

        // Ray ray = camera.ScreenPointToRay(Input.mousePosition);
        // if(!zoomArea.Raycast(ray, out RaycastHit hit, 1000f))
        // {
        //     return;
        // }

        // Vector3 beforeZoomPos = camera.ScreenToWorldPoint(Input.mousePosition);
        // camera.orthographicSize = Mathf.Clamp(camera.orthographicSize + scroll * zoomSpeed, minZoom, maxZoom);

        // Vector3 afterZoomPos = camera.ScreenToWorldPoint(Input.mousePosition);

        // Vector3 shift = beforeZoomPos - afterZoomPos;
        // shift.z = 0f;
        // transform.position += shift;

        // if(camera.orthographicSize >= maxZoom)
        // {
        //     transform.position = startPosition;
        // }
        
    }
}
