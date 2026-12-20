using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

[SelectionBase]
public abstract class Rack : MonoBehaviour
{
    public Genre Genre => _genre;
    public List<DataShelf> SubGenreShelfs => _subGenreShelfs;
    public int CountSuccessInstall => _countSuccessInstall;
    [SerializeField] protected Genre _genre;
    [SerializeField] private List<DataShelf> _subGenreShelfs;
    private SubGenreAchievement _subGenreAchievement;
    private ManagerRack _managerRack;
    [SerializeField] private int _countSuccessInstall;
    public event Action OnChanheCountSuccessInstall;
    public event Action OnClearGarland;

    public Action<bool> OnInstallState;

    [Inject]
    private void Construct(ManagerRack managerRack, SubGenreAchievement subGenreAchievement)
    {
        _managerRack = managerRack;
        _subGenreAchievement = subGenreAchievement;
    }

    private void Awake()
    {
        _managerRack.AddRack(this);
        Initialization();
    }

    private void OnDisable()
    {
        _subGenreAchievement.Dispose();
        foreach (var shelf in _subGenreShelfs)
        {
            shelf.SubGenreShelfs.OnPickUp -= ChangeInstallState;
        }
    }

    public virtual bool CheckCorrectSlot(int subGenreindex, CassetteObject cassetteObject)
    {
        ItemSettings ItemSettings = cassetteObject.ItemSettings;
        bool installState = ItemSettings.IdGenre == (int)_genre && subGenreindex == ItemSettings.IdSubGenre;
        return installState;
    }

    public void LoadSlot(bool _isCorrectInstall)
    {
        if (!_isCorrectInstall) { return; }
        _countSuccessInstall++;
    }

    public void UpdateCountSuccessInstall()
    {
        OnClearGarland?.Invoke();
    }

    public void ClearCountSuccessInstall()
    {
        _countSuccessInstall = 0;
        foreach (var shelf in _subGenreShelfs)
        {
            if (shelf.SubGenreShelfs == null) { return; }
            shelf.SubGenreShelfs.ClearSlot();
        }
    }

    public virtual void Install(bool installState)
    {
        OnChangeState(installState);
    }

    protected void OnChangeState(bool installState)
    {
        OnInstallState?.Invoke(installState);
    }

    private void Initialization()
    {
        foreach (var shelf in _subGenreShelfs)
        {
            if (shelf.SubGenreShelfs == null) { return; }
            shelf.SubGenreShelfs.Initialization(this, shelf.SubGenreindex);
            SubChangeInstallState(shelf.SubGenreShelfs);
        }
        _subGenreAchievement.Initialization(this);
    }

    private void SubChangeInstallState(SubGenreShelf subGenreShelf)
    {
        subGenreShelf.OnPickUp += ChangeInstallState;
    }

    private void ChangeInstallState(bool installState, bool correctState)
    {
        if (!installState) { return; }

        _countSuccessInstall = correctState ? _countSuccessInstall + 1
        : _countSuccessInstall > 0 ? _countSuccessInstall - 1 : 0;
        OnChanheCountSuccessInstall?.Invoke();
    }
}

[Serializable]
public class DataShelf
{
    public int SubGenreindex;
    public SubGenreShelf SubGenreShelfs;
}