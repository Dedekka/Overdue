using System;
using System.Collections.Generic;
using UnityEngine;

namespace SaveLoadSystem
{
    public class PlayerSayHolder 
    {
        [field: SerializeField] public SavePlayerSay SavePlayerSay { get; private set; }

        public List<int> LoadedIdEventHistory;

        public event Action OnUpdateItems;
        public event Action OnSave;

        public void AddPlayerSayEvent(List<int> idCurrentEvent)
        {
            if (SavePlayerSay == null)
            {
                SavePlayerSay = new SavePlayerSay(idCurrentEvent);
            }
            else
            {
                SavePlayerSay.SetSave(idCurrentEvent);
            }
        }

        public void UpdateItems()
        {
            LoadedIdEventHistory = SavePlayerSay.IdPlayerSay;
            OnUpdateItems?.Invoke();
        }

        public void Save()
        {
            OnSave?.Invoke();
        }
    }
}