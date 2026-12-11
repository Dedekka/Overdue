using System;
using System.Collections.Generic;
using UnityEngine;

namespace SaveLoadSystem
{
    public class HistoryHolder 
    {
        [field: SerializeField] public SaveHistory SaveHistory { get; private set; }

        public int LoadedIdEventHistory;
        public int LoadedComplitedEvents;

        public event Action OnUpdateItems;
        public event Action OnSave;

        public void AddHistoryEvent(int idCurrentEvent)
        {
            if (SaveHistory == null)
            {
                SaveHistory = new SaveHistory(idCurrentEvent, -1);
                SaveHistory.SetSaveCurrentEventHistory(idCurrentEvent);
            }
            else
            {
                SaveHistory.SetSaveCurrentEventHistory(idCurrentEvent);
            }
        }

        public void AddComplitedEvents(int loadedComplitedEvents)
        {
            if (SaveHistory == null)
            {
                SaveHistory = new SaveHistory(-1, loadedComplitedEvents);
                SaveHistory.SetSaveComplitedEvents(loadedComplitedEvents);
            }
            else
            {
                SaveHistory.SetSaveComplitedEvents(loadedComplitedEvents);
            }
        }

        public void UpdateItems()
        {
            LoadedIdEventHistory = SaveHistory.IdCurrentEventHistory;
            LoadedComplitedEvents = SaveHistory.LoadedComplitedEvents;
            OnUpdateItems?.Invoke();
        }

        public void Save()
        {
            OnSave?.Invoke();
        }
    }
}
