using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public struct LevelInfo {
    public LocalizedString title;
    public LocalizedString description;
    public SceneAsset loadingScene;
    public SceneAsset levelScene;
    public MainMenuButton levelButton;
    public string playerPrefsKey;
    public int rank;
}

public enum VolumeLevel {
    Mute,
    Low,
    Medium,
    High
}

public class MainMenuManager: MonoBehaviour {
    [SerializeField] private GameObject levelInfoHolder;
    [SerializeField] private LocalizeStringEvent levelInfoTitle;
    [SerializeField] private LocalizeStringEvent levelInfoDescription;
    [SerializeField] private LocalizeSpriteEvent levelInfoRank;
    [SerializeField] private LevelInfo[] levelInfoArray;
    [SerializeField] private LocalizedSprite[] miniRanks;
    [SerializeField] private GameObject title;
    [SerializeField] private Fader fader;
    [SerializeField] private MultiButton languageButton;
    [SerializeField] private MultiButton volumeButton;
    [SerializeField] private LoopableMusicPlayer backgroundMusic;
    [SerializeField] private AudioSource fxAudioSource;
    [SerializeField] private AudioClip levelSelectClip;
    private VolumeLevel volumeLevel;

    public void Start() {
        languageButton.SetStartingButton(LocalizationSettings.SelectedLocale.Identifier.Code);
        SessionInfo sessionInfo = FindAnyObjectByType<SessionInfo>();
        if (sessionInfo) {
            volumeButton.SetStartingButton((int)sessionInfo.volumeLevel);
            SetVolumeLevel((int)sessionInfo.volumeLevel);
            SetSelectedLevel(sessionInfo.levelNumber);
            int currentRank = levelInfoArray[sessionInfo.levelNumber].rank;
            if (sessionInfo.rank > currentRank) levelInfoArray[sessionInfo.levelNumber].rank = sessionInfo.rank;
            Destroy(sessionInfo.gameObject);
        } else {
            SetVolumeLevel((int)VolumeLevel.Mute);
            SetSelectedLevel(-1);
            for (int i = 0; i < levelInfoArray.Length; i++) {
                levelInfoArray[i].rank = PlayerPrefs.GetInt(levelInfoArray[i].playerPrefsKey);
            }
        }
    }

    public void ResetPlayerPrefs() {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    public void CreateSessionInfo(LevelInfo levelInfo, int selectedLevel) {
        GameObject sessionInfo = new("Session Info");
        SessionInfo info = sessionInfo.AddComponent<SessionInfo>();
        info.scene = levelInfo.levelScene;
        info.levelNumber = selectedLevel;
        info.playerPrefsKey = levelInfo.playerPrefsKey;
        info.volumeLevel = volumeLevel;
        DontDestroyOnLoad(sessionInfo);
    }

    public void SetSelectedLevel(int levelNumber) {
        if (levelNumber == -1) {
            title.GetComponent<Image>().enabled = true;
            levelInfoHolder.SetActive(false);
            foreach (LevelInfo info in levelInfoArray) {
                info.levelButton.OnClickedOutside();
                info.levelButton.SetStartingButton(0);
            }
        } else {
            levelInfoTitle.StringReference = levelInfoArray[levelNumber].title;
            levelInfoDescription.StringReference = levelInfoArray[levelNumber].description;
            levelInfoRank.AssetReference = miniRanks[levelInfoArray[levelNumber].rank];
            title.GetComponent<Image>().enabled = false;
            levelInfoHolder.SetActive(true);
        }
    }

    public void StartLevel(int levelNumber) {
        CreateSessionInfo(levelInfoArray[levelNumber], levelNumber);
        fader.StartFade(FadeType.Out);
        fader.OnFadeEnded += () => SceneManager.LoadScene(levelInfoArray[levelNumber].loadingScene.name);
        backgroundMusic.FadeOut(0.5f);
        fxAudioSource.PlayOneShot(levelSelectClip);
    }

    public void SetLocale(string locale) {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales.Find(loc => loc.Identifier.Code == locale);
    }

    public void SetVolumeLevel(int level) {
        volumeLevel = (VolumeLevel)level;
        switch (volumeLevel) {
            case VolumeLevel.Mute:
                AudioListener.volume = 0f;
                break;
            case VolumeLevel.Low:
                AudioListener.volume = 0.1f;
                break;
            case VolumeLevel.Medium:
                AudioListener.volume = 0.25f;
                break;
            case VolumeLevel.High:
                AudioListener.volume = 0.5f;
                break;
        }
        title.GetComponent<Animator>().SetBool("Muted", volumeLevel == VolumeLevel.Mute);
        if (volumeLevel == VolumeLevel.Mute) {
            backgroundMusic.Stop();
        } else {
            if (!backgroundMusic.IsPlaying) backgroundMusic.Play();
        }
    }
}