using System;
using UnityEngine;

public enum TimingInfo {
    Ignored,
    Bad,
    Good
}

[RequireComponent(typeof(Animator))]
public class Washers: MonoBehaviour {
    public float Speed = 1;
    public int IndexInWasherList;
    public float ConveyorSpeed = 1;
    public TimingInfo CurrentTiming;
    public Action<GameObject> onToRemoveWasher;
    private Animator animator;
    [SerializeField] private bool isOnConveyor = false;
    public bool isHit;
    public ParticleSystem[] clickEffectParticleSystems;
    [SerializeField] private AudioSource hitAudioSource; 
    [SerializeField] private AudioClip perfectHitSound; 
    [SerializeField] private AudioClip badHitSound;
    [SerializeField] private AudioClip removeSound;


    void Awake() {
        animator = GetComponent<Animator>();
    }
    void Start() {
        animator.SetFloat("RollingSpeed", Speed);
    }

    void FixedUpdate() {
        if (isOnConveyor) transform.Translate(ConveyorSpeed * Time.fixedDeltaTime * Vector3.right);
    }

    public void Remove() {
        onToRemoveWasher?.Invoke(gameObject);
    }

    public void SetCurrentTiming(int timing) {
        GetComponent<Animator>().SetInteger("CurrentTiming", timing);
        CurrentTiming = (TimingInfo)timing;
    }

    public void IsOnConveyor() {
        isOnConveyor = true;
    }

    public void PlayPerfectHitEffects() {
        foreach (ParticleSystem ps in clickEffectParticleSystems) {
            ps.Play();
        }
        hitAudioSource.PlayOneShot(perfectHitSound);
    }

    public void PlayBadHitEffects() {
        hitAudioSource.PlayOneShot(badHitSound);
    }

    public void PlayRemoveEffects() {
        hitAudioSource.PlayOneShot(removeSound);
    }
}
