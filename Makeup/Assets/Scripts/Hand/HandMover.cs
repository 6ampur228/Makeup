using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class HandMover : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private HandMoveAnimation _handMoveAnimation;

    private Item _currentPickedItem;
    private Vector3 _offset;
    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void OnEnable()
    {
        TapManager.Instance.ItemClicked += OnItemClicked;
        TapManager.Instance.ColorPickerClicked += OnColorPickerClicked;

        _handMoveAnimation.ItemPicked += OnItemPicked;
        _handMoveAnimation.ItemReturned += OnItemReturned;
        _handMoveAnimation.ItemAnimationUseStarted += OnItemAnimationUseStarted;
        _handMoveAnimation.ItemAnimationUseEnded += OnItemAnimationUseEnded;
    }

    private void OnDisable()
    {
        TapManager.Instance.ItemClicked -= OnItemClicked;
        TapManager.Instance.ColorPickerClicked -= OnColorPickerClicked;

        _handMoveAnimation.ItemPicked -= OnItemPicked;
        _handMoveAnimation.ItemReturned -= OnItemReturned;
        _handMoveAnimation.ItemAnimationUseStarted -= OnItemAnimationUseStarted;
        _handMoveAnimation.ItemAnimationUseEnded -= OnItemAnimationUseEnded;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_handMoveAnimation.CanDragDrop == false)
            return;

        Vector3 worldPoint = _camera.ScreenToWorldPoint(new Vector3(eventData.position.x, eventData.position.y, -_camera.transform.position.z));
        _offset = transform.position - worldPoint;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_handMoveAnimation.CanDragDrop == false)
            return;

        Vector3 worldPoint = _camera.ScreenToWorldPoint(new Vector3(eventData.position.x, eventData.position.y, -_camera.transform.position.z));
        transform.position = worldPoint + _offset;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_handMoveAnimation.CanDragDrop == false)
            return;

        if (_currentPickedItem != null)
        {
            if (_currentPickedItem.CanUse)
            {
                _handMoveAnimation.AnimateUsage(_currentPickedItem.UseCollider);
            }
            else
            {
                _handMoveAnimation.GoToPositionWithItem();
            }
        }
    }

    private void OnItemClicked(Item item) 
    {
        if(_currentPickedItem == null)
        {
            _handMoveAnimation.AnimatePickUp(item.transform);
        }
    }

    private void OnColorPickerClicked(ColorPicker colorPicker)
    {
        if(_currentPickedItem.TryGetComponent<IColorApplier>(out IColorApplier colorApplier))
        {
            _handMoveAnimation.GoToPosition(colorPicker.UseCollider.transform.position)
                              .OnComplete(() => colorApplier.ChangeColor(colorPicker.Color)
                                                            .OnComplete(() => _handMoveAnimation.GoToPositionWithItem()));
        }
    }

    private void OnItemPicked(Item item) => _currentPickedItem = item;
    private void OnItemReturned() => _currentPickedItem = null;
    private void OnItemAnimationUseStarted() => _currentPickedItem.Use();
    private void OnItemAnimationUseEnded()  => _handMoveAnimation.AnimateReturnItem(_currentPickedItem.transform, _currentPickedItem.DefaultPosition);
}
