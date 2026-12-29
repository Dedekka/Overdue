using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class ControlComplited
{
    private List<ComplitedHistoryEvent> _complitedEvents;
    private readonly HistorySystem _historySystem;
    private HistoryHolder _historyHolder;
    private FactoryComplitedHistoryEvent _factoryComplited;

    private ComplitedHistoryEvent _currentComplitedEvent;
    private int _currentComplitedEvents;

    public ControlComplited(HistorySystem historySystem, FactoryComplitedHistoryEvent factoryComplited)
    {
        _historySystem = historySystem;
        _factoryComplited = factoryComplited;
        _complitedEvents = new List<ComplitedHistoryEvent>();
        _currentComplitedEvents = 0;
        _historyHolder = _historySystem.HistoryHolder;
    }

    public void Initialization()
    {
        _historyHolder.OnSave += OnSave;
        _historyHolder.OnUpdateItems += OnUpdateItems;

        _historyHolder.AddComplitedEvents(_currentComplitedEvents);
        _complitedEvents = _factoryComplited.GetComplitedEvents();
        //Debug.Log("ControlComplited, Initialization");
        ChangeComplitedEvents();
        SubHistorySystem();
    }

    public void Dispose()
    {
        _historyHolder.OnSave -= OnSave;
        _historyHolder.OnUpdateItems -= OnUpdateItems;
        UnSubHistorySystem();
    }

    public void ChangeComplitedEvents()
    {
        _currentComplitedEvents++;
        _currentComplitedEvent = _complitedEvents.Find((x) => x.Id == _currentComplitedEvents);
        //Debug.Log("ControlComplited, ChangeComplitedEvents");
        //if (_currentComplitedEvent == null)
        //{
        //    UnSubHistorySystem();
        //}
    }

    private void OnUpdateItems()
    {
        _currentComplitedEvents = _historyHolder.LoadedComplitedEvents;
        _currentComplitedEvent = _complitedEvents.Find((x) => x.Id == _currentComplitedEvents);
        //Debug.Log("ControlComplited, OnUpdateItems");
    }

    private void OnSave()
    {
        _historyHolder.AddComplitedEvents(_currentComplitedEvents);
    }

    private void SubHistorySystem()
    {
        _historySystem.OnActiveEvent += ProgressComplited;
    }

    private void UnSubHistorySystem()
    {
        _historySystem.OnActiveEvent -= ProgressComplited;
    }

    private void ProgressComplited(BazeEvent BazeEvent)
    {
        int idEventHistory = BazeEvent.IdEventHistory;
        CheckComplited(idEventHistory);
    }

    private void CheckComplited(int idEventHistory)
    {
        if (_currentComplitedEvent == null)
        {
            UnSubHistorySystem();
            return;
        }

        if (_currentComplitedEvent.CheckComplited(idEventHistory))
        {
            _currentComplitedEvent.Complited();
            ChangeComplitedEvents();
        }
    }

  
}