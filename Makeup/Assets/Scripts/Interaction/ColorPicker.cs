using UnityEngine;

public class ColorPicker : MonoBehaviour
{
    [SerializeField] private Color _color;
    [SerializeField] private Collider2D _useCollider;

    public Color Color => _color;
    public Collider2D UseCollider => _useCollider;
}
