using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MidiPlayerTK;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum TimingEntryType {
    washerSpawn,
    vignetteZero,
    vignetteFull,
    vignetteOpen,
    vignetteClose,
    loadRank
}

public struct TimingEntry {
    public float time;
    public TimingEntryType type;
    public GameObject GO;
}

public class GameManager: MonoBehaviour {
    [SerializeField] private GameObject paddle;
    private Animator paddleAnimator;

    [SerializeField] private GameObject pedestal;
    private Animator pedestalAnimator;

    [SerializeField] private GameObject washersPrefab;
    [SerializeField] private Transform washersSpawnpoint;
    [SerializeField] private List<GameObject> activeWashers;

    [SerializeField] private GameObject pelletPrefab;
    [SerializeField] private Transform pelletSpawnpoint;
    [SerializeField] private GameObject spawnedPellet;
    [SerializeField] private GameObject vignetteObject;

    [SerializeField] private TextAsset midiAsset;
    [SerializeField] private int washerSpawnEventCCNumber;
    [SerializeField] private int vignetteEventCCNumber;
    private TimingEntry[] timingEntries;
    private double startTime;
    [SerializeField] private TimingInfo[] washerHitInfo;
    private int nextSpawnIndex;

    [SerializeField] private AudioSource backgroundMusic;
    [SerializeField] private AudioSource hitsMusic;
    [SerializeField] private AudioSource pelletMissAudio;

    [SerializeField] private Fader fadeIn;

    void Awake() {
        activeWashers = new();
        nextSpawnIndex = -1;
        startTime = -1d;

        List<TimingEntry> timingEntriesList = new();
        List<TimingInfo> washerHitInfoList = new();

        MidiLoad midi = new() {KeepNoteOff = true, MPTK_KeepNoteOff = true, MPTK_KeepEndTrack = true};
        midi.MPTK_Load(midiAsset.bytes);

        if (midi.MPTK_MidiEvents == null || midi.MPTK_MidiEvents.Count == 0) {
            Debug.LogError("File read yielded 0 events");
            return;
        }
        midi.MPTK_CalculateTiming();

        int initialMicrosecondsPerQuarterNote = (int)(60000000d / midi.MPTK_InitialTempo);
        int currentMicrosecondsPerQuarterNote = initialMicrosecondsPerQuarterNote;

        int spawnIndex = 0;

        foreach (MPTKEvent ev in midi.MPTK_MidiEvents) {
            if (ev.Meta == MPTKMeta.SetTempo) {
                currentMicrosecondsPerQuarterNote = ev.Value;
            }
            if (ev.Command == MPTKCommand.ControlChange && (int)ev.Controller == vignetteEventCCNumber) {
                switch (ev.Value) {
                    case 0:
                        timingEntriesList.Add(new TimingEntry() {time = ev.RealTime, type = TimingEntryType.vignetteZero});
                    break;
                    case 127:
                        timingEntriesList.Add(new TimingEntry() {time = ev.RealTime, type = TimingEntryType.vignetteFull});
                    break;
                    default:
                        if (ev.Value > 63) timingEntriesList.Add(new TimingEntry() {time = ev.RealTime, type = TimingEntryType.vignetteClose});
                        else timingEntriesList.Add(new TimingEntry() {time = ev.RealTime, type = TimingEntryType.vignetteOpen});
                    break;
                } 
            }
            if (ev.Command == MPTKCommand.ControlChange && (int)ev.Controller == washerSpawnEventCCNumber) {
                double speed = ev.Value / 32d * ((double)initialMicrosecondsPerQuarterNote / currentMicrosecondsPerQuarterNote);
                double time = ev.RealTime - 750d / (1.1d * speed);
                timingEntriesList.Add(new TimingEntry() {time = (float)time, type = TimingEntryType.washerSpawn, GO = SpawnWasher((float)speed, spawnIndex)});
                washerHitInfoList.Add(TimingInfo.Ignored);
                spawnIndex++;
            }
        }
        timingEntriesList.Add(new TimingEntry() {time = midi.MPTK_DurationMS + 1000f, type = TimingEntryType.vignetteClose});
        timingEntriesList.Add(new TimingEntry() {time = midi.MPTK_DurationMS + 1500f, type = TimingEntryType.loadRank});
        timingEntries = timingEntriesList.ToArray();
        washerHitInfo = washerHitInfoList.ToArray();
        if (timingEntries.Length > 0) {
            nextSpawnIndex = 0;
        } else {
            Debug.LogWarning($"Loading file {midiAsset.name} generated 0 spawn events.");  
        }
    }

    void Start() {
        paddleAnimator = paddle.GetComponent<Animator>();
        pedestalAnimator = pedestal.GetComponent<Animator>();
        pedestal.GetComponent<Pedestal>().onToSpawnPellet += SpawnPellet;
        pedestal.GetComponent<Pedestal>().onPelletReady += OnPelletReady;
        paddle.GetComponent<Paddle>().onPelletLaunched += OnPelletLaunched;
        vignetteObject.SetActive(false);

        fadeIn.StartFade(FadeType.In);
        fadeIn.OnFadeEnded += StartGameplay;    
    }

    void StartGameplay() {
        backgroundMusic.Play();
        hitsMusic.Play();
        startTime = Time.timeAsDouble;
    }

