using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ManagerRack : IInitializable, IDisposable
{
    public List<Rack> Racks => _racks;
    private Dictionary<int, RackGenre> _racksDictionary;
    private List<Rack> _racks;
    private RackHolder _rackHolder;
    private ManagerCassette _managerCassette;
    private AudioRack _audioRack;
    private CounterRackSlot _counterRackSlot;
    private CounterSlotCassette _counterSlotCassette;
    private ControlRackLanguage _controlRackLanguage;
    private TV _tV;

    private int _maxRack;

    public ManagerRack(int maxRack, RackHolder rackHolder, ManagerCassette managerCassette, AudioRack audioRack, CounterRackSlot counterRackSlot, CounterSlotCassette counterSlotCassette, ControlRackLanguage controlRackLanguage, TV tV)
    {
        _racks = new List<Rack>();
        _managerCassette = managerCassette;
        _maxRack = maxRack;
        _rackHolder = rackHolder;
        _audioRack = audioRack;
        _counterRackSlot = counterRackSlot;
        _counterSlotCassette = counterSlotCassette;
        _controlRackLanguage = controlRackLanguage;
        _tV = tV;
    }

    public void Dispose()
    {
        _rackHolder.OnSave -= Save;
        _rackHolder.OnUpdateItems -= UpdateItems;
        _audioRack.UnSubAudio(_racks);
        _counterRackSlot.UnSubCounter(_racks);
    }

    public void Initialize()
    {
        //Debug.Log($"ManagerRack!!!!!!!!!!!!!!!");
        _controlRackLanguage.FindRackLanguage();
        _rackHolder.OnSave += Save;
        _rackHolder.OnUpdateItems += UpdateItems;
    }


    public void AddRack(Rack rack)
    {
        _racks.Add(rack);
        //Debug.Log($"Rack:{_racks.Count}");
        CheckMaxRack();
    }

    //private void UpdateRack()
    //{
    //    //_cassetteHolder.SetUpdate(_listCassette);
    //    //_cassetteHolder.SetHandUpdate(_cassetsDictionary);
    //}

    //private void Test()
    //{
    //    RackGenre tempRack;
    //    for (int i = 1; i < 3; i++)
    //    {
    //        Debug.Log($"Test #: {i}");
    //        if (_racksDictionary.TryGetValue(i, out tempRack))
    //        {
    //            Debug.Log($"Test: {tempRack.Id}, Name:{tempRack.NameGenre}, Count:{tempRack.SubGenreShelfs.Count}");

    //            for (int j = 0; j < tempRack.SubGenreShelfs.Count; j++)
    //            {
    //                Debug.Log($"SubGenre: {tempRack.SubGenreShelfs[j].SubGenreindex}, Count:{tempRack.SubGenreShelfs.Count}");

    //                for (int k = 0; k < tempRack.SubGenreShelfs[j].SubGenreShelfs.ShelfSlot.Length; k++)
    //                {
    //                    Debug.Log($"ShelfSlot: {k}, SubGenre: {tempRack.SubGenreShelfs[j].SubGenreindex}, Count:{tempRack.SubGenreShelfs[j].SubGenreShelfs.ShelfSlot.Length}");
    //                }

    //            }
    //        }
    //    }
    //}



    private void UpdateItems()
    {
        ClearCountSuccessInstall();
        _rackHolder.SetUpdate(_managerCassette.CassetsDictionary, _racksDictionary,_tV);
        UpdateCountSuccessInstall();
    }

    private void Save()
    {
        _rackHolder.AddRack(_racksDictionary, _tV.GetIdCassette());
    }

    private void CheckMaxRack()
    {
        //Debug.Log($"Progress _racks.Count = {_racks.Count} ,_maxRack = {_maxRack} ");
        if (_racks.Count == _maxRack)
        {
            //Debug.Log($"END: _racks.Count = {_racks.Count} ,_maxRack = {_maxRack} ");
            SetDictionary();
            _rackHolder.AddRack(_racksDictionary, _tV.GetIdCassette());
            _audioRack.SubAudio(_racks);
            _counterSlotCassette.Initialize(this);
            _counterRackSlot.SubCounter(_racks);
        }
    }

    private void SetDictionary()
    {
        _racksDictionary = new Dictionary<int, RackGenre>();
        RackGenre tempRack;
        for (int i = 0; i < _racks.Count; i++)
        {
            if (_racksDictionary.TryGetValue((int)_racks[i].Genre, out tempRack))
            {
                tempRack.SubGenreShelfs.AddRange(_racks[i].SubGenreShelfs);
            }
            else
            {
                //Debug.Log($"SetDictionary:{_racks[i].Genre}");
                _racksDictionary.Add((int)_racks[i].Genre, new RackGenre
                {
                    NameGenre = _racks[i].Genre.ToString(),
                    Id = (int)_racks[i].Genre,
                    SubGenreShelfs = new List<DataShelf>(_racks[i].SubGenreShelfs),
                });

            }
        }
    }

    private void UpdateCountSuccessInstall()
    {
        for (int i = 0; i < Racks.Count; i++)
        {
            Racks[i].UpdateCountSuccessInstall();
        }
        _counterSlotCassette.OnChanheCountSuccessInstall();
    }

    private void ClearCountSuccessInstall()
    {
        for (int count = 0; count < Racks.Count; count++)
        {
            Racks[count].ClearCountSuccessInstall();
        }
    }
}

[Serializable]
public struct RackGenre
{
    public string NameGenre;
    public int Id;
    public List<DataShelf> SubGenreShelfs;
}