using UnityEngine;

public class AudioManager : MonoBehaviour {
    public static AudioManager Instance { get; private set; }

    void Awake() {
        if (Instance == null) {
            Instance = this;
        }
    }

    public void PlayMusic(string clipName) {
        // Play music
    }

    public void PlaySFX(string clipName) {
        // Play sound effect
    }
}
