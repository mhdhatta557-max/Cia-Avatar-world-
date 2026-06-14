using UnityEngine;

public class PlayerController : MonoBehaviour {
    public static PlayerController Instance { get; private set; }

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    [SerializeField] private CharacterData characterData;
    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 moveDirection = Vector2.zero;

    public int Level => characterData.level;
    public int Health => characterData.health;
    public int MaxHealth => characterData.maxHealth;

    void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(gameObject);
        }
    }

    void Start() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        if (characterData == null) {
            characterData = new CharacterData();
        }
    }

    void Update() {
        HandleInput();
        UpdateAnimation();
    }

    void FixedUpdate() {
        Move();
    }

    void HandleInput() {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        moveDirection = new Vector2(moveX, moveY).normalized;
    }

    void Move() {
        rb.velocity = moveDirection * moveSpeed;
        if (moveDirection != Vector2.zero) {
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    void UpdateAnimation() {
        bool isMoving = moveDirection.magnitude > 0.1f;
        if (animator) {
            animator.SetBool("isMoving", isMoving);
            animator.SetFloat("moveSpeed", moveDirection.magnitude);
        }
    }

    public void AddExperience(int amount) {
        characterData.experience += amount;
        int expNeeded = characterData.level * 100;
        if (characterData.experience >= expNeeded) {
            LevelUp();
        }
    }

    public void LevelUp() {
        characterData.level++;
        characterData.experience = 0;
        characterData.maxHealth += 10;
        characterData.health = characterData.maxHealth;
    }

    public void TakeDamage(int damage) {
        characterData.health -= damage;
        if (characterData.health <= 0) {
            characterData.health = 0;
        }
    }

    public void Heal(int amount) {
        characterData.health = Mathf.Min(characterData.health + amount, characterData.maxHealth);
    }

    public void SaveCharacterData() {
        string json = JsonUtility.ToJson(characterData, true);
        PlayerPrefs.SetString("character_data", json);
    }

    public void LoadCharacterData(string json) {
        characterData = JsonUtility.FromJson<CharacterData>(json);
    }
}

[System.Serializable]
public class CharacterData {
    public string characterName = "Avatar";
    public int level = 1;
    public int experience = 0;
    public int maxHealth = 100;
    public int health = 100;
    public int mana = 50;
    public CharacterAppearance appearance = new CharacterAppearance();
}

[System.Serializable]
public class CharacterAppearance {
    public int skinToneIndex = 0;
    public int hairStyleIndex = 0;
    public int clothingStyleIndex = 0;
}
