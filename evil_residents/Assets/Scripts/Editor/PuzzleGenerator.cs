using UnityEngine;
using UnityEditor;
using Environment;

public class PuzzleGenerator : EditorWindow
{
    [MenuItem("HorrorGame/Generate Puzzle Items")]
    public static void GeneratePuzzle()
    {
        // 1. Create a parent object to keep the hierarchy clean
        GameObject puzzleRoot = new GameObject("--- ESCAPE PUZZLE ---");

        // 2. Create Key A (Red)
        GameObject keyA = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        keyA.name = "Key_A_Red";
        keyA.transform.SetParent(puzzleRoot.transform);
        keyA.transform.position = new Vector3(-2, 1, 0);
        keyA.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        
        Collider colA = keyA.GetComponent<Collider>();
        colA.isTrigger = false;
        
        KeyPickup zoneA = keyA.AddComponent<KeyPickup>();
        zoneA.keyType = KeyType.KeyA;
        
        Material matA = new Material(Shader.Find("Custom/CustomLit"));
        matA.color = Color.red;
        keyA.GetComponent<MeshRenderer>().material = matA;

        // 3. Create Key B (Blue)
        GameObject keyB = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        keyB.name = "Key_B_Blue";
        keyB.transform.SetParent(puzzleRoot.transform);
        keyB.transform.position = new Vector3(2, 1, 0);
        keyB.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        
        Collider colB = keyB.GetComponent<Collider>();
        colB.isTrigger = false; // Interactables don't need to be triggers! We shoot raycasts at them.
        
        KeyPickup zoneB = keyB.AddComponent<KeyPickup>();
        zoneB.keyType = KeyType.KeyB;
        
        Material matB = new Material(Shader.Find("Custom/CustomLit"));
        matB.color = new Color(0, 0.5f, 1f); // Blue
        keyB.GetComponent<MeshRenderer>().material = matB;

        // 4. Create Exit Door Zone
        GameObject exitZone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        exitZone.name = "Exit_Door_Zone";
        exitZone.transform.SetParent(puzzleRoot.transform);
        exitZone.transform.position = new Vector3(0, 1, 5);
        exitZone.transform.localScale = new Vector3(3f, 3f, 3f);
        
        Collider colExit = exitZone.GetComponent<Collider>();
        colExit.isTrigger = true;
        
        exitZone.AddComponent<ExitDoor>();
        
        Material transparentMat = new Material(Shader.Find("Custom/CustomLit"));
        transparentMat.color = new Color(0, 1, 0, 0.3f); // Semi-transparent green
        // Depending on queue, it might just look solid green in our custom unlit, but that's fine for editing
        exitZone.GetComponent<MeshRenderer>().material = transparentMat;

        // Optional: Remove MeshRenderers on trigger zones if they want them invisible in-game
        // We will leave them on for now so the user can easily see where they are placing them

        Selection.activeGameObject = puzzleRoot;
        Debug.Log("<color=green>[Puzzle Generated]</color> The Red Key, Blue Key, and Exit Zone have been spawned. Drag them into position!");
    }
}
