using UnityEngine;

namespace Environment
{
    public class PlayerInventory : MonoBehaviour
    {
        public bool hasKeyA = false;
        public bool hasKeyB = false;

        public bool HasAllKeys()
        {
            return hasKeyA && hasKeyB;
        }

        private void OnGUI()
        {
            // Dark background box
            GUI.DrawTexture(new Rect(15, Screen.height - 115, 200, 40), MakeTex(2, 2, new Color(0, 0, 0, 0.6f)));

            GUIStyle style = new GUIStyle();
            style.fontSize = 20;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.white;
            style.alignment = TextAnchor.MiddleLeft;
            
            string keysText = " KEYS:  ";
            if (hasKeyA) keysText += "<color=yellow>Key 1</color>  ";
            else keysText += "<color=grey>Key 1</color>  ";

            if (hasKeyB) keysText += "<color=yellow>Key 2</color>";
            else keysText += "<color=grey>Key 2</color>";
            
            // We use rich text in the label to color individual keys
            style.richText = true;
            GUI.Label(new Rect(25, Screen.height - 115, 200, 40), keysText, style);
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
