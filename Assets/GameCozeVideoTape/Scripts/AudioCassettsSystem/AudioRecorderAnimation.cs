using DG.Tweening;
using UnityEngine;

public class AudioRecorderAnimation //: IInitializable
{

    private ParticleSystem _musicPlayngParticle;
    private Transform _buttonPlay;
    private Transform _coverPlate;
    private Sequence _changeStateCoverPlate;

    private float _timeCoverPlate;
    private float _timeButtonPlay;
    private float _delayOpen;

    Vector3 CoverPlateOpen;
    Vector3 CoverPlateCloset;
    private float tempState;

    private float StatePause;
    private float StatePlay;

    public AudioRecorderAnimation(Transform buttonPlay, Transform coverPlate, ParticleSystem musicPlayngParticle, SettingsLookItem settingsLookItem)
    {
        _buttonPlay = buttonPlay;
        _coverPlate = coverPlate;
        _musicPlayngParticle = musicPlayngParticle;

        _timeCoverPlate = settingsLookItem.TimeCoverPlate;
        _timeButtonPlay = settingsLookItem.TimeButtonPlay;
        _delayOpen = settingsLookItem.DelayOpen;

        CoverPlateCloset = settingsLookItem.CoverPlateCloset;
        CoverPlateOpen = settingsLookItem.CoverPlateOpen;
        StatePause = settingsLookItem.StatePlay.x;
        StatePlay = settingsLookItem.StatePlay.y;
    }

    public void SetAudioCassette()
    {
        ChangeStateCoverPlate();
        ChangeStateButtonPlay(false);
    }

    public void ChangeStateButtonPlay(bool isButtonPlayState)
    {
        tempState = isButtonPlayState ? StatePlay : StatePause;
        _buttonPlay.DOLocalMoveY(tempState, _timeButtonPlay).Play();
        MusicPlayng(isButtonPlayState);
    }

    private void ChangeStateCoverPlate()
    {
        _changeStateCoverPlate?.Kill();

        _changeStateCoverPlate = DOTween.Sequence();
        _changeStateCoverPlate.Append(_coverPlate.DOLocalRotate(CoverPlateOpen, _timeCoverPlate));
        _changeStateCoverPlate.Append(_coverPlate.DOLocalRotate(CoverPlateCloset, _timeCoverPlate).SetDelay(_delayOpen));
        _changeStateCoverPlate.SetLink(_coverPlate.gameObject);
        _changeStateCoverPlate.Play();
    }

    private void MusicPlayng(bool isActive)
    {
        if (isActive)
        {
            _musicPlayngParticle.Play();
        }
        else
        {
            _musicPlayngParticle.Stop();
        }
    }
}