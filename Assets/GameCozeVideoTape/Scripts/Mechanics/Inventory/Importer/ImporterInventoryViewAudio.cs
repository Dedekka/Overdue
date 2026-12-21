using System;
using Zenject;

public class ImporterInventoryViewAudio : IDisposable, IInitializable
{
    private InventoryView _inventoryView;
    private AudioManager _audioManager;


    public ImporterInventoryViewAudio(PlayerUi inventoryView, AudioManager audioManager)
    {
        _inventoryView = inventoryView.InventoryView;
        _audioManager = audioManager;
    }

    public void Dispose()
    {
        _inventoryView.OnShow -= OnShow;
    }

    public void Initialize()
    {
        _inventoryView.OnShow += OnShow;
    }

    private void OnShow(bool isActive)
    {
        ControlSoundInventory(isActive);
    }

    private void ControlSoundInventory(bool isActive)
    {
        float visible = isActive? 1 : 0;

        _audioManager.PlaySoundInventoryEvent(visible);
    }

}
