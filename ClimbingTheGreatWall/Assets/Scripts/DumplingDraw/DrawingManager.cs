using UnityEngine;
using UnityEngine.InputSystem; 
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MobileDrawingManager : MonoBehaviour
{
    [SerializeField] private GameObject linePrefab;
    
    [SerializeField] private float minDistanceBetweenPoints = 0.1f;

    [Header("Color Settings")]
    [SerializeField] private List<Color> colors;
    [SerializeField] private ColorButton colorButton;
    [SerializeField] private Transform colorButtonParent;

    [Header("Eraser Settings")]
    [SerializeField] private Sprite eraserIcon;
    [Tooltip("World-space radius used to detect which stroke the eraser is touching. Defaults to the brush (line) width if left at 0.")]
    [SerializeField] private float eraseRadius = 0f;

    [Header("Drawing Image Settings")]
    [SerializeField] private Image drawingImage1;
    [SerializeField] private Image drawingImage2;
    [SerializeField] private List<DrawingCategory> drawingSprites;

    [Header("Category Selection")]
    [SerializeField] private GameObject categoryScreen;
    [SerializeField] private GameObject level1;
    private Sprite currentDrawingSprite;

    private LineRenderer currentLineRenderer;
    private List<Vector2> linePoints = new List<Vector2>();
    private Camera mainCamera;
    private List<ColorButton> colorButtons = new();
    private List<LineRenderer> strokes = new();
    private Color currentColor;
    private bool isErasing;
    private int drawCategoryIndex;

    

    [Header("SFX Settings")]
    [SerializeField] private AudioClip drawingClip;
    [SerializeField] [Range(0f, 1f)] private float volume = 0.5f;


    //* ----- Events ------ */
    public static Action<string> OnDumplingDrawCompleted;
    public event Action<ColorButton> OnAnyButtonPressed;
    

    void Start()
    {
        mainCamera = Camera.main;

        // Default the erase radius to the brush width so the eraser hit area matches the line.
        if (eraseRadius <= 0f && linePrefab != null)
        {
            LineRenderer prefabLine = linePrefab.GetComponent<LineRenderer>();
            if (prefabLine != null) eraseRadius = prefabLine.startWidth;
        }

        InitializeColorButtons();
        currentColor = colorButtons[0].color;
        colorButtons[0].Select();

        SelectRandomDrawing();
    }

    void Update()
    {
        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return; 

        var touch = touchscreen.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            Vector2 pressPos = touch.position.ReadValue();
            int pointerId = touch.touchId.ReadValue();
            bool overUI = UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(pointerId);
            bool insideArea = IsInsideDrawable(pressPos);

            // The drawable surface is itself a UI Graphic, so a tap on it reports overUI=true.
            // Only treat the tap as a UI interaction (e.g. a control button) when it lands
            // OUTSIDE the drawable area; taps inside the area are meant for drawing.
            if (overUI && !insideArea)
            {
                return;
            }

            if (isErasing)
                Erase(pressPos);
            else
                StartDrawing(pressPos);
        }
        else if (touch.press.isPressed)
        {
            if (isErasing)
                Erase(touch.position.ReadValue());
            else if (currentLineRenderer != null)
                Draw(touch.position.ReadValue());
        }
        else if (touch.press.wasReleasedThisFrame)
        {
            EndDrawing();
        }
    }

    void StartDrawing(Vector2 screenPosition)
    {
        // Can't start a stroke outside the drawable area.
        if (!IsInsideDrawable(screenPosition)) return;
        AudioManager.Instance.StartDrawingSFX(drawingClip, volume);

        GameObject newLine = Instantiate(linePrefab, Vector3.zero, Quaternion.identity);
        currentLineRenderer = newLine.GetComponent<LineRenderer>();
        strokes.Add(currentLineRenderer);
        linePoints.Clear();
        currentLineRenderer.startColor = currentColor;
        currentLineRenderer.endColor= currentColor;

        AddPoint(GetWorldPosition(screenPosition));
    }

    void Draw(Vector2 screenPosition)
    {
        // Leaving the drawable area ends the stroke; the player must press again inside to continue.
        if (!IsInsideDrawable(screenPosition))
        {
            EndDrawing();
            return;
        }

        Vector2 worldPos = GetWorldPosition(screenPosition);

        if (Vector2.Distance(worldPos, linePoints[linePoints.Count - 1]) > minDistanceBetweenPoints)
        {
            AddPoint(worldPos);
        }
    }

    // Containment is tested in screen space, matching the UI rect of the drawable area.
    private bool IsInsideDrawable(Vector2 screenPosition)
    {
        DrawableSurface surface = DrawableSurface.Active;
        // No active surface (e.g. menu/sandbox) means draw freely.
        return surface == null || surface.ContainsScreenPoint(screenPosition);
    }

    void EndDrawing()
    {
        AudioManager.Instance.PauseDrawingSFX();
        currentLineRenderer = null;
    }

    /// <summary>
    /// Destroys every stroke on the canvas and resets any in-progress drawing.
    /// Call this when switching levels to wipe the screen.
    /// </summary>
    public void ClearDrawings()
    {
        foreach (LineRenderer lr in strokes)
        {
            if (lr != null) Destroy(lr.gameObject);
        }
        strokes.Clear();

        // Abandon any stroke that was mid-draw.
        currentLineRenderer = null;
        linePoints.Clear();
    }

    void Erase(Vector2 screenPosition)
    {
        Vector2 worldPos = GetWorldPosition(screenPosition);

        // Iterate backwards so we can remove destroyed strokes safely.
        for (int i = strokes.Count - 1; i >= 0; i--)
        {
            LineRenderer lr = strokes[i];
            if (lr == null)
            {
                strokes.RemoveAt(i);
                continue;
            }

            if (IsTouchingLine(worldPos, lr))
            {
                Destroy(lr.gameObject);
                strokes.RemoveAt(i);
            }
        }
    }

    private bool IsTouchingLine(Vector2 worldPos, LineRenderer lr)
    {
        int count = lr.positionCount;
        if (count == 0) return false;
        if (count == 1) return Vector2.Distance(worldPos, lr.GetPosition(0)) <= eraseRadius;

        for (int i = 0; i < count - 1; i++)
        {
            Vector2 a = lr.GetPosition(i);
            Vector2 b = lr.GetPosition(i + 1);
            if (DistanceToSegment(worldPos, a, b) <= eraseRadius) return true;
        }
        return false;
    }

    private float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float sqrLen = ab.sqrMagnitude;
        if (sqrLen < Mathf.Epsilon) return Vector2.Distance(p, a);

        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / sqrLen);
        return Vector2.Distance(p, a + t * ab);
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

        // Append the eraser as the last entry in the same list.
        ColorButton eraser = Instantiate(colorButton, colorButtonParent);
        eraser.InitializeEraser(eraserIcon, this);
        eraser.OnColorButtonPressed += HandleColorButtonPressed;
        colorButtons.Add(eraser);
    }

    private void HandleColorButtonPressed(ColorButton cb)
    {
        isErasing = cb.IsEraser;
        if (!isErasing)
        {
            currentColor = cb.color;
        }
        OnAnyButtonPressed?.Invoke(cb);
    }

    private void SelectRandomDrawing()
    {
        currentDrawingSprite = drawingSprites[drawCategoryIndex].sprites[UnityEngine.Random.Range(0, drawingSprites[drawCategoryIndex].sprites.Count)];
        drawingImage1.sprite = currentDrawingSprite;
        drawingImage2.sprite = currentDrawingSprite;
    }

    public void SelectCategory(int categoryNum)
    {
        Debug.Log($"Category is now  {categoryNum}");
        drawCategoryIndex = categoryNum;    
        SelectRandomDrawing();
        categoryScreen.SetActive(false);
        level1.SetActive(true);
    }
    


    private void OnDestroy()
    {
        foreach(ColorButton cb in colorButtons)
        {
            cb.OnColorButtonPressed -= HandleColorButtonPressed;
        }
        if(AudioManager.Instance != null)
            AudioManager.Instance.StopDrawingSFX();
    }

    public void ReturnToMainMenu()
    {
        OnDumplingDrawCompleted?.Invoke("Times_Dumpling_Draw_Completed");
        SceneManager.LoadScene("MainMenu");
    }




}
[System.Serializable]
public struct DrawingCategory
{
    public string categoryName;
    public int categoryNum;
    public List<Sprite> sprites;
}