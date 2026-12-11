using System;
using UnityEngine;

public class SubGenreShelf : MonoBehaviour
{
    public BazeSlot[] ShelfSlot => _shelfSlot;
    [SerializeField] private BazeSlot[] _shelfSlot;
    private Rack _rack;
    private int _subGenreindex;

    public event Action<bool,bool> OnPickUp;

    private void OnDisable()
    {
        for (int i = 0; i < _shelfSlot.Length; i++)
        {
            _shelfSlot[i].OnChangeInstallState -= ChangeInstallState;
        }
    }

    public void Initialization(Rack rack, int subGenreindex)
    {
        _subGenreindex = subGenreindex;
        _rack = rack;
        Initialization();
    }

    public void ClearSlot()
    {
        foreach (var slot in _shelfSlot)
        {
            slot.ClearSlot();
        }
    }

    public void LoadSlot(bool _isCorrectInstall)
    {
        _rack.LoadSlot(_isCorrectInstall);
    }

    public bool CheckCorrectSlot(CassetteObject cassetteObject)
    {
        return _rack.CheckCorrectSlot(_subGenreindex, cassetteObject);
    }

    public virtual void Install(bool installState,bool correctState)
    {
        _rack.Install(installState);
        OnPickUp?.Invoke(installState, correctState);
    }

    private void Initialization()
    {
        int idSlot = 1;
        for (int i = 0; i < _shelfSlot.Length; i++)
        {
            _shelfSlot[i].Initialization(this, idSlot);
            SubChangeInstallState(_shelfSlot[i]);
            idSlot++;
        }
    }

    private void SubChangeInstallState(BazeSlot bazeSlot)
    {
        bazeSlot.OnChangeInstallState += ChangeInstallState;
    }

    private void ChangeInstallState(bool installState, bool correctState)
    {
        OnPickUp?.Invoke(installState, correctState);
    }
}