using Cysharp.Threading.Tasks;
using UnityEditor;
using UnityEngine;

public class GoogleMenu
{
    #region System
    private const string CassetteDataSheet_id = "1E8nV_8KQ_zj8EQ3zbHRbxc3EquugKUKNG12jmPgthus";
    private const string CassetteLanguageSheet_id = "1v4cQrW74jHJX6wswTOJB2ghPB05at2QY9R5-65hnTJk";

    private const string CassetteBackDataSheet_id = "1k8cSj2sXWLB4yUOlzzVzKlcd6OrpJg_HJqd2g376_dU";


    private const string Credentials_path = "W:/_WorkSpace/Overdue/KeyGoogle/overdue-503208-623ff1e581e7.json";
    //private const string Credentials_path = "H:/_WorkProject/Overdue/KeyGoogleSheets/overdue-503208-d39af501a561.json";
    #endregion

    #region Sheets Name
    private const string Items_sheets_name = "BazeCassette";
    private const string Language_sheets_name = "CassetteLanguage";
    private const string MusicLanguage_sheets_name = "MusicCassetteLanguage";
    private const string DialogueLanguage_sheets_name = "DialogueLanguage";
    private const string PresentLanguage_sheets_name = "PresentLanguage";
    private const string GenreLanguage_sheets_name = "GenreLanguage";
    private const string Genre_sheets_name = "Genre";
    private const string SubGenre_sheets_name = "SubGenre";
    private const string Present_sheets_name = "BazePresent";
    private const string HistoryEvent_sheets_name = "HistoryEvent";
    private const string BazeDialogue_sheets_name = "BazeDialogue";
    private const string AnalyticsEvent_sheets_name = "AnalyticsEvent";
    private const string MusicCassette_sheets_name = "BazeMusicCassette";
    private const string TutorialEvent_sheets_name = "TutorialEvent";
    private const string TutorialEventLanguage_sheets_name = "TutorialEventLanguage";
    private const string KeyboardLanguage_sheets_name = "KeyboardLanguage";
    private const string BazeTagTypeDevice_sheets_name = "BazeTagTypeDevice";
    private const string FullScreenTutorialPanel_sheets_name = "FullScreenTutorialKey";
    private const string BazeAtlasCover_sheets_name = "BazeAtlasCover";
    //private const string LanguageDialogue_sheets_name = "LanguageDialogue";




    #endregion

    //private const string SettingFileName = "MainGoogleSettings";


    [MenuItem("Google/LoadGoogleSheets")]
    private static async void LoadItemsSettings()
    {
        MainGoogleSettings gameSettings = new MainGoogleSettings();

        GoogleImporter sheetsImporter = new GoogleImporter(Credentials_path, CassetteBackDataSheet_id);
        await TutorialEvent(gameSettings, sheetsImporter);
        await AnalyticsEvent(gameSettings, sheetsImporter);
        await FullScreenTutorialKey(gameSettings, sheetsImporter);
        await TagTypeDevice(gameSettings, sheetsImporter);

        sheetsImporter = new GoogleImporter(Credentials_path, CassetteDataSheet_id);
        await Genre(gameSettings, sheetsImporter);
        await Item(gameSettings, sheetsImporter);
        await Dialogs(gameSettings, sheetsImporter);
        await Events(gameSettings, sheetsImporter);
        await MusicCassette(gameSettings, sheetsImporter);
        await AtlasCover(gameSettings, sheetsImporter);

        sheetsImporter = new GoogleImporter(Credentials_path, CassetteLanguageSheet_id);
        await ItemLanguage(gameSettings, sheetsImporter);
        await MusicLanguage(gameSettings, sheetsImporter);
        await DialogsLanguage(gameSettings, sheetsImporter);
        await PresentLanguage(gameSettings, sheetsImporter);
        await GenreLanguage(gameSettings, sheetsImporter);
        await TutorialEventLanguage(gameSettings, sheetsImporter);
        await GamePadKeyboardLanguage(gameSettings, sheetsImporter);



        SaveSettings(gameSettings);
    }

    //private static MainGoogleSettings LoadSettings()
    //{
    //    string JsonLoader = PlayerPrefs.GetString(SettingFileName); // Здесь мы должны загружать из файла 
    //    MainGoogleSettings gamesettings = !string.IsNullOrEmpty(JsonLoader)
    //        ? JsonUtility.FromJson<MainGoogleSettings>(JsonLoader)
    //        : new MainGoogleSettings();
    //    return gamesettings;
    //}

