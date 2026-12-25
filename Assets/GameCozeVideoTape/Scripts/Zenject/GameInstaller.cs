using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [Header("PauseMenu")]
    [SerializeField] private ControlStatePanel _controlStatePanel;
    [SerializeField] private GameObject _pauseCanvas;
    [SerializeField] private GameObject _panelSettings;
    [SerializeField] private GameObject _panelButtonsPause;
    [SerializeField] private GameObject _panelTutorial;
    [SerializeField] private PlayerUi _playerUi;
    [SerializeField] private Transform _handSlot;
    [SerializeField] private Button _buttonExit;
    [SerializeField] private Button _buttonBackMenu;
    [SerializeField] private Button _buttonSettingsBack;
    [SerializeField] private Button _buttonSettings;
    [SerializeField] private Button _buttonTutorial;
    [Header("Materials")]
    [SerializeField] private Material _cassetteMaterial;
    [SerializeField] private Texture _defaultCassetteTexture;
    [SerializeField] private Material _presentMaterial;
    //[SerializeField] private ControlCassetteLanguage _controlCassetteLanguage;
    [Header("Items")]
    [SerializeField] private PickUpSettings _pickUpSettings;
    [SerializeField] private ShelfSlotSettings _shelfSlotSettings;
    [SerializeField] private float _timeWaitCheckPhysics;
    [Header("ItemsDecor")]
    [SerializeField] private Material _decorMaterial;
    [SerializeField] private Material _slotMaterial;
    [Header("Rack")]
    [SerializeField] private int _maxRack;
    [SerializeField] private int _maxCassette;

    [Header("TV")]
    [SerializeField] private TV _tv;
    [Header("EventRealizer")]
    [SerializeField] private PackageSystem _packageSystem;
    [SerializeField] private Present _prefabPresent;
    [SerializeField] private Transform _returnedPosition;
    [Header("AudioCassettsSystem")]
    [SerializeField] private AudioRecorder _audioRecorder;
    [Header("FullScreenTutorial")]
    [SerializeField] private FullScreenTutorialUi _fullScreenTutorialUi;

    public override void InstallBindings()
    {
        FindSub();
        BindUI();
        BindItem();
        BindSystem();
        BindSaveSystem();
        BindImporter();
        BindRack();
        BindPauseSystem();
        BindEventRealizer();
        BindPresentDecor();
        BindTv();
        BindRecorder();
        BindFullScreenTutorial();
        BindSteamState();
    }

    private void BindSteamState()
    {
        Container.BindInterfacesAndSelfTo<ImporterSteamStatePauseSystem>()
        .AsSingle();

        Container.BindInterfacesAndSelfTo<RundomChangerSteamState>()
        .AsSingle();

    }

    private void BindFullScreenTutorial()
    {

        Container.Bind<FullScreenTutorialUi>()
        .FromInstance(_fullScreenTutorialUi)
        .AsSingle();

        Container.BindInterfacesAndSelfTo<ControlFullScreenTutorial>()
        .AsSingle();

        Container.Bind<ListenerFailInstallCassete>()
        .AsSingle();

        Container.BindInterfacesAndSelfTo<ListenerWaitDialog>()
         .AsSingle();

    }

    private void BindRecorder()
    {
        Container.Bind<AudioRecorder>()
       .FromInstance(_audioRecorder)
       .AsSingle();

        Container.BindInterfacesAndSelfTo<ControlAudioItemDrop>()
       .AsSingle()
       .NonLazy();
    }

    private void BindTv()
    {
        Container.Bind<TV>()
        .FromInstance(_tv)
        .AsSingle();

        Container.Bind<VideoControl>()
         .AsSingle();


        Container.Bind<CheckerTvCassette>()
         .AsSingle();


        Container.Bind<ControlGenreVideo>()
         .AsSingle();

        //Container.Bind<TVAudio>()
        //  .AsSingle();

    }

    private void BindEventRealizer()
    {
        Container.Bind<RealizerReturned>()
         .AsSingle();

        Container.Bind<RealizerPresent>()
        .AsSingle();

        Container.Bind<PresentSpawner>()
        .AsSingle();

        Container.Bind<PackageSystem>()
         .FromInstance(_packageSystem)
           .AsSingle();



        Container.Bind<FactoryPresent>()
        .AsSingle()
        .WithArguments(_prefabPresent, _presentMaterial);

        Container.Bind<ReturnedMover>()
        .AsSingle()
        .WithArguments(_returnedPosition);
    }

    private void BindPresentDecor()
    {
        Container.Bind<DecorChecker>()
           .AsSingle();

        Container.Bind<DecorSlotEffect>()
           .AsTransient();

        Container.Bind<Material>()
            .WithId("SlotMaterial")
            .FromInstance(_slotMaterial)
            .AsCached();

        //Container.Bind<Material>()
        //    .WithId("DecorMaterial")
        //    .FromInstance(_decorMaterial)
        //    .AsCached();



        //Container.Bind<DecorRender>()
        //   .AsTransient()
        //   .WithArguments(_slotMaterial, _decorMaterial);
    }

    private void FindSub()
    {
        Container.Bind<DataCassets>()
           .FromResource(PathConst.DataCassetsAsset)
           .AsSingle();

        Container.Bind<DataLanguage>()
           .FromResource(PathConst.LanguageCassetsAsset)
           .AsSingle();

        Container.Bind<DataPresent>()
           .FromResource(PathConst.DataPresentAsset)
           .AsSingle();

        Container.Bind<DataAtlasCover>()
           .FromResource(PathConst.DataAtlasCoverAsset)
           .AsSingle();

        Container.Bind<DataPresentLanguage>()
           .FromResource(PathConst.DataPresentLanguageAsset)
           .AsSingle();

        Container.Bind<DataGenre>()
           .FromResource(PathConst.DataGenreAsset)
           .AsSingle();

        Container.Bind<DataGenreLanguage>()
           .FromResource(PathConst.DataGenreLanguageAsset)
           .AsSingle();

        Container.Bind<DataFullScreenTutorialKey>()
           .FromResource(PathConst.DataFullScreenTutorialKeyAsset)
           .AsSingle();
    }

    private void BindUI()
    {


        Container.Bind<PlayerUi>()
           .FromInstance(_playerUi)
           .AsSingle()
           .NonLazy();

        Container.BindInterfacesAndSelfTo<ImporterButtonPauseMenuControlLogic>()
          .AsSingle()
          .WithArguments(_buttonBackMenu, _buttonExit);

        Container.BindInterfacesAndSelfTo<ControlPauseMenuPanel>()
          .AsSingle()
          .WithArguments(new PanelsPauseMenu
            (
                 _buttonSettingsBack,
                 _buttonSettings,
                 _buttonTutorial,
                 _panelButtonsPause,
                 _panelSettings,
                 _panelTutorial
                //ButtonTutorialBack = _buttonTutorialBack,
                //ButtonSettingsBack = _buttonSettingsBack,
                //ButtonSettings = _buttonSettings,
                //ButtonTutorial = _buttonTutorial,
                //PanelButtonsPause = _panelButtonsPause,
                //PanelSettings = _panelSettings,
                //PanelTutorial = _panelTutorial,
                )
            );

        Container.Bind<ControlStatePanel>()
     .FromInstance(_controlStatePanel)
       .AsSingle();
    }

    private void BindItem()
    {
        Container.Bind<PickUpItem>()
            .AsTransient()
            .WithArguments(_pickUpSettings, _handSlot, this);

        Container.Bind<InstallItem>()
           .AsTransient();

        Container.Bind<StateItem>()
           .AsTransient();

        Container.Bind<ViewRenderer>()
          .AsSingle();

        Container.Bind<CassetteRenderer>()
          .AsSingle()
          .WithArguments(_cassetteMaterial);

        Container.Bind<ShelfSlotSettings>()
          .FromInstance(_shelfSlotSettings)
          .AsSingle();

        Container.BindInterfacesAndSelfTo<ListCover>()
         .AsSingle()
         .WithArguments(_defaultCassetteTexture);
    }

    private void BindSystem()
    {
        Container.Bind<ControlCassetteLanguage>()
         .AsSingle();

        Container.BindInterfacesAndSelfTo<ManagerCassette>()
           .AsSingle()
           .WithArguments(_maxCassette);//, _dataLanguage);
                                        //.WithArguments(_dataCassets, _maxCassette);//, _dataLanguage);

        Container.BindInterfacesAndSelfTo<ControlSleepCassette>()
          .AsSingle()
          .WithArguments(_timeWaitCheckPhysics);
    }

    private void BindSaveSystem()
    {
        Container.Bind<SaveLoadStrategy>()
          .AsSingle();

        Container.Bind<CassetteHolder>()
           .AsSingle();

        Container.Bind<RackHolder>()
       .AsSingle();

        Container.Bind<HistoryHolder>()
       .AsSingle();

        Container.Bind<GoalControllerHolder>()
       .AsSingle();

        Container.Bind<AudioItemHolder>()
       .AsSingle();

        Container.Bind<PresentHolder>()
       .AsSingle();

        Container.Bind<CatHolder>()
       .AsSingle();

        Container.Bind<FullScreenTutorialHolder>()
       .AsSingle();

        Container.Bind<PlayerSayHolder>()
       .AsSingle();

        Container.BindInterfacesAndSelfTo<Saver>()
           .AsSingle();

        Container.BindInterfacesAndSelfTo<AutoSave>()
           .AsSingle();

       
    }

    private void BindPauseSystem()
    {
        Container.Bind<PauseSystem>()
         .AsSingle()
          .WithArguments(_pauseCanvas);

    }

    private void BindImporter()
    {
        Container.BindInterfacesAndSelfTo<SaveInventoryImporter>()
         .AsSingle();

        Container.BindInterfacesAndSelfTo<ImporterFullScreenTutorialLookItemEffects>()
         .AsSingle();

        Container.BindInterfacesAndSelfTo<ImporterFullScreenTutorialState>()
         .AsSingle();

        Container.BindInterfacesAndSelfTo<ImporterListenerFailInstallControlFullScreenTutorial>()
         .AsSingle();

        Container.BindInterfacesAndSelfTo<ImporterPauseSystemControlVisibleCursor>()
         .AsSingle();

        Container.BindInterfacesAndSelfTo<ImporterControlLanguageCassette>()
         .AsSingle();

        Container.BindInterfacesAndSelfTo<PauseSystemPlayerStateImporter>()
         .AsSingle();

        Container.BindInterfacesAndSelfTo<ImporterImporterDialogSystemCall>()
         .AsSingle();
    }

    private void BindRack()
    {
        Container.BindInterfacesAndSelfTo<ManagerRack>()
          .AsSingle()
          .WithArguments(_maxRack);



        Container.Bind<ControlRackLanguage>()
          .AsSingle();


    }
}