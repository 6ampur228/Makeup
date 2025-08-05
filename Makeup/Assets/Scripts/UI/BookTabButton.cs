using UnityEngine;
using UnityEngine.UI;

public class BookTabButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _selectedSprite;
    [SerializeField] private GameObject _page;

    private void Start()
    {
        _selectedSprite.SetActive(false);
        _page.SetActive(false);
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(Select);
        UIStaticEvents.AnotherTabButtonClicked += OnAnotherTabButtonClicked;
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(Select);
        UIStaticEvents.AnotherTabButtonClicked -= OnAnotherTabButtonClicked;
    }

    private void OnAnotherTabButtonClicked(BookTabButton caller)
    {
        if (caller != this)
            UnSelect();
    }

    private void Select()
    {
        _selectedSprite.SetActive(true);
        _page.SetActive(true);

        UIStaticEvents.CallAnotherTabButtonClicked(this);
    }

    private void UnSelect()
    {
        _selectedSprite.SetActive(false);
        _page.SetActive(false);
    }
}
