using UnityEngine;

public abstract class Item : MonoBehaviour
{
    [SerializeField] private Collider2D _useCollider;

    private Vector3 _defaultPosition;
    private bool _canUse;

    public Collider2D UseCollider => _useCollider;
    public Vector3 DefaultPosition => _defaultPosition;
    public bool CanUse => _canUse;

    private void Start()
    {
        _defaultPosition = transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        _canUse = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        _canUse = false;
    }

    public abstract void Use();
}
