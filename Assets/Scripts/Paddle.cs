using System;
using UnityEngine;

public class Paddle: MonoBehaviour {
    public Action onPelletLaunched;

    public void LaunchPellet() {
        onPelletLaunched?.Invoke();
    }
}
