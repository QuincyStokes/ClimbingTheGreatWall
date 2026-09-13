using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableObject : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private Camera mainCamera;
    private Vector3 offset;
    private float zCoordinate;
    private Vector3 startPosition;

    private void Start()
    {
        mainCamera = Camera.main;
        startPosition = transform.position;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Capture the depth of the object relative to the camera
        zCoordinate = mainCamera.WorldToScreenPoint(transform.position).z;
        
        // Calculate offset so the object doesn't "jump" to its center
        offset = transform.position - GetMouseWorldPos(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Updates position only when a touch/drag movement is detected
        transform.position = GetMouseWorldPos(eventData.position) + offset;
    }

    private Vector3 GetMouseWorldPos(Vector2 screenPos)
    {
        // Convert the 2D screen position (Vector2) to 3D space using the saved Z depth
        Vector3 touchPoint = new Vector3(screenPos.x, screenPos.y, zCoordinate);
        return mainCamera.ScreenToWorldPoint(touchPoint);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.position = startPosition;
    }
}