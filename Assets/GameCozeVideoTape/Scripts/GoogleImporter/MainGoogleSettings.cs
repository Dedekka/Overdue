using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MainGoogleSettings
{
    [Header("Genre")]
    public List<GenreSettings> Genre;
    public List<GenreLanguage> GenreLanguage;
    public List<ItemLanguage> Language;
    [Header("Items")]
    public List<ItemSettings> Items;
    [Header("AtlasSettings")]
    public List<CoverAtlasSettings> AtlasSettings;
    [Header("Dialogue")]
    public List<PresentSettings> Presents;
    public List<PresentLanguageSettings> PresentLanguage;
    public List<HistoryEventSettings> HistoryEvent;
    public List<DialogSettings> Dialogues;
    public List<DialogLanguageSettings> DialogLanguage;
    [Header("Music")]
    public List<MusicCassetteSettings> Music;
    public List<MusicLanguage> MusicLanguage;

    [Header("TutorialEvent")]
    public List<TutorialEventLanguageSettings> TutorialEventLanguage;
    public List<TutorialEventSettings> TutorialEvent;
    [Header("TagTypeDevice")]
    public List<TagTypeDeviceSettings> TagTypeDeviceSettings;
    [Header("FullScreenTutorialKey")]
    public List<FullScreenTutorialKeySettings> FullScreenTutorialKeySettings;
    [Header("GamePadKeyboard")]
    public List<GamePadKeyboardLanguageSettings> GamePadKeyboardLanguageSettings;

    [Header("AnalyticsEvent")]
    public List<AnalyticsEventSettings> AnalyticsEventSettings;
}
