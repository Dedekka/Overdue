using System;
using UnityEngine;
using Zenject;

public class BazeSlot : MonoBehaviour, ISloteble
{
    public int IdInstallCassette => _cassetteObject.Id;
    public bool IsEmpty => _cassetteObject == null;
    public int IdSlot => _idSlot;
    public bool IsCorrectInstall => _isCorrectInstall;
    [SerializeField] protected ContentSlot _slot;
    protected SubGenreShelf _subGenreShelf;
    protected PlayerInventory _playerInventory;
    [SerializeField] protected CassetteObject _cassetteObject;
    protected ShelfSlotSettings _settings;
    protected int _idSlot;
    protected bool _isCorrectInstall;

    public event Action<bool, bool> OnChangeInstallState;

    [Inject]
    public void Construct(ShelfSlotSettings settings, PlayerInventory playerInventory)
    {
        _playerInventory = playerInventory;
        _settings = settings;
        _isCorrectInstall = false;
    }

    public void SetContentSlot(ContentSlot contentSlot)
    {
        _slot = contentSlot;
    }

    private void OnEnable()
    {
        _slot.OnInteract += CheckEmptySlot;
        _slot.OnEnterCursor += CheckEmptyHand;
    }

    private void OnDisable()
    {
        _slot.OnInteract -= CheckEmptySlot;
        _slot.OnEnterCursor -= CheckEmptyHand;
    }

    public void Load(CassetteObject cassetteObject)
    {
        _cassetteObject = cassetteObject;
        //Debug.Log($"BazeSlot, Load:{_cassetteObject.Id}");
        SubPickUp(false);
        _slot.gameObject.SetActive(false);
        _isCorrectInstall = _subGenreShelf.CheckCorrectSlot(_cassetteObject);
        _subGenreShelf.LoadSlot(_isCorrectInstall);
    }

    public void Initialization(SubGenreShelf subGenreShelf, int idSlot)
    {
        _subGenreShelf = subGenreShelf;
        _idSlot = idSlot;
    }

    public void ClearSlot()
    {
        _slot.gameObject.SetActive(true);
        _isCorrectInstall = false;
        _cassetteObject = null;
    }

    protected virtual void CheckEmptySlot(CassetteObject currentCassette)
    {
        if (!IsEmpty) { return; }

        if (_subGenreShelf.CheckCorrectSlot(currentCassette))
        {
            _slot.SetSettings(_settings.EaseSuccess, _settings.TimeSuccess, StateInstal.SuccessInstall);
            _isCorrectInstall = true;
        }
        else
        {
            _slot.SetSettings(_settings.EaseNothing, _settings.TimeNothing, StateInstal.Nothing);
            _isCorrectInstall = false;
        }
        _subGenreShelf.Install(_isCorrectInstall, true);
        IItemble tempItem = _playerInventory.Install(this);

        if (tempItem is CassetteObject cassette)
        {
            bool isNull = _slot.Install(cassette, out _cassetteObject);
            SubPickUp(isNull);
            _slot.gameObject.SetActive(isNull);
        }
        else
        {
            Debug.LogError("ShelfSlot_CheckEmptySlot Not Found Present ");
        }
    }

    private void CheckEmptyHand(bool isHandCassette)
    {
        if (isHandCassette)
        {
            if (_playerInventory.CheckActiveItem(this, out IItemble currentCassette))
            {
                _slot.ControlVisible(isHandCassette);
            }
        }
        else
        {
            _slot.ControlVisible(isHandCassette);
        }
    }

    protected void SubPickUp(bool isNull)
    {
        if (isNull) { return; }

        _cassetteObject.OnPickUp += OnPickUp;
    }

    private void OnPickUp(CassetteObject tempcassette)
    {
        tempcassette.OnPickUp -= OnPickUp;
        OnChangeInstallState?.Invoke(_isCorrectInstall, false);
        _slot.gameObject.SetActive(true);
        _isCorrectInstall = false;
        _cassetteObject = null;
    }
}