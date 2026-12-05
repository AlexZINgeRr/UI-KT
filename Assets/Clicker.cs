using UnityEngine;
using UnityEngine.UI;

public class Clicker : MonoBehaviour
{
    [SerializeField]
    private Button _button;
    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private AudioClip _clickClip;

    private void OnEnable()
    {
        _button.onClick.AddListener(PlayClick);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(PlayClick);
    }

    private void PlayClick()
    {

        _audioSource.PlayOneShot(_clickClip);
    }

}
