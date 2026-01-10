using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayableDirector))]
public class LoadingManager: MonoBehaviour {
    private SessionInfo sessionInfo;
    private PlayableDirector director;
    [SerializeField] private Animator title;
    [SerializeField] Fader fadeOut;
    private AsyncOperation levelLoad;

    public void Awake() {
        sessionInfo = FindFirstObjectByType<SessionInfo>();
        director = GetComponent<PlayableDirector>();
    }

    public void Start() {
        director.Play();
        StartCoroutine(LoadSceneAsync(sessionInfo.scene));
    }

    IEnumerator LoadSceneAsync(SceneAsset scene) {
        levelLoad = SceneManager.LoadSceneAsync(scene.name);
        levelLoad.allowSceneActivation = false;

        while (!levelLoad.isDone) {
            yield return null;
        }
    }

    public void OnActivateLocalizedTitle() {
        title.Play(LocalizationSettings.SelectedLocale.Identifier.Code);
    }

    public void OnLoadingFadeoutStart() {
        fadeOut.StartFade(FadeType.Out);
        fadeOut.OnFadeEnded += () => levelLoad.allowSceneActivation = true;
        director.Stop();
    }
}