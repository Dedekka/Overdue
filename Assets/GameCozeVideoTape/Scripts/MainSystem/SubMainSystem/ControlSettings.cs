using UnityEngine;

public class ControlSettings
{
    public bool IsComplitedFeedback { get; private set; }
    public bool IsNewGame { get; private set; }
    public float Sensitivity { get; private set; }
    public AutoSaveState StateTimeWaitAutoSave { get; private set; }
    public Language Language { get; private set; }

    public ControlSettings(SettingsPlayer settingsPlayer)
    {
        Sensitivity = settingsPlayer.MainSensitivity;
    }

    public void ChangeSensitivity(float sensitivity)
    {
        //Debug.Log($"Sensitivity:{Sensitivity}");
        Sensitivity = sensitivity;
    }

    public void ChangeStateAutoSave(AutoSaveState stateTimeWaitAutoSave)
    {
        //Debug.Log($"Sensitivity:{stateTimeWaitAutoSave}");
        StateTimeWaitAutoSave = stateTimeWaitAutoSave;
    }

    public void ChangeLanguage(Language language)
    {
        //Debug.Log($"ControlSettings,  Language:{language}, index:{(int)language}");
        Language = language;
    }

    public void ChangeComplitedFeedback(bool isComplited)
    {
        IsComplitedFeedback = isComplited;
    }

    public void ChangeLoadGame(bool isNewGame)
    {
        IsNewGame = isNewGame;
    }
}
