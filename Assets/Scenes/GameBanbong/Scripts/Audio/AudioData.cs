using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioData : MonoBehaviour
{
    public AudioClip bgClip;
    [Range(0f, 1f)] public float bgVolume;



    public AudioClip hitClip;
    [Range(0f, 1f)] public float hitVolume;
}
