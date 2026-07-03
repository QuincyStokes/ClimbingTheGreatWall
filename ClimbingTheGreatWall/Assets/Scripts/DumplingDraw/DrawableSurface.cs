using UnityEngine;

/// <summary>
/// Marks a UI area as drawable. Attach to a level object whose RectTransform
/// describes the allowed region. The currently enabled surface registers itself
/// as <see cref="Active"/>, so the DrawingManager can query it without any
/// per-level inspector wiring. Enabling/disabling a level object automatically
/// swaps which surface is active.
///
/// Containment is tested in screen space (where both the touch and the UI rect
/// live), which keeps it correct regardless of canvas render mode.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class DrawableSurface : MonoBehaviour
{
    /// <summary>The drawable surface that is currently enabled, or null if none.</summary>
    public static DrawableSurface Active { get; private set; }

    private RectTransform _rect;
    private Canvas _canvas;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();
    }

    private void OnEnable()
    {
        Active = this;
    }

    private void OnDisable()
    {
        if (Active == this) Active = null;
    }

    /// <summary>True if the given screen-space point lies inside this surface's rect.</summary>
    public bool ContainsScreenPoint(Vector2 screenPoint)
    {
        // Overlay canvases use a null camera; camera/world-space canvases use the canvas camera.
        Camera cam = (_canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? _canvas.worldCamera
            : null;

        return RectTransformUtility.RectangleContainsScreenPoint(_rect, screenPoint, cam);
    }
}
