using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Combat; // Allows us to reference the Damageable script

namespace Player
{
    /// <summary>
    /// Handles player shooting, finite ammo tracking, hit detection, and reloading.
    /// Uses the new Input System package matching the project settings.
    /// </summary>
    public class GunController : MonoBehaviour
    {
        [Header("Weapon Stats")]
        public int currentAmmo = 10;
        public int maxMagazineSize = 10;
        public float weaponRange = 50f;
        public int damagePerShot = 1;

        [Header("Reloading")]
        public float reloadTime = 1.5f;
        public Key reloadKey = Key.R;
        private bool isReloading = false;

        [Header("References")]
        [Tooltip("The camera used to aim the raycast forward.")]
        public Transform cameraTransform;

        [Header("Audio")]
        public AudioSource audioSource;
        public AudioClip shootSound;
        public AudioClip emptySound;
        public AudioClip reloadSound;

        [Header("VFX & Animation")]
        public ParticleSystem muzzleFlashParticles;
        public Light muzzleFlashLight; // A Point Light that flashes yellow/orange
        public GameObject hitEffectPrefab;
        public WeaponRecoil weaponRecoil;

        [Header("UI")]
        public bool showCrosshair = true;

        void Update()
        {
            // Do nothing if the game is paused (in a menu)
            if (Time.timeScale == 0f) return;

            // Only proceed if input exists
            if (Mouse.current == null || Keyboard.current == null) return;

            // Don't allow shooting or anything else while currently reloading
            if (isReloading) return;

            // Trigger manual reload
            if (Keyboard.current[reloadKey].wasPressedThisFrame)
            {
                if (currentAmmo < maxMagazineSize)
                {
                    StartCoroutine(ReloadRoutine());
                    return;
                }
            }

            // Check if the left mouse button was clicked this frame
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                TryShoot();
            }
        }

        private IEnumerator ReloadRoutine()
        {
            isReloading = true;
            Debug.Log("<color=yellow>Reloading...</color>");

            if (weaponRecoil != null)
            {
                StartCoroutine(weaponRecoil.ProceduralReload(reloadTime));
            }

            // Play reload sound immediately
            if (audioSource != null && reloadSound != null)
                audioSource.PlayOneShot(reloadSound);

            // Wait for the reload time to finish before giving bullets
            yield return new WaitForSeconds(reloadTime);

            currentAmmo = maxMagazineSize;

            Debug.Log($"<color=green>Reload Finished!</color> Ammo in gun: {currentAmmo} / {maxMagazineSize}");
            isReloading = false;
        }

        private void TryShoot()
        {
            if (currentAmmo > 0)
            {
                currentAmmo--;
                Debug.Log($"<color=orange>BANG!</color> Ammo remaining: {currentAmmo}");
                
                // Play Sound
                if (audioSource != null && shootSound != null)
                    audioSource.PlayOneShot(shootSound);

                // Play Particle Flash
                if (muzzleFlashParticles != null)
                    muzzleFlashParticles.Play();

                // Play Dynamic Light Flash & Recoil
                StartCoroutine(MuzzleLightFlash());
                if (weaponRecoil != null) weaponRecoil.FireRecoil();

                PerformRaycast();
            }
            else
            {
                Debug.Log("<color=red>*Click*</color> Out of ammo!");
                // Play Empty Click Sound
                if (audioSource != null && emptySound != null)
                    audioSource.PlayOneShot(emptySound);
            }
        }

        private IEnumerator MuzzleLightFlash()
        {
            if (muzzleFlashLight != null)
            {
                muzzleFlashLight.enabled = true;
                // Randomize intensity slightly for chaos
                muzzleFlashLight.intensity = Random.Range(3f, 6f);
                
                // Keep the light on for exactly 1-2 frames (0.05 seconds)
                yield return new WaitForSeconds(0.05f);
                
                muzzleFlashLight.enabled = false;
            }
        }

        private void PerformRaycast()
        {
            if (cameraTransform == null)
            {
                Debug.LogError("GunController missing Camera Transform reference!");
                return;
            }

            // Draw a temporary debug line in the Scene view so we can see the shot
            Debug.DrawRay(cameraTransform.position, cameraTransform.forward * weaponRange, Color.red, 2f);

            // Cast a ray forward from the center of the camera
            if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hit, weaponRange))
            {
                Debug.Log($"Shot hit: {hit.collider.name}");

                // Spawn spark/hit effect
                if (hitEffectPrefab != null)
                {
                    Instantiate(hitEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                }

                // Check if the object we hit has a Damageable script
                Damageable target = hit.collider.GetComponent<Damageable>();
                if (target != null)
                {
                    target.TakeDamage(damagePerShot);
                }
            }
            else
            {
                Debug.Log("Shot missed!");
            }
        }

        private void OnGUI()
        {
            if (Time.timeScale == 0f) return;
            // --- AMMO HUD (Bottom Right) ---
            float boxWidth = 180f;
            float boxHeight = 50f;
            float padding = 20f;
            float startX = Screen.width - boxWidth - padding;
            float startY = Screen.height - boxHeight - padding;

            // Ammo Box Background
            GUI.DrawTexture(new Rect(startX, startY, boxWidth, boxHeight), MakeTex(2, 2, new Color(0, 0, 0, 0.6f)));

            GUIStyle ammoStyle = new GUIStyle();
            ammoStyle.fontSize = 26;
            ammoStyle.fontStyle = FontStyle.Bold;
            ammoStyle.alignment = TextAnchor.MiddleCenter;
            ammoStyle.richText = true;

            string ammoColor = currentAmmo <= 3 ? "red" : "white";
            if (isReloading)
            {
                GUI.Label(new Rect(startX, startY, boxWidth, boxHeight), "<color=yellow>RELOADING</color>", ammoStyle);
            }
            else
            {
                GUI.Label(new Rect(startX, startY, boxWidth, boxHeight), $"<color={ammoColor}>AMMO: {currentAmmo}</color> <color=grey>/ {maxMagazineSize}</color>", ammoStyle);
            }

            // --- CROSSHAIR (Center) ---
            if (!showCrosshair) return;

            // Clean white crosshair lines instead of a red dot
            float centerX = Screen.width / 2f;
            float centerY = Screen.height / 2f;
            float crosshairSize = 10f;
            float crosshairThickness = 2f;
            
            Color crosshairColor = new Color(1, 1, 1, 0.7f); // slightly transparent white

            // Left
            GUI.DrawTexture(new Rect(centerX - crosshairSize - 2f, centerY - (crosshairThickness/2f), crosshairSize, crosshairThickness), MakeTex(2, 2, crosshairColor));
            // Right
            GUI.DrawTexture(new Rect(centerX + 2f, centerY - (crosshairThickness/2f), crosshairSize, crosshairThickness), MakeTex(2, 2, crosshairColor));
            // Top
            GUI.DrawTexture(new Rect(centerX - (crosshairThickness/2f), centerY - crosshairSize - 2f, crosshairThickness, crosshairSize), MakeTex(2, 2, crosshairColor));
            // Bottom
            GUI.DrawTexture(new Rect(centerX - (crosshairThickness/2f), centerY + 2f, crosshairThickness, crosshairSize), MakeTex(2, 2, crosshairColor));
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
