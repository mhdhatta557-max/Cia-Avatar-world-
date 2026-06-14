using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }

    [SerializeField] private PlayerController playerController;
    private LocalizationManager localizationManager;
    private QuestManager questManager;
    private InventorySystem inventorySystem;
    private AudioManager audioManager;

    private bool isPaused = false;

    void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }
    }

    void Start() {
        InitializeGame();
    }

    void InitializeGame() {
        localizationManager = GetComponent<LocalizationManager>();
        questManager = GetComponent<QuestManager>();
        inventorySystem = GetComponent<InventorySystem>();
        audioManager = GetComponent<AudioManager>();
        LoadGameData();
        Debug.Log("Game initialized!");
    }

    void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            TogglePause();
        }
    }

    public void TogglePause() {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void LoadGameData() {
        string characterJson = PlayerPrefs.GetString("character_data", "");
        if (!string.IsNullOrEmpty(characterJson)) {
            playerController.LoadCharacterData(characterJson);
        }
        questManager.LoadQuestProgress();
        string language = PlayerPrefs.GetString("language", "id");
        localizationManager.SetLanguage(language);
    }

    public void SaveGameData() {
        playerController.SaveCharacterData();
        questManager.SaveQuestProgress();
    }

    public void QuitGame() {
        SaveGameData();
        Application.Quit();
    }

    public bool IsPaused => isPaused;
}
