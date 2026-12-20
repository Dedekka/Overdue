using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class TestPromo : MonoBehaviour
{
//    private List<AudioItemSlot> audioItems = new();
//    private List<AudioItemDrop> _audioItemDrop = new();
//    private AudioCassettsSystem _audioCassettsSystem;

//    [Inject]
//    public void Construct(AudioCassettsSystem AudioCassettsSystem)
//    {
//        _audioCassettsSystem = AudioCassettsSystem;
//    }

//    private void Awake()
//    {
//        audioItems = FindObjectsByType<AudioItemSlot>(FindObjectsInactive.Include,FindObjectsSortMode.None).ToList();
//        _audioItemDrop = FindObjectsByType<AudioItemDrop>(FindObjectsInactive.Include,FindObjectsSortMode.None).ToList();
//    }

//    private void Start()
//    {
//        for (int i = 0; i < _audioItemDrop.Count; i++)
//        {
//            _audioItemDrop[i].ActiveAudioSlot();
//        }
//    }

//    private void Update()
//    {
//        if (!Keyboard.current.spaceKey.isPressed) { return; }

//        if (Keyboard.current.digit1Key.wasPressedThisFrame)
//        {
//            SetMusic(1);
//        }
//        if (Keyboard.current.digit2Key.wasPressedThisFrame)
//        {
//            SetMusic(2);
//        }
//        if (Keyboard.current.digit3Key.wasPressedThisFrame)
//        {
//            SetMusic(3);
//        }
//    }

//    private void SetMusic(int index)
//    {
//        AudioItemSlot audioItemSlot = audioItems.Find((x)=> x.Id == index);
//        if (audioItemSlot == null) { return; }
//        _audioCassettsSystem.SetMusic(audioItemSlot);
//    }
}