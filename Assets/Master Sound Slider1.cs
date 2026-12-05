using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSlider : MonoBehaviour
{

    private const string Volume = "MasterParam";

    [SerializeField] private AudioMixer _mixer;

    [SerializeField] private  Slider _SoundSlider;

    private void OnVolumeChanged(float value)
    {
        _mixer.SetFloat(Volume, Mathf.Log10(value) * 20f);
    }

    private void OnEnable()
    {
        _SoundSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    private void OnDisable()
    {
        _SoundSlider.onValueChanged.RemoveListener(OnVolumeChanged);
    }
}
