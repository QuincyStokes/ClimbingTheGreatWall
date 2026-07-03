using System;
using UnityEngine;
using UnityEngine.UI;

public class ColorButton : MonoBehaviour
{
    [HideInInspector] public Color color;
    [SerializeField] private Image buttonImage;
    [SerializeField] private Image borderImage;
    [SerializeField] private Color selectedColor;
    [SerializeField] private Color deselectedColor;
    private MobileDrawingManager _dm;

    public bool IsEraser { get; private set; }

    public event Action<ColorButton> OnColorButtonPressed;

    public void Select()
    {
        OnColorButtonPressed?.Invoke(this);
        borderImage.color = selectedColor;
    }

    public void Deselect()
    {
        borderImage.color = deselectedColor;
    }

    public void Initialize(Color c, MobileDrawingManager dm)
    {
        color = c;
        buttonImage.color= c;
        _dm = dm;
        _dm.OnAnyButtonPressed += HandleAnyButtonPressed;
    }

    public void InitializeEraser(Sprite icon, MobileDrawingManager dm)
    {
        IsEraser = true;
        if (icon != null) buttonImage.sprite = icon;
        buttonImage.color = Color.white; // show the icon at its true colors
        _dm = dm;
        _dm.OnAnyButtonPressed += HandleAnyButtonPressed;
    }

    private void HandleAnyButtonPressed(ColorButton cb)
    {
        if(cb != this)
        {
            Deselect();
        }
    }
    
    private void OnDestroy()
    {
        _dm.OnAnyButtonPressed -= HandleAnyButtonPressed;
    }
}
