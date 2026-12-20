using DG.Tweening;
using System;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class CassetteObject : BazeInteracteble, IItemble
{
    public int Id => _id;
    //public bool IsOpera => _isOpera;
    public Rigidbody Rigidbody => _rigidbody;
    public Collider Collider => _stateItem.Collider;
    public ItemSettings ItemSettings => _itemSettings;
    public CassetteEffects CassetteEffects => _cassetteEffects;

    public Transform _body { get => transform; }

    [SerializeField] private int _id;
    private ItemSettings _itemSettings;
    private PickUpItem _pickUpItem;
    private StateItem _stateItem;
    private InstallItem _installItem;

    private Rigidbody _rigidbody;
    private ManagerCassette _managerCassette;

    private CassetteEffects _cassetteEffects;

    public Action<CassetteObject> OnPickUp;
    public event Action OnDrop;
    public event Action OnEndInstall;

    [Inject]
    private void Construct(PickUpItem PickUpItem, InstallItem installItem, ManagerCassette managerCassette, StateItem stateItem, CassetteEffects cassetteEffects)
    {
        _stateItem = stateItem;
        _pickUpItem = PickUpItem;
        _installItem = installItem;
        _managerCassette = managerCassette;
        _cassetteEffects = cassetteEffects;

    }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        _managerCassette.AddCassette(this);
        _pickUpItem.SetBody(this);
        _installItem.SetBody(this);
        _stateItem.Initialization(this, _rigidbody);
        _cassetteEffects.Initialization(meshRenderer);
        _isShowPanelUse = true;
    }

    #region Testing
    public void SetId(int id)
    {
        _id = id;
    }

    #endregion

    public void SetSettings(ItemSettings itemSettings)
    {
        _itemSettings = itemSettings;
    }

    public void SetLanguage(string nameTitle)
    {
        Description = nameTitle;
    }

    //public void SetOpera()
    //{
    //    _isOpera = true;
    //}

    public void OffInteracteble()
    {
        _isShowPanelUse = false;
        _stateItem.OffInteracteble();
    }

    public void Drop()
    {
        OnDrop?.Invoke();
        _pickUpItem.StopMove();
        _stateItem.Drop();
        _cassetteEffects.SetSettings(StateInstal.None);
    }

    public void OnFixed()
    {
        _stateItem.OnFixed();
    }

    public void Scroll(Transform transform)
    {
        _pickUpItem.StopMove();
        _pickUpItem.Scroll(transform);
    }

    public void Install(Transform transform, Ease Ease, float _time, StateInstal stateInstal)
    {
        _pickUpItem.StopMove();
        _installItem.Install(transform, Ease, _time, EndInstall);
        _cassetteEffects.SetSettings(stateInstal);
    }

    public override void EnterCursor(bool isVisible)
    {
        _cassetteEffects.ControlSelectedOutline(isVisible);
    }

    private void EndInstall()
    {
        _stateItem.Install();
        _cassetteEffects.Install();
        OnEndInstall?.Invoke();
    }

    protected override void Interact()
    {
        if (_stateItem.IsHandSlot) { return; }

        if (_pickUpItem.CheckFreeSlot())
        {
            _cassetteEffects.ClearEffects();
            _stateItem.ControlHand(true);
            OnPickUp?.Invoke(this);
            _stateItem.Control(false);
        }
    }
}