using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController instance; 

    [Header("Objetivos")]
    public Transform target; 
    public Transform defaultTarget; // Aquí arrastraremos el Sol
    public float defaultZoom = 50f; // Distancia a la que miraremos el Sol

    [Header("Ajustes de Velocidad")]
    public float rotationSpeed = 5f;
    public float zoomSpeed = 15f;
    public float minZoom = 1.5f; 
    public float maxZoom = 150f;
    public float smoothSpeed = 2f; // ¡Antes era 5! Al bajarlo a 2, el viaje es mucho más cinematográfico

    private float currentZoom = 40f;
    private float currentX = 0f;
    private float currentY = 0f;

    void Awake()
    {
        instance = this; 
    }

    void Start()
    {
        // Al arrancar el juego, nos aseguramos de enfocar al Sol directamente
        if(defaultTarget != null)
        {
            ResetCamera();
        }
    }

    void LateUpdate() 
    {
        if (target == null) return;

        // 1. Rotación
        if (Input.GetMouseButton(1)) 
        {
            currentX += Input.GetAxis("Mouse X") * rotationSpeed;
            currentY -= Input.GetAxis("Mouse Y") * rotationSpeed;
            currentY = Mathf.Clamp(currentY, -89f, 89f);
        }

        // 2. Zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            currentZoom -= scroll * zoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        }

        // 3. Viaje suave (Lerp)
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 desiredPosition = target.position - (rotation * Vector3.forward * currentZoom);

        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);
        transform.LookAt(target);
    }

    public void FocusOnPlanet(Transform newTarget, float newZoom)
    {
        target = newTarget;
        currentZoom = newZoom;
    }

    // ¡NUEVA FUNCIÓN! Esta la llamaremos desde el botón de la "X"
    public void ResetCamera()
    {
        if (defaultTarget != null)
        {
            FocusOnPlanet(defaultTarget, defaultZoom);
        }
    }
}