using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundButtonUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Sprite soundOn;
    [SerializeField] private Sprite soundOff;

    void Start()
    {
        UpdateIcon();
    }

    public void OnClick()
    {
        if (AudioManager.Instance.IsMuteVolume())
        {
            AudioManager.Instance.ResumeAll();
        }
        else
        {
            AudioManager.Instance.PauseAll();
        }

            UpdateIcon();
    }

    private void UpdateIcon()
    {
        icon.sprite = AudioManager.Instance.IsMuteVolume() ? soundOff : soundOn;
    }

    //public void OnClick()
    //{
    //    AudioManager.Instance.ToggleVolume();
    //    UpdateIcon();
    //}
}
