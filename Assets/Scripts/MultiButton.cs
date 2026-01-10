using UnityEngine;
using UnityEngine.UI;

public class MultiButton: MonoBehaviour {
    [SerializeField] protected ExtraButton[] buttons;
    [SerializeField] protected int startingButton;
    protected int index;

    public virtual void Start() {
        index = startingButton;
        for (int i = 0; i < buttons.Length; i++) {
            buttons[i].gameObject.SetActive(i == index);
            buttons[i].onClick.RemoveListener(Next);
            buttons[i].onClick.AddListener(Next);
        }
    }

#if UNITY_EDITOR
    public void OnValidate() {
#else
    public void Awake() {
#endif 
        buttons = GetComponentsInChildren<ExtraButton>();
    }

    public virtual void SetStartingButton(string name) {
        SetStartingButton(transform.Find(name).GetSiblingIndex());
    }

    public virtual void SetStartingButton(int index) {
        startingButton = index;
        Start();
    }

    public virtual void Next() {
        buttons[index].gameObject.SetActive(false);
        index = (index + 1) % buttons.Length;
        buttons[index].gameObject.SetActive(true);
    }
}
