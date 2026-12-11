using System;
using Zenject;

public class AudioItemDrop : AudioItem
{
    private AudioRecorder _audioRecorder;
    private PlayerLookItem _playerLookItem;

    public event Action<AudioItemDrop> OnUpAudioItem;

    [Inject]
    public void Construct(AudioRecorder audioRecorder, PlayerLookItem playerLookItem)
    {
        _audioRecorder = audioRecorder;
        _playerLookItem = playerLookItem;
    }

    protected override void OnInteract()
    {
        base.OnInteract();
        _playerLookItem.SetItem(this);
        _playerLookItem.Move();
        OnUpAudioItem?.Invoke(this);
    }

    public void ActiveAudioSlot()
    {
        _audioRecorder.ActiveAudioSlot(Id);
        gameObject.SetActive(false);
    }
}