    void Update() {
        if (nextSpawnIndex == -1 || startTime == -1d) return;
        while ((Time.timeAsDouble - startTime) * 1000d > timingEntries[nextSpawnIndex].time) {
            TimingEntry entry = timingEntries[nextSpawnIndex];
            switch (entry.type) {
                case TimingEntryType.washerSpawn:
                    GameObject washer = timingEntries[nextSpawnIndex].GO;
                    washer.SetActive(true);
                    activeWashers.Add(washer);
                break;
                case TimingEntryType.vignetteZero:
                    vignetteObject.SetActive(false);
                break;
                case TimingEntryType.vignetteFull:
                    vignetteObject.SetActive(true);
                break;
                case TimingEntryType.vignetteOpen:
                    vignetteObject.GetComponent<Animator>().SetTrigger("OpenSpotlight");
                break;
                case TimingEntryType.vignetteClose:
                    vignetteObject.GetComponent<Animator>().SetTrigger("CloseSpotlight");
                break;
                case TimingEntryType.loadRank:
                    LoadRank();
                break;
            }
            if (++nextSpawnIndex >= timingEntries.Length) {
                nextSpawnIndex = -1;
                return;
            }
        }
    }

    public void OnPlayerAction(InputAction.CallbackContext context) {
        if (context.started) {
            paddleAnimator.SetBool("playerAction", true);
        } else if (context.canceled) {
            paddleAnimator.SetBool("playerAction", false);
        }
    }

    public void OnPelletLaunched() {
        if (!spawnedPellet || !spawnedPellet.GetComponent<Pellet>().isReady) return;
        if (activeWashers.Count == 0) {
            PelletMiss();
        } else {
            GameObject hitWasher = activeWashers.FirstOrDefault(washerGO => {
                Washers washer = washerGO.GetComponent<Washers>();
                return washer.CurrentTiming != TimingInfo.Ignored && washer.isHit == false;});
            if (hitWasher) {
                PelletHit(hitWasher);
            } else {
                PelletMiss();
            }
        }
        pedestalAnimator.SetTrigger("LoadNewPellet");
    }

    public void PelletHit(GameObject hitWasher) {
        Washers washer = hitWasher.GetComponent<Washers>();
        washer.isHit = true;
        Transform pivot = hitWasher.transform.GetChild(0).transform;
        spawnedPellet.transform.SetParent(pivot);
        spawnedPellet.transform.localPosition = Vector3.zero;
        switch (washer.CurrentTiming) {
            case TimingInfo.Good:
                hitsMusic.mute = false;
                hitWasher.GetComponent<Animator>().Play("Perfect Hit");
                spawnedPellet.GetComponent<Pellet>().EnableTrails(true);
                washerHitInfo[washer.IndexInWasherList] = TimingInfo.Good;
                StartCoroutine(WaitAndRunAction(0.5f, () => {hitsMusic.mute = true;}));
                StartCoroutine(WaitAndRunAction(0.05f, () => {spawnedPellet.GetComponent<Pellet>().EnableTrails(false);}));
                break;
            case TimingInfo.Bad:
                hitWasher.GetComponent<Animator>().Play("Bad Hit");
                spawnedPellet.GetComponent<Pellet>().EnableTrails(false);
                washerHitInfo[washer.IndexInWasherList] = TimingInfo.Bad;
                break;
        }
    }

    public void PelletMiss() {
        if (spawnedPellet) {
            spawnedPellet.transform.SetParent(null, true);
            spawnedPellet.GetComponent<Animator>().Play("Pellet Launch");
            Pellet pellet = spawnedPellet.GetComponent<Pellet>();
            pellet.isLaunched = true;
            pellet.EnableTrails(true);
            pelletMissAudio.Play();
        }
    }

    public void SpawnPellet() {
        spawnedPellet = Instantiate(pelletPrefab, pelletSpawnpoint);
        spawnedPellet.GetComponent<Pellet>().onToRemovePellet += DestroyPellet;
    }

    public void DestroyPellet(GameObject pellet) {
        Destroy(pellet);
    }

    public void OnPelletReady() {
        if (!spawnedPellet) return;
        Pellet pellet = spawnedPellet.GetComponent<Pellet>();
        pellet.EnableTrails(true);
        pellet.isReady = true;
        spawnedPellet.GetComponent<Animator>().SetTrigger("Ready");
    }

    public GameObject SpawnWasher(float speed, int index) {
        GameObject newWasherGO = Instantiate(washersPrefab, washersSpawnpoint);
        Washers newWasher = newWasherGO.GetComponent<Washers>();
        newWasherGO.transform.localPosition = Vector3.zero;
        newWasher.Speed = speed;
        newWasher.IndexInWasherList = index;
        newWasher.onToRemoveWasher += OnToRemoveWasher;
        newWasherGO.SetActive(false);
        return newWasherGO;
    }

    public void OnToRemoveWasher(GameObject washer) {
        activeWashers.Remove(washer);
        Destroy(washer, 1f);
    }

    public IEnumerator WaitAndRunAction(float time, Action action) {
        yield return new WaitForSeconds(time);
        action.Invoke();
    }

    public void LoadRank() {
        SessionInfo sessionInfo = FindFirstObjectByType<SessionInfo>();
        sessionInfo.hitInfo = washerHitInfo;

        SceneManager.LoadScene("Results");       
    }
}