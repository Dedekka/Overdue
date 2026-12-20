using Cysharp.Threading.Tasks;
using SaveLoadSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Zenject;

public class Restart : MonoBehaviour
{
    private GoalController _goalController;
    private CutSceneController _cutSceneController;
    private Saver _saver;
    private ControlPhoneAnswer _phone;
    private RealizerPresent _realizerPresent;
    private ControlGameAnalytics _controlGameAnalytics;

    private ControlSettings _controlSettings;
    private ControlDebugTool _controlDebugTool;

    private const string LoadPromo = "PromoScene";

    [Inject]
    private void Construct(ControlDebugTool controlDebugTool,Saver saver, RealizerPresent realizerPresent, ControlPhoneAnswer phone, ControlGameAnalytics controlGameAnalytics, CutSceneController cutSceneController, ControlSettings controlSettings, GoalController goalController)
    {
        _controlDebugTool = controlDebugTool;
        _goalController = goalController;
        _controlSettings = controlSettings;
        _cutSceneController = cutSceneController;
        _saver = saver;
        _realizerPresent = realizerPresent;
        _phone = phone;
        _controlGameAnalytics = controlGameAnalytics;
    }

    private void Start()
    {
        _saver.Initialize();
        _controlGameAnalytics.SendCompliteEvent(2);

        if (!_controlSettings.IsNewGame && _saver.CheckLoadSaveFile())
        {
            _saver.Load();
        }
        else
        {
            _cutSceneController.StartCutscene(1);
            _goalController.ActiveGoal(TutorialEventType.OnMove);
        }
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD

    private void Update()
    {
        //ActivePhoneRing();


        //if (Keyboard.current.pKey.wasPressedThisFrame)
        //{
        //    _cutSceneController.StartCutscene(3);
        //    //ResetLevel();
        //}
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            _controlDebugTool.ActiveTools();
            //ResetLevel();
        }

        //if (Keyboard.current.kKey.wasPressedThisFrame)
        //{
        //    SaveLevel();
        //}
        //if (Keyboard.current.lKey.wasPressedThisFrame)
        //{
        //    LoadLevel();
        //}
        //if (Gamepad.current.bButton.wasPressedThisFrame)
        //{

        //    _realizerPresent.SetCallData(new PresentEvent()
        //    {
        //        IDCassette = 0,
        //        IDPresent = 1
        //    });
        //    _realizerPresent.ActiveEvent();
        //}

        //if (Keyboard.current.digit1Key.wasPressedThisFrame)
        //{
        //    _realizerPresent.SetCallData(new PresentEvent()
        //    {
        //        IDCassette = 0,
        //        IDPresent = 1
        //    });
        //}

        //if (Keyboard.current.digit2Key.wasPressedThisFrame)
        //{
        //    _realizerPresent.SetCallData(new PresentEvent()
        //    {
        //        IDCassette = 0,
        //        IDPresent = 3
        //    });
        //}

        //if (Keyboard.current.digit3Key.wasPressedThisFrame)
        //{
        //    _realizerPresent.SetCallData(new PresentEvent()
        //    {
        //        IDCassette = 0,
        //        IDPresent = 6
        //    });
        //}

        //if (Keyboard.current.digit4Key.wasPressedThisFrame)
        //{
        //    _realizerPresent.SetCallData(new CallData()
        //    {
        //        IdCassetts = 0,
        //        IDPresent = 7
        //    });
        //}
    }
#endif
    public void Exit()
    {
        Application.Quit();
    }

    //private void ResetLevel()
    //{
    //    SceneManager.LoadScene(1);
    //}

    private void SaveLevel()
    {
        _saver.Save().Forget();
    }

    private void LoadLevel()
    {
        _saver.Load();
    }

    private void ActivePhoneRing()
    {
        if (Gamepad.current == null) { return; }
        if (Gamepad.current.bButton.wasReleasedThisFrame)
        {
            Debug.Log("ActivePhoneRing");
            _phone.SetEvent(new PhoneEvent()
            {
                CountCassette = 0,
                IDDialogue = 1,
                IdEventHistory = 1
            });
        }
    }
}
