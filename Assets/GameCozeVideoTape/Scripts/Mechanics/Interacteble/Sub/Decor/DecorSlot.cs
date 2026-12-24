using System;
using UnityEngine;
using Zenject;

public class DecorSlot : BazeInteracteble
{
    //[SerializeField] private Material _decorMaterial;
    [SerializeField] private DecorRender _decorRender;
    public event Action<bool> OnChangeShowPanel;
    private bool _isActiveSlot = false;


    [Inject(Id = "SlotMaterial")] private Material _slotMaterial;

    public event Action OnInteract;

    //private void Awake()
    //{
    //    //_decorRender.SetMaterial(_slotMaterial);
    //}

    protected override void Interact()
    {
        Debug.Log($"DecorSlot:{gameObject.name}, Interact");
        OnInteract?.Invoke();
    }

    public GameObject GetItem()
    {
      return  _decorRender.Item;
    }

    public void Initialization(SelectedItemEffect selectedItemEffect)
    {
        _decorRender.Initialization(selectedItemEffect);
        _decorRender.SetMaterial(_slotMaterial);
    }

    public void ActiveSlot()
    {
        _decorRender.ActiveDecor();
        gameObject.SetActive(false);
        _isActiveSlot = true;
    }

    public void ControlVisible(bool isVisible)
    {
        // Decor Render - отображает зеленое место под модель
        if (_isActiveSlot) { return; }
        _decorRender.VisibleSlot(isVisible);
        _isShowPanelUse = isVisible;
        OnChangeShowPanel?.Invoke(_isShowPanelUse);
        //_item.SetActive(isVisible);
    }

    //public override void EnterCursor(bool isVisible)
    //{
    //    if (_isActiveSlot) { return; }
    //    OnEnterCursor?.Invoke(isVisible);
    //}
}