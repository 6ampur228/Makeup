using UnityEngine;
using DG.Tweening;

public class Cream : Item
{
    [SerializeField] private SpriteRenderer _acneRenderer;
    [SerializeField] private float _duration;

    public override void Use()
    {
        _acneRenderer.DOFade(0, _duration);
    }
}
