using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlameAudio : MonoBehaviour
{
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = this.GetComponent<AudioSource>();
        MusicData data = GameDataMgr.Instance.musicData;
        audioSource.mute = !data.audio;
        audioSource.volume = data.audioValue;
    }
}
