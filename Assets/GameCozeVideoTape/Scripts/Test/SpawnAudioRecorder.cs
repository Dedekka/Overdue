using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SpawnAudioRecorder : MonoBehaviour
{
    [SerializeField] private Button _button;
    private DecorPresentSystem _decorPresentSystem;

    [Inject]
    public void Construct(DecorPresentSystem decorPresentSystem)
    {
        _decorPresentSystem = decorPresentSystem;
    }

    private void Awake()
    {
        _button.onClick.AddListener(AddRecorder);
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveAllListeners();
    }

    private void AddRecorder()
    {
        _decorPresentSystem.OnLoad(1);
    }
}