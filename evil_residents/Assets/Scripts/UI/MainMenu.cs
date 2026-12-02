using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public AudioClip menuMusic;
    private AudioSource audioSource;
    private bool inMenu = true;
    
    void Start()
    {
        // Pause the game on start
        Time.timeScale = 0f;

        // Auto-create AudioSource for menu music
        audioSource = gameObject.AddComponent<AudioSource>();
        if (menuMusic != null)
        {
            audioSource.clip = menuMusic;
            audioSource.loop = true;
            // Use ignoreListenerPause so it plays even when timescale might pause things (optional, but robust)
            audioSource.ignoreListenerPause = true;
            audioSource.Play();
        }
    }

    private void OnGUI()
    {
        if (inMenu)
        {
            // Unlock cursor so we can click the button
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Dark blood-red tinted background
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), MakeTex(2, 2, new Color(0.05f, 0, 0, 0.95f)));

            // Title
            GUIStyle titleStyle = new GUIStyle();
            titleStyle.fontSize = 120;
            titleStyle.normal.textColor = new Color(0.7f, 0, 0, 1f); // Bloody red
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.fontStyle = FontStyle.Bold;
            GUI.Label(new Rect(0, -120, Screen.width, Screen.height), "EVIL RESIDENTS", titleStyle);

            // Start button
            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = 40;
            buttonStyle.normal.textColor = Color.white;
            
            float btnWidth = 300f;
            float btnHeight = 80f;
            float btnX = (Screen.width - btnWidth) / 2f;
            float btnY = (Screen.height / 2f) + 50f;

            if (GUI.Button(new Rect(btnX, btnY, btnWidth, btnHeight), "START", buttonStyle))
            {
                inMenu = false;
                Time.timeScale = 1f;

                if (audioSource != null) audioSource.Stop();

                // Lock cursor again for gameplay
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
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
