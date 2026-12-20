using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class ControlAudioItemDrop : IDisposable, IInitializable
{
    private AudioItemHolder _audioItemHolder;
    private List<AudioItemDrop> _audioItemDrops;
    private List<int> IdUpAudioItem = new();

    [Inject]
    public void Construct(AudioItemHolder audioItemHolder)
    {
        _audioItemHolder = audioItemHolder;
    }

    public void Initialize()
    {
        //Debug.Log("ControlAudioItemDrop, Initialize");
        _audioItemHolder.OnSave += OnSave;
        _audioItemHolder.OnUpdateItems += OnUpdateItems;
        FindAudioItemDrop();
        _audioItemHolder.AddAudioItem(IdUpAudioItem);
    }

    public void Dispose()
    {
        _audioItemHolder.OnSave -= OnSave;
        _audioItemHolder.OnUpdateItems -= OnUpdateItems;
        for (int i = 0; i < _audioItemDrops.Count; i++)
        {
            _audioItemDrops[i].OnUpAudioItem -= OnUpAudioItem;
        }
    }

    private void FindAudioItemDrop()
    {
        if (_audioItemDrops != null) { return; }
        //Debug.Log($"ControlAudioItemDrop, FindAudioItemDrop");
        _audioItemDrops = GameObject.FindObjectsByType<AudioItemDrop>(FindObjectsInactive.Include, FindObjectsSortMode.None).ToList();
        for (int i = 0; i < _audioItemDrops.Count; i++)
        {
            _audioItemDrops[i].OnUpAudioItem += OnUpAudioItem;
        }
    }

    private void OnUpAudioItem(AudioItemDrop AudioItemDrop)
    {
        AudioItemDrop.OnUpAudioItem -= OnUpAudioItem;
        if (UseAudioItem(AudioItemDrop.Id))
        {
            IdUpAudioItem.Add(AudioItemDrop.Id);
        }
    }

    private bool UseAudioItem(int idAudioItem)
    {
        bool isFirstUse = false;
        if (IdUpAudioItem.Exists((x) => x == idAudioItem))
        {
            Debug.Log($"Double add idGoalEvent:{idAudioItem}");
        }
        else
        {
            isFirstUse = true;
        }
        return isFirstUse;
    }

    private void OnUpdateItems()
    {
        IdUpAudioItem = _audioItemHolder.IdUpAudioItem;
        ActiveAudioItemDrop();
    }

    private void OnSave()
    {
        _audioItemHolder.AddAudioItem(IdUpAudioItem);
    }

    private void ActiveAudioItemDrop()
    {
        if (_audioItemDrops == null)
        {
            FindAudioItemDrop();
        }
        //Debug.Log($"ControlAudioItemDrop, ActiveAudioItemDrop");
        AudioItemDrop audioItemDrop;
        //Debug.Log($"IdUpAudioItem.Count, {IdUpAudioItem.Count}");
        foreach (var item in IdUpAudioItem)
        {
            //Debug.Log($"ControlAudioItemDrop, IdUpAudioItem, ID:{item}");
            //Debug.Log($"ControlAudioItemDrop, _audioItemDrops.Count:{_audioItemDrops.Count}");

            audioItemDrop = _audioItemDrops.Find((x) => x.Id == item);

            if (audioItemDrop == null) { return; }

            //Debug.Log($"ControlAudioItemDrop, ActiveAudioItemDrop, ID:{item}");
            audioItemDrop.ActiveAudioSlot();
        }
    }
}
