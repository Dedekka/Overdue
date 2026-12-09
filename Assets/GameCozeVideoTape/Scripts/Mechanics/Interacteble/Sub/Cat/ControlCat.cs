using SaveLoadSystem;
using System;
using UnityEngine;
using Zenject;

public class ControlCat : IInitializable, IDisposable
{
    private Cat _cat;
    private CatHolder _catHolder;

    public ControlCat(CatHolder catHolder, Cat cat)
    {
        _catHolder = catHolder;
        _cat = cat; 
    }

    public void Initialize()
    {
        _catHolder.AddStateCat(_cat.gameObject.activeSelf);
        _catHolder.OnSave += OnSave;
        _catHolder.OnUpdateItems += OnUpdateItems;
    }

    public void Dispose()
    {
        _catHolder.OnSave -= OnSave;
        _catHolder.OnUpdateItems -= OnUpdateItems;
    }

    private void OnUpdateItems()
    {
        _cat.gameObject.SetActive(_catHolder.LoadedIsActive);
    }

    private void OnSave()
    {
        _catHolder.AddStateCat(_cat.gameObject.activeSelf);
    }
}
    