using System;
using System.Collections.Generic;
using UnityEngine;

public class DecorPresentSystem : MonoBehaviour
{
    [SerializeField] private List<DataDecorSlot> _listDataDecorSlot;
    private DataDecorSlot _currentDataDecorSlot;
    //private DecorEffect _decorEffect;
    public event Action<int> OnInstall;

    //[Inject]
    //public void Construct(DecorEffect decorEffect)
    //{
    //    _decorEffect = decorEffect;
    //}

    private void Awake()
    {
        Initialization();
    }

    //private void Start()
    //{
    //    Initialization();
    //}

    private void OnDisable()
    {
        foreach (var shelf in _listDataDecorSlot)
        {
            if (shelf.DecorPresent == null) { return; }
            shelf.DecorPresent.OnInstall -= OnInstallDecor;
        }
    }

    public void ControlVisible(int id)
    {
        if (BlockActive(id)) { return; }
        FindDataDecorSlot(id);
    }

    public void OnLoad(int idPresentEvent)
    {
        DataDecorSlot dataDecorSlot = _listDataDecorSlot.Find((x) => x.IdItem == idPresentEvent);

        if (dataDecorSlot == null)
        {
            Debug.LogError($"DecorPresentSystem, OnLoad:{dataDecorSlot == null}");
            return;
        }
        dataDecorSlot.DecorPresent.OnLoad();
    }

    private void Initialization()
    {
        foreach (var shelf in _listDataDecorSlot)
        {
            if (shelf.DecorPresent == null) { continue; }

            //Debug.Log($"DecorPresentSystem -? {shelf.DecorPresent.gameObject.name}");
            shelf.DecorPresent.Initialization(shelf.IdItem);
            shelf.DecorPresent.OnInstall += OnInstallDecor;
        }
    }

    private void FindDataDecorSlot(int id)
    {
        if (id < 0)
        {
            HideDecor();
        }
        else
        {
            HideDecor();

            _currentDataDecorSlot = _listDataDecorSlot.Find((x) => x.IdItem == id);
            if (_currentDataDecorSlot == null || _currentDataDecorSlot.DecorPresent == null) { return; }
            _currentDataDecorSlot.DecorPresent.OnControlVisible(true);
        }
    }

    private void HideDecor()
    {
        if (_currentDataDecorSlot == null || _currentDataDecorSlot.DecorPresent == null) { return; }

        _currentDataDecorSlot.DecorPresent.OnControlVisible(false);
        _currentDataDecorSlot = null;

    }

    private bool BlockActive(int id)
    {
        bool isBlocked = false;

        if (_currentDataDecorSlot == null && id < 0) { isBlocked = true; }

        if (_currentDataDecorSlot != null)
        {
            if (_currentDataDecorSlot.IdItem == id) { isBlocked = true; }
        }
        return isBlocked;
    }

    private void OnInstallDecor(DecorPresent DecorPresent)
    {
        //_decorEffect.SetPosition(DecorPresent.transform);
        //_decorEffect.ActiveEffect();
        OnInstall?.Invoke(DecorPresent.IdItem);
    }

}

[Serializable]
public class DataDecorSlot
{
    public string Name;
    public DecorPresent DecorPresent;
    public int IdItem;
}