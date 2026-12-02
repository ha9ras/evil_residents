using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Player Health System — Tracks HP, shows damage flash, handles death.
/// Attach this to the Player root GameObject.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;

    [Header("Health & Regeneration")]
    public int maxHealth = 5;
    public int currentHealth;
    public int killsForHeal = 3;
    private int currentKills = 0;

    [Header("Damage Feedback")]
    [Tooltip("Seconds of invincibility after taking a hit.")]
    public float invincibilityDuration = 3f;
    public AudioClip deathSound;
    private float lastDamageTime = -999f;
    private float damageFlashTimer = 0f;
    private bool isDead = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void AddKill()
    {
        if (isDead) return;
        currentKills++;
        Debug.Log($"<color=cyan>Kill count: {currentKills}</color>");

        if (currentKills >= killsForHeal)
        {
            currentKills = 0;
            Heal(1);
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        
        Debug.Log($"<color=green>Regenerated {amount} Health! Current HP: {currentHealth}/{maxHealth}</color>");
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        // Check invincibility window
        if (Time.time - lastDamageTime < invincibilityDuration) return;

        lastDamageTime = Time.time;
        currentHealth -= amount;
        damageFlashTimer = 0.5f; // Show red flash for 0.5 seconds

        Debug.Log($"<color=red>Player took {amount} damage! HP: {currentHealth}/{maxHealth}</color>");

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        Debug.Log("<color=red>PLAYER IS DEAD!</color>");

        if (deathSound != null)
            AudioSource.PlayClipAtPoint(deathSound, transform.position);

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnGUI()
    {
        // Don't draw the normal HUD if the game is paused (Start Menu / Win Screen)
        // unless we are specifically on the death screen.
        if (Time.timeScale == 0f && !isDead) return;

        // === HEALTH BAR ===
        float startX = 20f;
        float startY = Screen.height - 40f;
        float segmentWidth = 30f;
        float segmentHeight = 20f;
        float gap = 5f;

        // Health Text
        GUIStyle hpStyle = new GUIStyle();
        hpStyle.fontSize = 20;
        hpStyle.fontStyle = FontStyle.Bold;
        hpStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(startX, startY - 25f, 100, 30), "HEALTH", hpStyle);

        // Draw segmented health blocks
        for (int i = 0; i < maxHealth; i++)
        {
            Rect blockRect = new Rect(startX + i * (segmentWidth + gap), startY, segmentWidth, segmentHeight);
            
            if (i < currentHealth)
            {
                // Filled block (bright green if full, switching to orange/red as it gets lower)
                Color blockColor = Color.green;
                if (currentHealth <= 2) blockColor = new Color(1f, 0.4f, 0f); // Orange
                if (currentHealth == 1) blockColor = Color.red;
                
                GUI.DrawTexture(blockRect, MakeTex(2, 2, blockColor));
            }
            else
            {
                // Empty block
                GUI.DrawTexture(blockRect, MakeTex(2, 2, new Color(0.2f, 0f, 0f, 0.8f)));
            }
        }

        // === DAMAGE FLASH (full-screen red overlay) ===
        if (damageFlashTimer > 0f)
        {
            damageFlashTimer -= Time.unscaledDeltaTime;
            float alpha = Mathf.Clamp01(damageFlashTimer / 0.5f) * 0.4f;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), MakeTex(2, 2, new Color(1, 0, 0, alpha)));
        }

        // === DEATH SCREEN ===
        if (isDead)
        {
            // Dark overlay
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), MakeTex(2, 2, new Color(0, 0, 0, 0.7f)));

            // YOU DIED text
            GUIStyle deathStyle = new GUIStyle();
            deathStyle.fontSize = 80;
            deathStyle.normal.textColor = Color.red;
            deathStyle.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(0, -50, Screen.width, Screen.height), "YOU DIED", deathStyle);

            // Unlock the cursor so the player can click
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Buttons setup
            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = 30;
            buttonStyle.normal.textColor = Color.white;

            float btnWidth = 250f;
            float btnHeight = 60f;
            float btnX = (Screen.width - btnWidth) / 2f;
            float btnYOffset = 50f;

            if (GUI.Button(new Rect(btnX, (Screen.height / 2f) + btnYOffset, btnWidth, btnHeight), "Play Again", buttonStyle))
            {
                Restart();
            }

            if (GUI.Button(new Rect(btnX, (Screen.height / 2f) + btnYOffset + 80f, btnWidth, btnHeight), "Exit", buttonStyle))
            {
                Application.Quit();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
            }
        }
    }

    // Helper to create a solid-color texture for GUI
    private Texture2D MakeTex(int width, int height, Color col)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++) pix[i] = col;
        Texture2D result = new Texture2D(width, height);
        result.SetPixels(pix);
        result.Apply();
        return result;
    }
}
