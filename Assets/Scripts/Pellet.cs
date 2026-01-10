using System;
using UnityEngine;

public class Pellet : MonoBehaviour
{
    public Action<GameObject> onToRemovePellet;
    private TrailRenderer[] trails;
    [SerializeField] private float launchSpeed;
    public bool isReady;
    public bool isLaunched;

    public void Awake() {
        trails = GetComponentsInChildren<TrailRenderer>();
    }

    public void EnableTrails(bool state) {
        foreach (TrailRenderer trail in trails) {
            trail.emitting = state;
        }
    }

    public void Remove() {
        onToRemovePellet?.Invoke(gameObject);
    }

    public void Update() {
        if (isLaunched) transform.Translate(launchSpeed * Time.deltaTime * Vector3.right);
    }
}
