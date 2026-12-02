using UnityEngine;
using UnityEngine.AI;
using UnityEditor;
using Combat;

public class ZombieSpawner : EditorWindow
{
    [MenuItem("HorrorGame/Spawn Zombie")]
    public static void SpawnZombie()
    {
        // Find the zombie prefab
        string prefabPath = "Assets/ZombieMale_AAB/Prefabs/ZombieMale_AAB.prefab";
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

        if (zombiePrefab == null)
        {
            Debug.LogError("[ZombieSpawner] Could not find zombie prefab at: " + prefabPath);
            return;
        }

        // Spawn at the Scene view camera position
        Vector3 spawnPos = Vector3.zero;
        if (SceneView.lastActiveSceneView != null)
        {
            spawnPos = SceneView.lastActiveSceneView.camera.transform.position + 
                       SceneView.lastActiveSceneView.camera.transform.forward * 3f;
        }

        // Instantiate the zombie
        GameObject zombie = (GameObject)PrefabUtility.InstantiatePrefab(zombiePrefab);
        zombie.name = "Zombie_" + Random.Range(100, 999);
        zombie.transform.position = spawnPos;

        // Add NavMeshAgent for pathfinding
        NavMeshAgent agent = zombie.GetComponent<NavMeshAgent>();
        if (agent == null) agent = zombie.AddComponent<NavMeshAgent>();
        agent.speed = 2.5f;
        agent.angularSpeed = 120f;
        agent.acceleration = 8f;
        agent.stoppingDistance = 1.5f;
        agent.radius = 0.4f;
        agent.height = 1.8f;

        // Add CapsuleCollider for bullet hits
        CapsuleCollider col = zombie.GetComponent<CapsuleCollider>();
        if (col == null) col = zombie.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0, 0.9f, 0);
        col.radius = 0.35f;
        col.height = 1.8f;

        // Add Damageable (3 hits to kill)
        Damageable hp = zombie.GetComponent<Damageable>();
        if (hp == null) hp = zombie.AddComponent<Damageable>();
        hp.currentHealth = 3;

        // Add the AI brain
        AI.ZombieAI ai = zombie.GetComponent<AI.ZombieAI>();
        if (ai == null) ai = zombie.AddComponent<AI.ZombieAI>();

        // Add procedural animation
        AI.ZombieProceduralAnim anim = zombie.GetComponent<AI.ZombieProceduralAnim>();
        if (anim == null) anim = zombie.AddComponent<AI.ZombieProceduralAnim>();

        // Select the new zombie
        Selection.activeGameObject = zombie;
        
        Debug.Log($"<color=green>[ZombieSpawner] Spawned {zombie.name} at {spawnPos}. Move it into position!</color>");
    }
}
