using UnityEngine;
using DG.Tweening;

public class Loofah : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _eyeShadow;
    [SerializeField] private SpriteRenderer _blush;
    [SerializeField] private SpriteRenderer _lips;
    [SerializeField] private Color _resetColor;

    private float _resetDuration = 1;

    private void OnEnable()
    {
        TapManager.Instance.LoofahClicked += OnLoofahClicked;
    }

    private void OnDisable()
    {
        TapManager.Instance.LoofahClicked -= OnLoofahClicked;
    }

    private void OnLoofahClicked()
    {
        Sequence resetSequence = DOTween.Sequence();

        resetSequence.Append(_eyeShadow.DOColor(_resetColor, _resetDuration))
                     .Join(_blush.DOColor(_resetColor, _resetDuration))
                     .Join(_lips.DOColor(_resetColor, _resetDuration));
    }
}
