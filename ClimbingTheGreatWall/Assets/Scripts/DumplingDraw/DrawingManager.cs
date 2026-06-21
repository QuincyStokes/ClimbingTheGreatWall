using UnityEngine;
using UnityEngine.InputSystem; // Make sure to add this at the top!
using System.Collections.Generic;
using System;

public class MobileDrawingManager : MonoBehaviour
{
    [SerializeField] private GameObject linePrefab;
    
    [SerializeField] private float minDistanceBetweenPoints = 0.1f;

    [Header("Color Settings")]
    [SerializeField] private List<Color> colors;
    [SerializeField] private ColorButton colorButton;
    [SerializeField] private Transform colorButtonParent;

    private LineRenderer currentLineRenderer;
    private List<Vector2> linePoints = new List<Vector2>();
    private Camera mainCamera;
    private List<ColorButton> colorButtons = new();
    private Color currentColor;


    public event Action<ColorButton> OnAnyButtonPressed;

    void Start()
    {
        mainCamera = Camera.main;
        InitializeColorButtons();
        currentColor = colorButtons[0].color;
        colorButtons[0].Select();
    }

    void Update()
    {
        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return; 

        var touch = touchscreen.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            // Check if the touch ID is over a UI GameObject
            int pointerId = touch.touchId.ReadValue();
            if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(pointerId)) 
            {
                // Tapped UI, safely exit without starting a line
                return;
            }

            Debug.Log("Touch Started at: " + touch.position.ReadValue());
            StartDrawing(touch.position.ReadValue());
        }
        else if (touch.press.isPressed && currentLineRenderer != null)
        {
            Draw(touch.position.ReadValue());
        }
        else if (touch.press.wasReleasedThisFrame)
        {
            Debug.Log("Touch Ended");
            EndDrawing();
        }
    }

    // ... Keep the rest of your StartDrawing, Draw, EndDrawing, and AddPoint methods the same ...
    
    void StartDrawing(Vector2 screenPosition)
    {
        GameObject newLine = Instantiate(linePrefab, Vector3.zero, Quaternion.identity);
        currentLineRenderer = newLine.GetComponent<LineRenderer>();
        linePoints.Clear();
        currentLineRenderer.startColor = currentColor;
        currentLineRenderer.endColor= currentColor;

        Vector2 worldPos = GetWorldPosition(screenPosition);
        AddPoint(worldPos);
    }

    void Draw(Vector2 screenPosition)
    {
        Vector2 worldPos = GetWorldPosition(screenPosition);

        if (Vector2.Distance(worldPos, linePoints[linePoints.Count - 1]) > minDistanceBetweenPoints)
        {
            AddPoint(worldPos);
        }
    }

    void EndDrawing()
    {
        currentLineRenderer = null;
    }

    void AddPoint(Vector2 point)
    {
        linePoints.Add(point);
        currentLineRenderer.positionCount = linePoints.Count;
        currentLineRenderer.SetPosition(linePoints.Count - 1, new Vector3(point.x, point.y, 0f));
    }

    Vector2 GetWorldPosition(Vector2 screenPosition)
    {
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, mainCamera.nearClipPlane));
        return new Vector2(worldPos.x, worldPos.y);
    }

    private void InitializeColorButtons()
    {
        foreach(Color c in colors)
        {
            ColorButton cb = Instantiate(colorButton, colorButtonParent);
            cb.Initialize(c, this);
            cb.OnColorButtonPressed += HandleColorButtonPressed;
            colorButtons.Add(cb);
        }
    }

    private void HandleColorButtonPressed(ColorButton cb)
    {
        currentColor = cb.color;
        OnAnyButtonPressed?.Invoke(cb);
    }



    private void OnDestroy()
    {
        foreach(ColorButton cb in colorButtons)
        {
            cb.OnColorButtonPressed -= HandleColorButtonPressed;
        }
    }
}