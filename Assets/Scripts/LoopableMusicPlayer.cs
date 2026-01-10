using UnityEngine;

public class LoopableMusicPlayer : MonoBehaviour {
    [SerializeField] private LoopableAudioClip LoopableClip;
    private double nextLoopTime;
    private AudioSource[] audioSources;
    private double clipLength;
    private int seekSample;
    private int flipAudioSource = 0;
    public bool IsPlaying {private set; get;}
    private bool isFadingOut;
    private float fadeTime;

    public void Awake() {
        audioSources = new[]{gameObject.AddComponent<AudioSource>(), gameObject.AddComponent<AudioSource>()};
    }

    public void Play(LoopableAudioClip clip) {
        LoopableClip = clip;
        Play();
    }

    public void Play() {
        if (!LoopableClip) return;
        foreach (AudioSource audioSource in audioSources) {
            audioSource.clip = LoopableClip.Clip;
        }
        clipLength = (double)LoopableClip.Clip.samples / LoopableClip.Clip.frequency;
        seekSample = (int)(LoopableClip.loopTime * LoopableClip.Clip.frequency);
        nextLoopTime = AudioSettings.dspTime + clipLength;
        audioSources[flipAudioSource].PlayOneShot(LoopableClip.Clip);
        IsPlaying = true;
    }

    public void Stop() {
        audioSources[flipAudioSource].Stop();
        IsPlaying = false;
    }

    public void FadeOut(float timeInSeconds) {
        isFadingOut = true;
        fadeTime = timeInSeconds;
    }

    void Update() {
        if (!IsPlaying) return;
        if (isFadingOut) {
            foreach (AudioSource audioSource in audioSources) {
                audioSource.volume -= Time.deltaTime / fadeTime;
                if (audioSource.volume < 0f) {
                    audioSource.volume = 0f;
                    audioSource.Stop();
                    isFadingOut = false;
                    IsPlaying = false;
                }
            }
        }
        
        double time = AudioSettings.dspTime;

        if (time > nextLoopTime - 1.0f) {
            flipAudioSource = 1 - flipAudioSource;
            audioSources[flipAudioSource].timeSamples = seekSample;
            audioSources[flipAudioSource].PlayScheduled(nextLoopTime);
            nextLoopTime = nextLoopTime + clipLength - LoopableClip.loopTime;
        }
    }
}
