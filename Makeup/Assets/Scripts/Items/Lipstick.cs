using UnityEngine;
using DG.Tweening;

public class Lipstick : Item
{
    [SerializeField] private Color _color;
    [SerializeField] private SpriteRenderer _lips;
    [SerializeField] private float _useDuration;

    public override void Use()
    {
        _lips.DOColor(_color, _useDuration);
    }
}
