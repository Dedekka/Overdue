using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using Zenject;

public class DecorPresent : MonoBehaviour
{
    [SerializeField] private DecorSlot _decorSlot;
    public int IdItem { get; private set; }

    private DecorChecker _decorChecker;
    private SelectedItemEffect _selectedItemEffect;
    private DecorEffect _decorSlotEffect;

    public event Action<DecorPresent> OnInstall;

    [Inject]
    private void Construct(DecorChecker decorChecker, SelectedItemEffect selectedItemEffect, DecorEffect decorSlotEffect)
    {
        _decorChecker = decorChecker;
        _selectedItemEffect = selectedItemEffect;
        _decorSlotEffect = decorSlotEffect;
    }

    public void Initialization(int idItem)
    {
        _decorSlot.Initialization(_selectedItemEffect);

        IdItem = idItem;
        _decorSlot.OnInteract += OnInteract;
    }

    private void OnDisable()
    {
        _decorSlot.OnInteract -= OnInteract;
    }

    public void OnControlVisible(bool isVisible)
    {
        if (_decorChecker.CheckEmptyHand(isVisible, IdItem))
        {
            _decorSlot.ControlVisible(true);
        }
        else
        {
            _decorSlot.ControlVisible(false);
        }
    }

    public void OnLoad()
    {
        _decorSlot.ActiveSlot();
    }

    private void OnInteract()
    {
        //Debug.Log($"DecorPresent:{gameObject.name}, idItem:{IdItem}, OnInteract");
        if (_decorChecker.CheckEmptyHand(true, IdItem))
        {
            //Debug.Log($"DecorPresent:{gameObject.name}, _decorChecker.CheckEmptyHand true");

            ActiveItem().Forget();
        }
    }

    private async UniTaskVoid ActiveItem()
    {
        _decorSlot.ActiveSlot();
        _decorChecker.DestroyPresent();
        await _decorSlotEffect.ActiveEffect(_decorSlot.GetItem(), transform);
        OnInstall?.Invoke(this);
    }
}