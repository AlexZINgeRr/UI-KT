using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI; 

public class VolumeController : MonoBehaviour
{
    [Header("Ссылки на компоненты")]
    public AudioMixer audioMixer;   
    public Slider volumeSlider;   

    [Header("Настройки")]
    
    private const string MixerParameter = "MasterParam";
   
    private const float MinVolumeDb = -80f;
    
    private const string PrefsKey = "MasterParam";

    void Start()
    {
        
        float savedVolume = PlayerPrefs.GetFloat(PrefsKey, 0.7f);

        
        volumeSlider.SetValueWithoutNotify(savedVolume);

        
        ApplyVolume(savedVolume);

        
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    
    public void OnVolumeChanged(float sliderValue)
    {
        ApplyVolume(sliderValue);

        
        PlayerPrefs.SetFloat(PrefsKey, sliderValue);
        PlayerPrefs.Save();
    }


    private void ApplyVolume(float sliderValue)
    {
        float volumeDb;

       
        if (sliderValue <= 0.0001f)
        {
            volumeDb = MinVolumeDb;
        }
        else
        {
            
            volumeDb = Mathf.Log10(sliderValue) * 20f;

          
            volumeDb = Mathf.Max(volumeDb, MinVolumeDb);
        }

       
        audioMixer.SetFloat(MixerParameter, volumeDb);
    }
}