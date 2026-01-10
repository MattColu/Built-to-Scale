using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class Vignette: Image {
    [SerializeField] private float holeRadius;
    [SerializeField] private Vector2 holeCoordinates;

    protected override void Start() {
        base.Start();
        Rect rect = GetComponent<RectTransform>().rect;
        material.SetVector("_ObjectDimensions", new (rect.width, rect.height));
    }
    
    private void Update() {
        material.SetFloat("_HoleRadius", holeRadius);
        material.SetVector("_HoleCoordinates", holeCoordinates);
    }
}
