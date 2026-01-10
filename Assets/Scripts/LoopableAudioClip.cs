using UnityEngine;

[CreateAssetMenu(fileName = "LoopableAudioClip", menuName = "Scriptable Objects/LoopableAudioClip")]
public class LoopableAudioClip: ScriptableObject {
    public AudioClip Clip;
    public double loopTime;
}