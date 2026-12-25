using UnityEngine;

public class ControllerMultyTrigger : MonoBehaviour
{
    private DecorSlot _decorSlot;
    private DecorMultyTrigger[] _decorMultyTrigger;

    private void Awake()
    {
        _decorSlot = GetComponent<DecorSlot>();
        _decorMultyTrigger = GetComponentsInChildren<DecorMultyTrigger>();
    }

    private void Start()
    {
        Initialization();
    }

    private void OnDisable()
    {
        _decorSlot.OnChangeShowPanel -= OnChangeShowPanel;
    }

    private void Initialization()
    {
        if (_decorSlot == null)
        {
            Debug.LogError($"ControllerMultyTrigger NOT FOUND DecorSlot, Item:{gameObject.name}");
            return;
        }
        foreach (var trigger in _decorMultyTrigger)
        {
            trigger.Initialization(_decorSlot);
        }

        _decorSlot.OnChangeShowPanel += OnChangeShowPanel;
    }

    private void OnChangeShowPanel(bool IsShowPanelUse)
    {
        foreach (var item in _decorMultyTrigger)
        {
            item.IsShowPanelUse = IsShowPanelUse;
        }
    }
}
