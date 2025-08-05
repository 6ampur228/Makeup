using System;
using UnityEngine;

public class TapManager : MonoBehaviour
{
    public static TapManager Instance { get; private set; }

    public event Action<Item> ItemClicked;
    public event Action<ColorPicker> ColorPickerClicked;
    public event Action LoofahClicked;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            RaycastHit2D hit = GetRaycastHit();

            if (TryGetComponentFromHit(hit, out Item item))
                ItemClicked?.Invoke(item);
            else if (TryGetComponentFromHit(hit, out ColorPicker colorPicker))
                ColorPickerClicked?.Invoke(colorPicker);
            else if (TryGetComponentFromHit(hit, out Loofah loofah))
                LoofahClicked?.Invoke();
        }
    }

    private RaycastHit2D GetRaycastHit()
    {
        Vector3 clickPosition;

        if (Input.touchCount > 0)
            clickPosition = Input.GetTouch(0).position;
        else
            clickPosition = Input.mousePosition;

        RaycastHit2D hit = Physics2D.Raycast(
            Camera.main.ScreenToWorldPoint(clickPosition),
            Vector2.zero
        );

        return hit;
    }

    private bool TryGetComponentFromHit<T>(RaycastHit2D hit, out T component) where T : Component
    {
        component = null;

        if (hit.collider != null && hit.collider.TryGetComponent(out component))
            return true;

        return false;
    }
}
