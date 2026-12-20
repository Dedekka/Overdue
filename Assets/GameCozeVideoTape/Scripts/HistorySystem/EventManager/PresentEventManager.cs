using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public class PresentEventManager
{
    private RealizerPresent _presentSpawner;
    private RealizerReturned _returnedMover;
    private PresentEvent _presentEvent;

    public event Action OnEventComplited;


    public PresentEventManager(RealizerPresent presentSpawner, RealizerReturned returnedMover)
    {
        _presentSpawner = presentSpawner;
        _returnedMover = returnedMover;
    }

    public void SetCallData(PresentEvent presentEvent)
    {
        _presentEvent = presentEvent;
    }

    public void ActiveEvent(bool isSendEvent)
    {
        CheckCorrectID(_presentEvent.IDCassette, _returnedMover.SetCallData);
        CheckCorrectID(_presentEvent.IDPresent, _presentSpawner.SetCallData);
        Debug.Log($"Active PresentEventManager");
        if ( !isSendEvent ) { return; }
        OnEventComplited?.Invoke();
    }

    private void CheckCorrectID(int id, Action<PresentEvent> action)
    {
        if (id <= 0) { return; }

        action?.Invoke(_presentEvent);
    }
}