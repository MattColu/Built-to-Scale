using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ExtraButton: Button {
    [SerializeField] private AudioSource fxSource;
    [SerializeField] private AudioClip pointerDownClip;
    [SerializeField] private string pointerDownTrigger;    
    [SerializeField] private AudioClip pointerUpClip;
    [SerializeField] private string pointerUpTrigger;
    private bool isPointerInside;
    public Action<string> OnAnyButtonEventTrigger;
    public Action<string, bool> OnAnyButtonEventBool;

    public override void OnPointerDown(PointerEventData eventData) {
        base.OnPointerDown(eventData);
        if (TryGetComponent<Animator>(out Animator animator)) animator.SetTrigger(pointerDownTrigger);
        if (pointerDownClip && isPointerInside) fxSource.PlayOneShot(pointerDownClip);
        OnAnyButtonEventBool?.Invoke("PointerDown", true);
    }
    public override void OnPointerUp(PointerEventData eventData) {
        base.OnPointerUp(eventData);
        if (TryGetComponent<Animator>(out Animator animator)) animator.SetTrigger(pointerUpTrigger);
        if (pointerUpClip && isPointerInside) fxSource.PlayOneShot(pointerUpClip);
        OnAnyButtonEventBool?.Invoke("PointerDown", false);
    }

    public override void OnPointerEnter(PointerEventData eventData) {
        isPointerInside = true;
        base.OnPointerEnter(eventData);
        OnAnyButtonEventBool?.Invoke("PointerInside", true);
    }

    public override void OnPointerExit(PointerEventData eventData) {
        isPointerInside = false;
        base.OnPointerExit(eventData);
        OnAnyButtonEventBool?.Invoke("PointerInside", false);
    }
}
