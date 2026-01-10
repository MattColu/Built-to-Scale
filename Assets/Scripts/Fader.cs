using System;
using UnityEngine;
using UnityEngine.UI;

public enum FadeType {
    In,
    Out
}

public class Fader: MonoBehaviour {
    [SerializeField] private AnimationCurve fadeCurve;
    private float startTime;
    private bool fadingInProgress;
    private Color startColor;
    private Color endColor;
    private Image image;
    public Action OnFadeEnded;

    public void Awake() {
        fadingInProgress = false;
    }

    public void StartFade(FadeType type) {
        StartFade(type, Color.black);
    }

    public void StartFade(FadeType type, Color color) {
        fadingInProgress = true;
        GameObject fadeObject = new();
        fadeObject.transform.SetParent(transform);
        switch (type) {
            case FadeType.In:
                fadeObject.name = "Fade in";
                startColor = new(color.r, color.g, color.b, 1f);
                endColor = new(color.r, color.g, color.b, 0f);
                break;
            case FadeType.Out:
                fadeObject.name = "Fade out";
                startColor = new(color.r, color.g, color.b, 0f);
                endColor = new(color.r, color.g, color.b, 1f);
                break;
        }
        image = fadeObject.AddComponent<Image>();
        image.rectTransform.localPosition = Vector2.zero;
        image.rectTransform.sizeDelta = Vector2.zero;
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        startTime = Time.time;
    }

    public void Update() {
        if (fadingInProgress) {
            float progress = Time.time - startTime;
            if (progress > fadeCurve.length) {
                fadingInProgress = false;
                OnFadeEnded?.Invoke();
                return;
            }
            image.color = Color.Lerp(startColor, endColor, fadeCurve.Evaluate(Time.time - startTime));
        }
    }
}
