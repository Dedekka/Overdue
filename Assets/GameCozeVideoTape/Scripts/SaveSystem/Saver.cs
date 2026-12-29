using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

namespace SaveLoadSystem
{

    public class Saver
    {
        private CassetteHolder _cassetteHolder;
        private RackHolder _rackHolder;
        private HistoryHolder _historyHolder;
        private PlayerSayHolder _playerSayHolder;
        private FullScreenTutorialHolder _fullScreenTutorialHolder;
        private GoalControllerHolder _goalControllerHolder;
        private AudioItemHolder _audioItemHolder;
        private PresentHolder _presentHolder;
        private CatHolder _catHolder;
        private SaveLoadStrategy _saveLoadSystem;
        public event Action OnSave;
        public event Action OnLoad;

        public Saver(CassetteHolder cassette, SaveLoadStrategy saveLoadSystem, RackHolder rackHolder, HistoryHolder historyHolder, PlayerSayHolder playerSayHolder, FullScreenTutorialHolder fullScreenTutorialHolder, GoalControllerHolder goalControllerHolder, AudioItemHolder audioItemHolder, PresentHolder presentHolder, CatHolder catHolder)
        {
            _presentHolder = presentHolder;
            _audioItemHolder = audioItemHolder;
            _historyHolder = historyHolder;
            _cassetteHolder = cassette;
            _rackHolder = rackHolder;
            _saveLoadSystem = saveLoadSystem;
            _playerSayHolder = playerSayHolder;
            _fullScreenTutorialHolder = fullScreenTutorialHolder;
            _goalControllerHolder = goalControllerHolder;
            _catHolder = catHolder;
        }

        public void Initialize()
        {
            _saveLoadSystem.AddToSaveLoad(_cassetteHolder.SaveCassette);
            _saveLoadSystem.AddToSaveLoad(_rackHolder.SaveRack);
            _saveLoadSystem.AddToSaveLoad(_historyHolder.SaveHistory);
            _saveLoadSystem.AddToSaveLoad(_playerSayHolder.SavePlayerSay);
            _saveLoadSystem.AddToSaveLoad(_fullScreenTutorialHolder.SaveFullScreenTutorialEvent);
            _saveLoadSystem.AddToSaveLoad(_goalControllerHolder.SaveGoalController);
            _saveLoadSystem.AddToSaveLoad(_audioItemHolder.SaveAudioItem);
            _saveLoadSystem.AddToSaveLoad(_audioItemHolder.SaveAudioItem);
            _saveLoadSystem.AddToSaveLoad(_presentHolder.SavePresent);
            _saveLoadSystem.AddToSaveLoad(_catHolder.SaveCat);
        }

        public async UniTask Save()
        {
            //Debug.Log("Saver _ Save");
            OnSave?.Invoke();
            _historyHolder.Save();
            _cassetteHolder.Save();
            _rackHolder.Save();
            _playerSayHolder.Save();
            _fullScreenTutorialHolder.Save();
            _goalControllerHolder.Save();
            _audioItemHolder.Save();
            _presentHolder.Save();
            _catHolder.Save();
            await _saveLoadSystem.SaveGame(SaveType.File);
        }

        public bool CheckLoadSaveFile()
        {
            return _saveLoadSystem.CheckLoadSaveFile(SaveType.File);
        }

        public void Load()
        {
            //Debug.Log("Saver _ Load");
            if (!CheckLoadSaveFile())
            {
                Debug.LogError("NOT Found SaveFile");
                return;
            }
            OnLoad?.Invoke();
            _saveLoadSystem.LoadGame(SaveType.File);
            _fullScreenTutorialHolder.UpdateItems();
            _goalControllerHolder.UpdateItems();
            _playerSayHolder.UpdateItems();
            _historyHolder.UpdateItems();
            _rackHolder.UpdateItems();
            _presentHolder.UpdateItems();
            _cassetteHolder.UpdateItems();
            _audioItemHolder.UpdateItems();
            _catHolder.UpdateItems();
        }
    }
}