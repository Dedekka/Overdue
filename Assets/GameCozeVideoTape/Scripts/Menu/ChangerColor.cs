using TMPro;
using UnityEngine;

public class ChangerColor : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Color _disableColor;
    private SimpleButton mButton;
    private Color color;

    private void Awake()
    {
        mButton = GetComponent<SimpleButton>();
        mButton.OnDeactive += OnDeactive;
    }

    private void OnDestroy()
    {
        mButton.OnDeactive -= OnDeactive;
    }

    private void OnDeactive()
    {
        color = _text.color;
        _text.color = mButton.enabled ? color : _disableColor;
    }
}
