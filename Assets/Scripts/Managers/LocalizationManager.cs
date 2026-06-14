using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class LocalizationManager : MonoBehaviour {
    public static LocalizationManager Instance { get; private set; }

    private Dictionary<string, Dictionary<string, string>> localizationData = new Dictionary<string, Dictionary<string, string>>();
    private string currentLanguage = "id";
    private string[] supportedLanguages = { "id", "en" };

    void Awake() {
        if (Instance == null) {
            Instance = this;
        }
    }

    void Start() {
        LoadLocalization();
        string savedLanguage = PlayerPrefs.GetString("language", "id");
        SetLanguage(savedLanguage);
    }

    public void LoadLocalization() {
        foreach (string langCode in supportedLanguages) {
            localizationData[langCode] = new Dictionary<string, string>();
        }
    }

    public void SetLanguage(string languageCode) {
        if (System.Array.Exists(supportedLanguages, lang => lang == languageCode)) {
            currentLanguage = languageCode;
            PlayerPrefs.SetString("language", languageCode);
            PlayerPrefs.Save();
        }
    }

    public string GetText(string key) {
        return key;
    }

    public string GetCurrentLanguage() => currentLanguage;
}