    private static void SaveSettings(MainGoogleSettings mainGoogleSettings)
    {
        #region Game

        SaveAssetsType(ScriptableObject.CreateInstance<DataCassets>(), mainGoogleSettings, PathConst.DataCassetsPath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataGenre>(), mainGoogleSettings, PathConst.DataGenrePath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataDialogue>(), mainGoogleSettings, PathConst.DataDialoguePath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataPresent>(), mainGoogleSettings, PathConst.DataPresentPath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataHistoryEvent>(), mainGoogleSettings, PathConst.DataHistoryEventPath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataMusicCassets>(), mainGoogleSettings, PathConst.DataMusicCassetsPath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataTutorialEvent>(), mainGoogleSettings, PathConst.DataTutorialEventPath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataTagTypeDevice>(), mainGoogleSettings, PathConst.DataTagTypeDevicePath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataFullScreenTutorialKey>(), mainGoogleSettings, PathConst.DataFullScreenTutorialKeyPath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataAnalyticsEvent>(), mainGoogleSettings, PathConst.DataAnalyticsEventPath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataAtlasCover>(), mainGoogleSettings, PathConst.DataAtlasCoverPath);

        #endregion
        #region GameLanguage
        SaveAssetsType(ScriptableObject.CreateInstance<DataTutorialEventLanguage>(), mainGoogleSettings, PathConst.DataTutorialEventLanguagePath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataLanguage>(), mainGoogleSettings, PathConst.LanguageCassetsPath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataMusicLanguage>(), mainGoogleSettings, PathConst.DataMusicLanguagePath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataDialogLanguage>(), mainGoogleSettings, PathConst.DataDialogLanguagePath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataPresentLanguage>(), mainGoogleSettings, PathConst.DataPresentLanguagePath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataGenreLanguage>(), mainGoogleSettings, PathConst.DataGenreLanguagePath);
        SaveAssetsType(ScriptableObject.CreateInstance<DataGamePadKeyboardLanguage>(), mainGoogleSettings, PathConst.DataGamePadKeyboardLanguagePath);
        #endregion
    }

    private static void SaveAssetsType(IDatable parameter, MainGoogleSettings mainGoogleSettings, string path)
    {
        parameter.Initialization(mainGoogleSettings);
        if (parameter is ScriptableObject scriptableObject)
        {
            SaveAssets(path, scriptableObject);
        }
        else
        {

            Debug.LogError("Not Found ScriptableObject");
        }
    }

    private static void SaveAssets(string path, ScriptableObject data)
    {
        AssetDatabase.CreateAsset(data, path);

        // 4. Сообщаем движку о необходимости обновить отображение в Project Window
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"Ассет создан по пути: {path}");
    }

    #region Game

    private static async UniTask Genre(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        GenreParser GenreParser = new GenreParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(Genre_sheets_name, GenreParser);

        SubGenreParser subGenreParser = new SubGenreParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(SubGenre_sheets_name, subGenreParser);
    }

    private static async UniTask Item(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        ItemSettingsParser ItemParser = new ItemSettingsParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(Items_sheets_name, ItemParser);
    }
    private static async UniTask Dialogs(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        PresentsParser presentsParser = new PresentsParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(Present_sheets_name, presentsParser);

        DialogueParser dialogueParser = new DialogueParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(BazeDialogue_sheets_name, dialogueParser);
    }

    private static async UniTask Events(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        HistoryEventParser dialogueEventParser = new HistoryEventParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(HistoryEvent_sheets_name, dialogueEventParser);
    }

    private static async UniTask MusicCassette(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        MusicCassetteParser musicCassetteParser = new MusicCassetteParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(MusicCassette_sheets_name, musicCassetteParser);
    }

    private static async UniTask AtlasCover(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        AtlasCoverParser atlasCoverParser = new AtlasCoverParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(BazeAtlasCover_sheets_name, atlasCoverParser);
    }
    
    private static async UniTask TutorialEvent(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        TutorialEventParser tutorialEventParser = new TutorialEventParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(TutorialEvent_sheets_name, tutorialEventParser);
    }

    private static async UniTask TagTypeDevice(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        TagTypeDeviceParser tutorialEventParser = new TagTypeDeviceParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(BazeTagTypeDevice_sheets_name, tutorialEventParser);
    }

    private static async UniTask FullScreenTutorialKey(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        FullScreenTutorialKeyParser tutorialEventParser = new FullScreenTutorialKeyParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(FullScreenTutorialPanel_sheets_name, tutorialEventParser);
    }


    private static async UniTask AnalyticsEvent(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        AnalyticsEventParser tutorialEventParser = new AnalyticsEventParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(AnalyticsEvent_sheets_name, tutorialEventParser);
    }

    #endregion

    #region GameLanguage
    private static async UniTask ItemLanguage(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        ItemLanguageParser LanguageParser = new ItemLanguageParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(Language_sheets_name, LanguageParser);
    }

    private static async UniTask MusicLanguage(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        MusicLanguageParser LanguageParser = new MusicLanguageParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(MusicLanguage_sheets_name, LanguageParser);
    }

    private static async UniTask DialogsLanguage(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        DialogsLanguageParser LanguageParser = new DialogsLanguageParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(DialogueLanguage_sheets_name, LanguageParser);
    }



    private static async UniTask PresentLanguage(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        PresentLanguageParser operaLanguageParser = new PresentLanguageParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(PresentLanguage_sheets_name, operaLanguageParser);
    }

    private static async UniTask GenreLanguage(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        GenreLanguageParser genreLanguageParser = new GenreLanguageParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(GenreLanguage_sheets_name, genreLanguageParser);
    }

    private static async UniTask TutorialEventLanguage(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        TutorialEventLanguageParser tutorialEventLanguageParser = new TutorialEventLanguageParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(TutorialEventLanguage_sheets_name, tutorialEventLanguageParser);
    }

    private static async UniTask GamePadKeyboardLanguage(MainGoogleSettings gameSettings, GoogleImporter sheetsImporter)
    {
        GamePadKeyboardLanguageParser tutorialEventLanguageParser = new GamePadKeyboardLanguageParser(gameSettings);
        await sheetsImporter.DownloandAndParseSheet(KeyboardLanguage_sheets_name, tutorialEventLanguageParser);
    }
    #endregion

}

