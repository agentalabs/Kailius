using UnityEngine;

public class VolumenController: MonoBehaviour {
    private AudioSource AudioSrc;

    private float AudioVolume = 1f;

    void Start () {
        AudioSrc = GetComponent<AudioSource>();
        if (SaveData.GetFloat(SaveData.AudioVolumeKey) > 0) {
            AudioVolume = SaveData.GetFloat(SaveData.AudioVolumeKey);
        } else {
            SaveData.SetFloat(SaveData.AudioVolumeKey, AudioVolume);
        }
    }

    void Update () {
        AudioSrc.volume = AudioVolume;
    }

    public void SetVolume(float vol) {
        AudioVolume = vol;
        SaveData.SetFloat(SaveData.AudioVolumeKey, AudioVolume);
    }
}
