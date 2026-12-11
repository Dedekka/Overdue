using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GarlandController : MonoBehaviour
{
    [SerializeField] private List<Renderer> _garlands;
    private GarlandRender _garlandRender;
    private EffectSettings _effectSettings;
    private FinderFreeSlot _finderFreeSlot;
    private ControlSteamAchievement _controlSteamAchievement;
    private AudioManager _audioManager;
    private Rack _rack;
    private int _maxLamp;
    private int _freeSlot;
    private bool _isComplited;
    private bool _isActive;


    [Inject]
    public void Construct(GarlandRender garlandRender, EffectSettings effectSettings, FinderFreeSlot finderFreeSlot, ControlSteamAchievement controlSteamAchievement, AudioManager audioManager)
    {
        _audioManager = audioManager;
        _garlandRender = garlandRender;
        _effectSettings = effectSettings;
        _finderFreeSlot = finderFreeSlot;
        _maxLamp = _garlands.Count;
        _controlSteamAchievement = controlSteamAchievement;
        _isComplited = false;
        _isActive = false;
    }

    private void Awake()
    {
        _rack = GetComponent<Rack>();
    }

    private void Start()
    {
        FindFreeSlot();
    }

    private void OnEnable()
    {
        _rack.OnChanheCountSuccessInstall += CheckContinueInstall;
        _rack.OnClearGarland += LoadGarland;
    }

    private void OnDisable()
    {
        _rack.OnChanheCountSuccessInstall -= CheckContinueInstall;
        _rack.OnClearGarland -= LoadGarland;
    }


    [ContextMenu("StartEffect")]
    public async UniTask StartEffect()
    {
        for (int i = 0; i < _garlands.Count; i++)
        {
            await ChangeLight(_garlands[i], i);
        }
        //OnDisable();
    }

    private void LoadGarland()
    {
        FindFreeSlot();
        _isComplited = _rack.CountSuccessInstall == _freeSlot;
        _isActive = _isComplited;
        float emissiveStrengh = _isComplited ? _effectSettings.EmissiveStrenghRange.y : _effectSettings.EmissiveStrenghRange.x;

        for (int i = 0; i < _garlands.Count; i++)
        {
            _garlandRender.ChangeLight(_garlands[i], emissiveStrengh);
        }
    }

    private void CheckContinueInstall()
    {
        if (_isActive) { return; }
        //if (_activeGarland.Status == UniTaskStatus.Canceled) { return; }

        //Debug.Log($"CheckContinueInstall, CountSuccessInstall:{_rack.CountSuccessInstall} ,_freeSlot:{_freeSlot}");
        if (_rack.CountSuccessInstall == _freeSlot)
        {
            _isActive = true;
            StartEffect().Forget();
            _audioManager.PlayGarlandActive();
            _controlSteamAchievement.SetAchievement(DataAchievement.ACHIEVEMENT_2);
        }
    }

    private async UniTask ChangeLight(Renderer lamp, int count)
    {
        float coefficient = (float)count / _maxLamp;
        coefficient = 1 - coefficient;
        
        Debug.Log($"count:{count}, _maxLamp:{_maxLamp} coefficient:{coefficient}, EmissiveSpeed:{_effectSettings.EmissiveSpeed * coefficient}");
        _isComplited = false;
        float emissiveStrengh = _effectSettings.EmissiveStrenghRange.x;
        DOTween.To(() => emissiveStrengh, x => emissiveStrengh = x, _effectSettings.EmissiveStrenghRange.y, _effectSettings.EmissiveSpeed * coefficient)
            .SetEase(Ease.InOutBounce)
            .OnUpdate(() => _garlandRender.ChangeLight(lamp, emissiveStrengh))
            .OnComplete(() => _isComplited = true)
            .SetLink(gameObject)
            .Play();

        await UniTask.WaitUntil(() => _isComplited);
    }

    private void FindFreeSlot()
    {
        _freeSlot = _finderFreeSlot.CountFreeSlot(_rack);
    }
}