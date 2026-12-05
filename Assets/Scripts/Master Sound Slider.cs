using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSlider : MonoBehaviour
{

    private const string Volume = "MasterParam";

    [SerializeField] private AudioMixer _mixer;

    [SerializeField] private  Slider _SoundSlider;

    [SerializeField]
    private Toggle _Muter;
    private bool _IsMuted;

    private void OnVolumeChanged(float value)
    {
        _mixer.SetFloat(Volume, Mathf.Log10(value) * 20f);
    }

    private void OnEnable()
    {
        _SoundSlider.onValueChanged.AddListener(OnVolumeChanged);
        _Muter.onValueChanged.AddListener(OnMuteChanged);
    }

    private void OnDisable()
    {
        _SoundSlider.onValueChanged.RemoveListener(OnVolumeChanged);
        _Muter.onValueChanged.RemoveListener(OnMuteChanged);
    }

    private void ApplyMusicVolume()
    {
        float decibels = _IsMuted ? -80f : Mathf.Log10(_SoundSlider.value) * 20f;
        _mixer.SetFloat(Volume, decibels);
    }

    private void OnMuteChanged(bool IsMuted)
    {
       _IsMuted = IsMuted;
        ApplyMusicVolume();
    }
}
