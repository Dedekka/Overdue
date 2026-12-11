using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Video;
using Zenject;

public class TV : MonoBehaviour, ISloteble
{
    [SerializeField] private TVSlot _tvSlot;
    private TvManager _tvManager;
    private VideoPlayer _videoPlayer;
    private CheckerTvCassette _operatingChecker;
    private CassetteObject _cassetteObject;
    private PlayerInventory _playerInventory;
    private ControlGameAnalytics _controlGameAnalytics;
    public bool IsEmpty => _cassetteObject == null;
    public event Action<bool> OnStateInstallTv;

    [Inject]
    public void Construct(TvManager tvManager, ControlGameAnalytics controlGameAnalytics, CheckerTvCassette operatingChecker, PlayerInventory playerInventory)
    {
        _controlGameAnalytics = controlGameAnalytics;
        _playerInventory = playerInventory;
        _tvManager = tvManager;
        _operatingChecker = operatingChecker;
    }

    private void Awake()
    {
        _videoPlayer = GetComponent<VideoPlayer>();
        _tvManager.Initialization(_videoPlayer);
        _tvSlot.OnPlayCasset += OnPlayCasset;
        _tvSlot.OnEnterCursor += OnEnterCursor;
    }

    private void OnDisable()
    {
        _tvSlot.OnPlayCasset -= OnPlayCasset;
        _tvSlot.OnEnterCursor -= OnEnterCursor;
    }

    public void OnEnterCursor(bool isVisible)
    {
        if (isVisible)
        {
            if (_playerInventory.CheckActiveItem(this, out IItemble currentCassette))
            {
                _tvSlot.ControlVisible(isVisible);
            }
        }
        else
        {
            _tvSlot.ControlVisible(isVisible);
        }
    }

    private void OnPlayCasset()
    {
        if (!IsEmpty) { return; }
        if (_operatingChecker.CheckHand())
        {
            Install();
        }
    }

    public void OnLoadTv(CassetteObject tempcassette)
    {
        _tvSlot.gameObject.SetActive(false);
        _cassetteObject = tempcassette;
        tempcassette.OnPickUp += OnPickUp;
    }

    public int GetIdCassette()
    {
        return _cassetteObject== null ? -1: _cassetteObject.Id;
    }

    private void Install()
    {
        IItemble tempItem = _playerInventory.Install(this);

        if (tempItem is CassetteObject cassette)
        {
            bool isNull = _tvSlot.Install(cassette, out _cassetteObject);
            SubPickUp(isNull);
            _tvSlot.gameObject.SetActive(isNull);
            _controlGameAnalytics.VCREvent(cassette.Id);
        }
        else
        {
            Debug.LogError("ShelfSlot_CheckEmptySlot Not Found Present ");
        }
    }

    private void SubPickUp(bool isNull)
    {
        if (isNull) { return; }
        _cassetteObject.OnEndInstall += PlayTv;
        OnStateInstallTv?.Invoke(isNull);
        _cassetteObject.OnPickUp += OnPickUp;
    }

    private void OnPickUp(CassetteObject tempcassette)
    {
        tempcassette.OnPickUp -= OnPickUp;
        OnStateInstallTv?.Invoke(false);
        _tvSlot.gameObject.SetActive(true);
        _tvSlot.ControlVisible(true);
        _cassetteObject = null;
        _tvManager.StopPlay();
    }

    private void PlayTv()
    {
        _cassetteObject.OnEndInstall -= PlayTv;

        _tvManager.OnPlayCasset();
    }
}