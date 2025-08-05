using UnityEngine;
using DG.Tweening;
using System;

public class HandMoveAnimation : MonoBehaviour
{
    [SerializeField] private Transform _startTransform;
    [SerializeField] private Transform _defaultPositionWithItem;
    [SerializeField] private GameObject _handGuide;

    [SerializeField] private float _durationAnimation;
    [SerializeField] private float _oneMovementUseDuration;

    private Transform _itemParent;
    private bool _canDragDrop = false;

    public event Action<Item> ItemPicked;
    public event Action ItemAnimationUseStarted;
    public event Action ItemAnimationUseEnded;
    public event Action ItemReturned;

    public bool CanDragDrop => _canDragDrop;

    private void Start()
    {
        _handGuide.transform.position = _startTransform.position;
    }

    public void GoToStartPosition() => GoToPosition(_startTransform.position);

    public void AnimatePickUp(Transform transform)
    {
        _itemParent = transform.parent;

        Sequence animateSeq = DOTween.Sequence();

        animateSeq.Append(GoToPosition(transform.position))
                  .AppendCallback(() =>
                  {
                      transform.SetParent(this.transform);
                  })
                  .Append(GoToPosition(_defaultPositionWithItem.position));

        animateSeq.OnComplete(() => _canDragDrop = true);

        ItemPicked?.Invoke(transform.GetComponent<Item>());
    }

    public void AnimateReturnItem(Transform item, Vector3 position)
    {
        _canDragDrop = false;

        Sequence animateSeq = DOTween.Sequence();

        animateSeq.Append(GoToPosition(position))
                  .AppendCallback(() =>
                  {
                      item.SetParent(_itemParent);
                  })
                  .Append(GoToPosition(_startTransform.position));

        animateSeq.OnComplete(() => ItemReturned?.Invoke());
    }

    public void AnimateUsage(Collider2D useCollider)
    {
        Vector3 colliderPosition = useCollider.transform.position;
        float firstX = useCollider.bounds.min.x;
        float secondX = useCollider.bounds.max.x;

        _canDragDrop = false;

        Sequence animateSeq = DOTween.Sequence();
        animateSeq.Append(GoToPosition(colliderPosition));
        animateSeq.AppendCallback(() => ItemAnimationUseStarted?.Invoke());

        for (int i = 0; i < 2; i++)
        {     
            animateSeq.Append(_handGuide.transform.DOMoveX(firstX, _oneMovementUseDuration)).SetEase(Ease.Linear);
            animateSeq.Append(_handGuide.transform.DOMoveX(secondX, _oneMovementUseDuration)).SetEase(Ease.Linear);
        }

        animateSeq.OnComplete(() =>  ItemAnimationUseEnded?.Invoke());
    }

    public void GoToPositionWithItem()
    {
        GoToPosition(_defaultPositionWithItem.position);
    }

    public Tween GoToPosition(Vector3 position)
    {
        return _handGuide.transform.DOMove(position, _durationAnimation).SetEase(Ease.Linear);
    }
}
