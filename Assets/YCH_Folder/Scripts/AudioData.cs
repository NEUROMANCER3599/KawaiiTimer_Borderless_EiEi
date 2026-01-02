using UnityEngine;

[CreateAssetMenu(fileName = "AudioData", menuName = "Custom Data/Audio Data")]
public class AudioData : ScriptableObject
{
    public string Clipname;
    public AudioClip Clipfile;
}
