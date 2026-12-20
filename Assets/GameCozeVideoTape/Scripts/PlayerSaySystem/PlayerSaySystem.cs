using Cysharp.Threading.Tasks;
using SaveLoadSystem;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class PlayerSaySystem : IInitializable, IDisposable, IStarterDialogueble
{
    private List<SayEvent> _sayEvent;
    private List<int> _useEventHistory;
    private FactorySayEvent _factorySayEvent;
    private DialogSystem _dialogSystem;
    private PlayerSayHolder _playerSayHolder;

    private int _waitDialogId;
    public event Action OnWaitDialog;

    public PlayerSaySystem(FactorySayEvent factorySayEvent, DialogSystem dialogSystem, PlayerSayHolder playerSayHolder)
    {
        _playerSayHolder = playerSayHolder;
        _factorySayEvent = factorySayEvent;
        _dialogSystem = dialogSystem;
        _waitDialogId = -1;
        _useEventHistory = new List<int>();
    }

    public void Initialize()
    {
        _playerSayHolder.OnSave += OnSave;
        _playerSayHolder.OnUpdateItems += OnUpdateItems;
        Initialization();
    }
    
    public void Dispose()
    {
        _playerSayHolder.OnSave -= OnSave;
        _playerSayHolder.OnUpdateItems -= OnUpdateItems;
    }

    public bool UseSayEvent(int idSayEvent)
    {
        bool isFirstUse = false;
        if (_useEventHistory.Exists((x) => x == idSayEvent))
        {
            foreach (var item in _useEventHistory)
            {
                Debug.Log($"Event:{item}");
            }
            //Debug.LogError($"Double add idSayEvent:{idSayEvent}");
        }
        else
        {
            isFirstUse = true;
            _useEventHistory.Add(idSayEvent);
        }
        return isFirstUse;
    }

    public void SetWaitDialog(int idDialogue)
    {
        _waitDialogId = idDialogue;
        OnWaitDialog?.Invoke();
    }

    public void ActiveDialogue()
    {
        if (_waitDialogId < 0)
        {
            Debug.Log("Not found waitdialogId");
            return;
        }
        ActiveDialogue(_waitDialogId).Forget();
        _waitDialogId = -1;
    }

    public async UniTaskVoid ActiveDialogue(int idDialogue)
    {
        bool SuccessStart = await _dialogSystem.CheckDialogue(this, idDialogue);

        if (SuccessStart)
        {
            _dialogSystem.StartDialogue();
        }
        else
        {
            Debug.LogError("NOT Found Dialog");
        }
    }

    private void Initialization()
    {
        _playerSayHolder.AddPlayerSayEvent(_useEventHistory);
        _sayEvent = _factorySayEvent.GetComplitedEvents();

        for (int i = 0; i < _sayEvent.Count; i++)
        {
            _sayEvent[i].Initialization();
        }
    }

    private void OnUpdateItems()
    {
        _useEventHistory = _playerSayHolder.LoadedIdEventHistory;
    }

    private void OnSave()
    {
        _playerSayHolder.AddPlayerSayEvent(_useEventHistory);
    }
}