using SaveLoadSystem;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MenuInstaller : MonoInstaller
{
    [Header("Buttons")]
    [SerializeField] private Button _buttonContinueGame;
    [SerializeField] private Button _buttonNewGame;
    [SerializeField] private Button _buttonNewGameWarning;
    [SerializeField] private Button _buttonWarningBack;
    [SerializeField] private Button _buttonExit;
    [SerializeField] private Button _buttonSettings;
    [SerializeField] private Button _buttonFeedbackMenu;
    [SerializeField] private Button _buttonTutorial;
    [SerializeField] private Button _backButton;

    [Header("Panel")]
    [SerializeField] private GameObject _mainMenu;
    [SerializeField] private GameObject _panelWarning;
    [SerializeField] private GameObject _panelSettings;
    [SerializeField] private GameObject _panelTutorial;
    [SerializeField] private GameObject _backScreen;


    public override void InstallBindings()
    {
        BindSub();
        BindControl();
    }

    private void BindSub()
    {
        Container.BindInterfacesAndSelfTo<ImporterButtonMenuControlLogic>()
          .AsSingle()
          .WithArguments(_buttonNewGame, _buttonExit, _buttonFeedbackMenu, _buttonContinueGame, _buttonNewGameWarning);

        Container.BindInterfacesAndSelfTo<FileSaveLoadStrategy>()
         .AsSingle();
    }

    private void BindControl()
    {
        Container.BindInterfacesAndSelfTo<ControlMenuPanel>()
          .AsSingle()
          .WithArguments(
            new DataMenuPanel()
            {
                ButtonContinueGame = _buttonContinueGame,
                BackButton = _backButton,
                ButtonSettings = _buttonSettings,
                ButtonTutorial = _buttonTutorial,
                MainMenu = _mainMenu,
                PanelSettings = _panelSettings,
                PanelTutorial = _panelTutorial,
                ButtonNewGame = _buttonNewGame,
                ButtonNewGameWarning = _buttonNewGameWarning,
                ButtonWarningBack = _buttonWarningBack,
                PanelWarning = _panelWarning,
                BackScreen = _backScreen,
            });


        Container.Bind<PlayerSystemActions>()
           .AsSingle();

    }
}

public class DataMenuPanel
{
    [Header("Buttons")]
    public Button BackButton;
    public Button ButtonContinueGame;
    public Button ButtonSettings;
    public Button ButtonTutorial;
    public Button ButtonNewGame;
    public Button ButtonNewGameWarning;
    public Button ButtonWarningBack;

    [Header("Panel")]
    public GameObject MainMenu;
    public GameObject BackScreen;
    public GameObject PanelSettings;
    public GameObject PanelTutorial;
    public GameObject PanelWarning;
}
