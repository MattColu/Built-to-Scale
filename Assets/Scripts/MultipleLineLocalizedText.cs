using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

[RequireComponent(typeof(TextMeshProUGUI))]
public class MultipleLineLocalizedText : MonoBehaviour {
    private string[] lines;
    private TextMeshProUGUI text;
    private LocalizeStringEvent[] localizeStringEvents;
    
    public void SetLocalizedStrings(params LocalizedString[] strings) {
        localizeStringEvents = new LocalizeStringEvent[strings.Length];
        lines = new string[strings.Length];
        for (int i = 0; i < strings.Length; i++) {
            int index = i;
            localizeStringEvents[i] = gameObject.AddComponent<LocalizeStringEvent>();
            localizeStringEvents[i].StringReference = strings[i];
            localizeStringEvents[i].OnUpdateString.RemoveAllListeners();
            localizeStringEvents[i].OnUpdateString.AddListener(newString => OnStringUpdated(newString, index));
        }
    }

    public void Awake() {
        text = GetComponent<TextMeshProUGUI>();
    }

    public void OnStringUpdated(string newString, int index) {
        lines[index] = newString;
        UpdateText();
    }

    public void UpdateText() {
        text.text = string.Join('\n', lines);
    }
}
