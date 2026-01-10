using System;
using UnityEngine;

public class Pedestal: MonoBehaviour {
    public Action onToSpawnPellet;
    public Action onPelletReady;

    public void SpawnPellet() {
        onToSpawnPellet?.Invoke();
    }

    public void PelletReady() {
        onPelletReady?.Invoke();
    }
}