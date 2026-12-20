using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;


public class ControlDecorPresent : IInitializable, IDisposable
{
    public Dictionary<int, bool> LoadPresents = new();
    //public List<LoadPresent> LoadPresents = new();

    private DecorPresentSystem _decorPresentSystem;
    private PresentHolder _presentHolder;
    private RealizerPresent _realizerPresent;
    public ControlDecorPresent(DecorPresentSystem decorPresentSystem, PresentHolder presentHolder, RealizerPresent realizerPresent)
    {
        _decorPresentSystem = decorPresentSystem;
        _presentHolder = presentHolder;
        _realizerPresent = realizerPresent;
    }

    public void Initialize()
    {
        _presentHolder.AddPresentEvent(LoadPresents);
        _presentHolder.OnSave += OnSave;
        _presentHolder.OnUpdateItems += OnUpdateItems;
        _decorPresentSystem.OnInstall += OnInstall;
    }

    public void Dispose()
    {
        _presentHolder.OnSave -= OnSave;
        _presentHolder.OnUpdateItems -= OnUpdateItems;
        _decorPresentSystem.OnInstall -= OnInstall;
    }


    private void OnUpdateItems()
    {
        LoadPresents = _presentHolder.LoadPresents;
        OnLoad();
    }

    private void OnSave()
    {
        FindPresentDrop();
        _presentHolder.AddPresentEvent(LoadPresents);
    }

    private void OnLoad()
    {
        bool isInstall;
        for (int i = 1; i < 10; i++)
        {
            if (LoadPresents.TryGetValue(i, out isInstall))
            {
                if (isInstall)
                {
                    // Мы должны активировать срагу установленый подарок в
                    // DecorPresentSystem
                    _decorPresentSystem.OnLoad(i);
                }
                else
                {
                    _realizerPresent.SetCallData(new PresentEvent()
                    {
                        IDCassette = 0,
                        IDPresent = i
                    });
                }
            }
        }
    }


    private void OnInstall(int idPresentEvent)
    {
        bool isInstall;
        if (LoadPresents.TryGetValue(idPresentEvent, out isInstall))
        {
            LoadPresents[idPresentEvent] = true;
        }
        else
        {
            if (isInstall)
            {
                Debug.LogError($"OnInstall, isInstall:{isInstall}");
            }
        }
    }

    private void FindPresentDrop()
    {
        var presentDrops = GameObject.FindObjectsByType<Present>(FindObjectsInactive.Include, FindObjectsSortMode.None).ToList();

        if (presentDrops == null) { return; }

        bool isInstall;
        for (int i = 0; i < presentDrops.Count; i++)
        {
            int idPresent = presentDrops[i].PresentSettings.IdPresent;
            if (LoadPresents.TryGetValue(idPresent, out isInstall))
            {
                Debug.LogWarning($"FindPresentDrop, ID:{idPresent}, isInstall:{isInstall}");
                continue;
            }
            else
            {
                LoadPresents.Add(idPresent, false);
            }
        }
    }
}