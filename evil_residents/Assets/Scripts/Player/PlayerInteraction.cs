using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Interaction Settings")]
        public float interactRange = 3f;
        public Transform cameraTransform;
        public Key interactKey = Key.E;

        void Update()
        {
            if (Time.timeScale == 0f) return;
            if (Keyboard.current == null) return;

            // When the user presses 'E'
            if (Keyboard.current[interactKey].wasPressedThisFrame)
            {
                Debug.Log("<color=white>[INTERACT] E key pressed!</color>");
                
                if (cameraTransform == null)
                {
                    Debug.LogError("[INTERACT] cameraTransform is NULL! Assign it in the Inspector!");
                    return;
                }

                if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, interactRange, ~0, QueryTriggerInteraction.Collide))
                {
                    Debug.Log($"<color=white>[INTERACT] Raycast hit: {hit.collider.gameObject.name}</color>");
                    
                    Environment.IInteractable interactable = hit.collider.GetComponentInParent<Environment.IInteractable>();
                    if (interactable == null)
                        interactable = hit.collider.GetComponent<Environment.IInteractable>();
                    
                    if (interactable != null)
                    {
                        Debug.Log($"<color=cyan>[INTERACT] SUCCESS! Interacting with: {hit.collider.gameObject.name}</color>");
                        interactable.Interact(this.gameObject);
                    }
                    else
                    {
                        Debug.Log($"<color=red>[INTERACT] Hit {hit.collider.gameObject.name} but it has NO IInteractable component!</color>");
                    }
                }
                else
                {
                    Debug.Log("<color=red>[INTERACT] Raycast hit NOTHING within range!</color>");
                }
            }
        }
        
        private void OnGUI()
        {
            if (Time.timeScale == 0f) return;
            if (cameraTransform == null) return;

            if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, interactRange, ~0, QueryTriggerInteraction.Collide))
            {
                Environment.IInteractable interactable = hit.collider.GetComponentInParent<Environment.IInteractable>();
                if (interactable == null)
                    interactable = hit.collider.GetComponent<Environment.IInteractable>();

                if (interactable != null)
                {
                    string prompt = interactable.GetInteractPrompt();
                    if (!string.IsNullOrEmpty(prompt))
                    {
                        float boxWidth = 350f;
                        float boxHeight = 50f;
                        float boxX = (Screen.width - boxWidth) / 2f;
                        float boxY = (Screen.height / 2f) + 40f;

                        // Dark background
                        GUI.DrawTexture(new Rect(boxX, boxY, boxWidth, boxHeight), MakeTex(2, 2, new Color(0, 0, 0, 0.7f)));

                        GUIStyle style = new GUIStyle();
                        style.fontSize = 22;
                        style.fontStyle = FontStyle.Bold;
                        style.normal.textColor = new Color(0.9f, 0.9f, 0.9f); // almost white
                        style.alignment = TextAnchor.MiddleCenter;

                        GUI.Label(new Rect(boxX, boxY, boxWidth, boxHeight), prompt, style);
                    }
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
