using UnityEngine;

public class MainMenuButton: MultiButton {
    [SerializeField] Animator buttonEventsAnimator;
    [SerializeField] AudioSource fxSource;
    [SerializeField] AudioClip clickedOutsideClip;
    public bool IsOpen {private set; get;}

    public override void Start() {
        base.Start();
        foreach (ExtraButton button in buttons) {
            button.OnAnyButtonEventTrigger += OnAnyButtonEventTrigger;
            button.OnAnyButtonEventBool += OnAnyButtonEventBool;
        }
    }

    public override void Next() {
        base.Next();
        IsOpen = index != 0;
    }

    public void OnAnyButtonEventTrigger(string eventName) {
        buttonEventsAnimator.SetTrigger(eventName);
    }

    public void OnAnyButtonEventBool(string eventName, bool value) {
        buttonEventsAnimator.SetBool(eventName, value);
    }

    public void OnClickedOutside() {
        if (IsOpen) {
            buttonEventsAnimator.SetTrigger("ClickedOutside");
            fxSource.PlayOneShot(clickedOutsideClip);
        }
    }
}