using UnityEngine;
using System.Collections;

namespace Environment
{
    public class ExitDoor : MonoBehaviour, IInteractable
    {
        private bool isEscaping = false;
        public AudioClip escapeSound;
        
        // Track the physical insertion state of the locks
        private bool insertedKeyA = false;
        private bool insertedKeyB = false;

        public string GetInteractPrompt()
        {
            if (isEscaping) return "";

            PlayerInventory inv = FindFirstObjectByType<PlayerInventory>();
            if (inv == null) return "Missing Inventory";

            if (!insertedKeyA)
            {
                if (inv.hasKeyA) return "Press [E] to Insert Key One";
                else return "[Lock 1 requires Key One]";
            }
            
            if (!insertedKeyB)
            {
                if (inv.hasKeyB) return "Press [E] to Insert Key Two";
                else return "[Lock 2 requires Key Two]";
            }

            return "Press [E] to Open Exit Door";
        }

        public void Interact(GameObject player)
        {
            PlayerInventory inv = FindFirstObjectByType<PlayerInventory>();
            if (inv == null || isEscaping) return;

            if (!insertedKeyA && inv.hasKeyA)
            {
                insertedKeyA = true;
                return; // Stop here, so they have to press E again for the next lock
            }

            if (insertedKeyA && !insertedKeyB && inv.hasKeyB)
            {
                insertedKeyB = true;
                return;
            }

            // Both keys inserted, time to escape!
            if (insertedKeyA && insertedKeyB)
            {
                StartCoroutine(EscapeRoutine());
            }
        }

        private IEnumerator EscapeRoutine()
        {
            isEscaping = true;
            Debug.Log("<color=green>YOU UNLOCKED THE DOOR AND ESCAPED!</color>");

            if (escapeSound != null)
                AudioSource.PlayClipAtPoint(escapeSound, transform.position);

            Time.timeScale = 0f; // Freeze game
            yield return null;
        }

        private void OnGUI()
        {
            if (isEscaping)
            {
                // Unlock cursor
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                // Dark background
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), MakeTex(2, 2, new Color(0, 0, 0, 0.7f)));

                GUIStyle style = new GUIStyle();
                style.fontSize = 80;
                style.normal.textColor = Color.green;
                style.alignment = TextAnchor.MiddleCenter;

                GUI.Label(new Rect(0, -100, Screen.width, Screen.height), "YOU ESCAPED!", style);

                // Buttons setup
                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
                buttonStyle.fontSize = 30;

                float btnWidth = 250f;
                float btnHeight = 60f;
                float btnX = (Screen.width - btnWidth) / 2f;
                float btnYOffset = 50f;

                if (GUI.Button(new Rect(btnX, (Screen.height / 2f) + btnYOffset, btnWidth, btnHeight), "Play Again", buttonStyle))
                {
                    Time.timeScale = 1f;
                    UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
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
}
