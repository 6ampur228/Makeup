using UnityEngine;
using DG.Tweening;

public class Brush : Item, IColorApplier
{
    [SerializeField] private SpriteRenderer _colorChangablePart;
    [SerializeField] private SpriteRenderer _blush;
    [SerializeField] private float _useDuration;

    private Color _currentColor;
    private float _partChangeColorDuration = 1;

    public override void Use()
    {
        if (_currentColor == null)
            return;

        _blush.DOColor(_currentColor, _useDuration);
    }

    public Tween ChangeColor(Color color)
    {
        _currentColor = color;

        return _colorChangablePart.DOColor(color, _partChangeColorDuration);
    }
}
