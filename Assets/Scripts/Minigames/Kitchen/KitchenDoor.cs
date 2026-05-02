using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Two-state cabinet door. Children named "closed" and "opened" each have a
/// Button + SpriteRenderer; clicking either flips the visible state.
/// </summary>
[DisallowMultipleComponent]
public class KitchenDoor : MonoBehaviour
{
    [SerializeField] private bool startOpen = false;

    private GameObject _closed;
    private GameObject _opened;

    private void Awake()
    {
        _closed = transform.Find("closed")?.gameObject;
        _opened = transform.Find("opened")?.gameObject;

        WireButton(_closed, open: true);
        WireButton(_opened, open: false);

        SetOpen(startOpen);
    }

    private void WireButton(GameObject go, bool open)
    {
        if (go == null) return;
        var btn = go.GetComponent<Button>();
        if (btn == null) return;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => SetOpen(open));
    }

    public void Toggle() => SetOpen(_closed != null && _closed.activeSelf);

    public void SetOpen(bool open)
    {
        if (_closed != null) _closed.SetActive(!open);
        if (_opened != null) _opened.SetActive(open);
    }
}
