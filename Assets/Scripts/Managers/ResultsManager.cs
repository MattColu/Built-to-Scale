using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using UnityEngine.UI;

public enum Rank {
    TryAgain,
    OK,
    Superb
}

public struct EvaluationSegment {
    public int startIndex;
    public int endIndex;
    public float minimumPercentageForSuccess;
}

public class ResultsManager: MonoBehaviour {

    [SerializeField] private Rank rank;
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource FXAudioSource;
    private SessionInfo sessionInfo;
    private TimingInfo[] washerHitInfo;
    [SerializeField] private bool waiting;
    private bool isInEpilogue;

    [SerializeField] private AudioClip clickDown;
    [SerializeField] private AudioClip clickUp;

    [Header("Rank")]
    [SerializeField] private GameObject rankPanel;
    [SerializeField] private PlayableDirector director;
    [SerializeField] private TimelineAsset showRank;
    [SerializeField] private TimelineAsset regularRank;
    [SerializeField] private TimelineAsset tryAgainPlusRank;
    [SerializeField] private TimelineAsset fadeoutRankAndEpilogue;
    [SerializeField] private MultipleLineLocalizedText judgementText;
    [SerializeField] private LocalizeStringEvent encouragementText;
    [SerializeField] private LoopableMusicPlayer loopableMusicPlayer;
    [SerializeField] private LoopableAudioClip[] loopableAudioClips;
    [SerializeField] private AudioClip[] rankAudioClips;
    [SerializeField] private AudioClip tryAgainPlusAudioClip;
    [SerializeField] private GameObject retryBubble;
    [SerializeField] private LocalizeSpriteEvent rankImage;
    [SerializeField] private LocalizedSprite[] rankImageReferences;
    private bool totalPassed;
    private bool basicsPassed;
    private bool darkPassed;  
    private bool finalePassed;
    private EvaluationSegment entireSongEvaluation = new(){startIndex = 0, endIndex = 31, minimumPercentageForSuccess = 0.75f};
    private EvaluationSegment basicsEvaluation = new(){startIndex = 0, endIndex = 23, minimumPercentageForSuccess = 0.75f};
    private EvaluationSegment darkEvaluation = new(){startIndex = 23, endIndex = 30, minimumPercentageForSuccess = 0.85f};
    private EvaluationSegment finaleEvaluation = new(){startIndex = 30, endIndex = 31, minimumPercentageForSuccess = 1f};
    [SerializeField] private LocalizedString[] tryAgainText;
    [SerializeField] private LocalizedString[] okText;
    [SerializeField] private LocalizedString basicsText;
    [SerializeField] private LocalizedString darkText;
    [SerializeField] private LocalizedString finaleText;

    [Header("Epilogue")]
    [SerializeField] private GameObject epiloguePanel;
    [SerializeField] private TimelineAsset epilogueFadeout;
    [SerializeField] private Image epilogueImage;
    [SerializeField] private LocalizeStringEvent epilogueText;
    [SerializeField] private Sprite[] epilogueMiniatures;
    [SerializeField] private LocalizedString[] epilogueTextReferences;
    [SerializeField] private AudioClip[] epilogueAudioClips;
    

    public void Awake() {
        sessionInfo = FindFirstObjectByType<SessionInfo>();
        washerHitInfo = sessionInfo.hitInfo;
    }

    public void Start() {
        rank = Evaluate();
        SetupRank();
        director.Play(showRank);
    }

    public void OnPlayerAction(InputAction.CallbackContext context) {
        if (!waiting) return;
        if (context.started) {
            FXAudioSource.PlayOneShot(clickDown);
        } else if (context.canceled) {
            FXAudioSource.PlayOneShot(clickUp);
            if (!isInEpilogue) {
                SetupEpilogue();
                director.Play(fadeoutRankAndEpilogue);
            } else {
                director.Play(epilogueFadeout);
            }
        }
    }

    public void OnEmitRankSound() {
        PlayerPrefs.SetInt(sessionInfo.playerPrefsKey, (int)rank);
        PlayerPrefs.Save();
        sessionInfo.rank = (int)rank;
        if (rank == Rank.TryAgain && (basicsPassed || darkPassed || finalePassed)) {
            FXAudioSource.PlayOneShot(tryAgainPlusAudioClip);
            director.Play(tryAgainPlusRank);
        } else {
            FXAudioSource.PlayOneShot(rankAudioClips[(int)rank]);
            director.Play(regularRank);
        }
    }

    public void OnPlayRankMusic() {
        loopableMusicPlayer.Play(loopableAudioClips[(int)rank]);
        waiting = true;
    }

    public void OnFadeoutRankMusic() {
        loopableMusicPlayer.FadeOut(1f);
        waiting = false;
    }

    public void OnPlayEpilogueJingle() {
        musicAudioSource.PlayOneShot(epilogueAudioClips[(int)rank]);
        waiting = true;
    }

    public void OnEpilogueFadeoutFinished() {
        SceneManager.LoadScene("Main Menu");
    }

    public void SetupRank() {
        rankImage.AssetReference = rankImageReferences[(int)rank];

        List<LocalizedString> okTextList = new();
        if (basicsPassed) okTextList.Add(basicsText);
        if (darkPassed) okTextList.Add(darkText);
        if (finalePassed) okTextList.Add(finaleText);
        
        switch (rank) {
            case Rank.Superb: 
                judgementText.SetLocalizedStrings(basicsText, darkText, finaleText);
                break;
            case Rank.OK:
                judgementText.SetLocalizedStrings(okTextList.ToArray());
                break;
            case Rank.TryAgain:
                if (!basicsPassed) {
                    judgementText.SetLocalizedStrings(tryAgainText);
                } else {
                    judgementText.SetLocalizedStrings(tryAgainText[0]);
                }
                if (basicsPassed || darkPassed || finalePassed) {
                    encouragementText.StringReference = okTextList.Last();                    
                }
                break;
        }
    }

    public void SetupEpilogue() {
        epilogueImage.sprite = epilogueMiniatures[(int)rank];
        epilogueText.StringReference = epilogueTextReferences[(int)rank];
        isInEpilogue = true;
    }

    public Rank Evaluate() {
        totalPassed = EvaluateSegment(entireSongEvaluation);
        basicsPassed = EvaluateSegment(basicsEvaluation);
        darkPassed = EvaluateSegment(darkEvaluation);
        finalePassed = EvaluateSegment(finaleEvaluation);

        if (!totalPassed) return Rank.TryAgain;
        if (totalPassed && basicsPassed && darkPassed && finalePassed) return Rank.Superb;
        return Rank.OK;
    }

    public bool EvaluateSegment(EvaluationSegment segment) {
        TimingInfo[] relevantHits = washerHitInfo[segment.startIndex..segment.endIndex];
        float total = relevantHits.Sum(hit => hit switch {
            TimingInfo.Bad => 0.5f,
            TimingInfo.Good => 1f,
            _ => 0f});
        return total / relevantHits.Length >= segment.minimumPercentageForSuccess;
    }
}
