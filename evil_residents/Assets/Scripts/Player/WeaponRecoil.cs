using System.Collections;
using UnityEngine;

namespace Player
{
    /// <summary>
    /// Adds procedural recoil and movement sway to the gun model so it feels heavy and powerful.
    /// Attach this script directly to the GunModel object (not the Camera).
    /// </summary>
    public class WeaponRecoil : MonoBehaviour
    {
        [Header("Recoil Settings")]
        public float positionalRecoilSpeed = 8f;
        public float rotationalRecoilSpeed = 8f;
        
        public float positionalReturnSpeed = 18f;
        public float rotationalReturnSpeed = 38f;

        public Vector3 RecoilRotation = new Vector3(10f, 5f, 7f);
        public Vector3 RecoilKickBack = new Vector3(0.015f, 0f, -0.2f);

        private Vector3 rotationalRecoil;
        private Vector3 positionalRecoil;
        private Vector3 Rot;

        private Vector3 initialPosition;
        private Quaternion initialRotation;

        [Header("Reload Animation")]
        public float reloadDipAngle = 60f;
        public float reloadDipDistance = -0.5f;
        private bool isReloading = false;

        void Start()
        {
            initialPosition = transform.localPosition;
            initialRotation = transform.localRotation;
        }

        void Update()
        {
            if (isReloading) return; // Skip normal recoil while reloading

            // Return back to original position smoothly
            rotationalRecoil = Vector3.Lerp(rotationalRecoil, Vector3.zero, rotationalReturnSpeed * Time.deltaTime);
            positionalRecoil = Vector3.Lerp(positionalRecoil, Vector3.zero, positionalReturnSpeed * Time.deltaTime);

            // Apply recoil offset
            transform.localPosition = Vector3.Lerp(transform.localPosition, initialPosition + positionalRecoil, positionalRecoilSpeed * Time.deltaTime);
            Rot = Vector3.Lerp(Rot, rotationalRecoil, rotationalRecoilSpeed * Time.deltaTime);
            transform.localRotation = Quaternion.Euler(initialRotation.eulerAngles + Rot);
        }

        /// <summary>
        /// Call this when the gun fires to kick it back.
        /// </summary>
        public void FireRecoil()
        {
            // Add recoil rotation (randomized slightly for chaos)
            rotationalRecoil += new Vector3(
                -RecoilRotation.x, 
                Random.Range(-RecoilRotation.y, RecoilRotation.y), 
                Random.Range(-RecoilRotation.z, RecoilRotation.z)
            );
            
            // Kick the gun backward 
            positionalRecoil += new Vector3(
                Random.Range(-RecoilKickBack.x, RecoilKickBack.x), 
                Random.Range(-RecoilKickBack.y, RecoilKickBack.y), 
                RecoilKickBack.z
            );
        }

        public IEnumerator ProceduralReload(float reloadTime)
        {
            isReloading = true;
            float halfTime = reloadTime / 2f;
            
            Quaternion targetReloadRot = initialRotation * Quaternion.Euler(reloadDipAngle, 0, 0);
            Vector3 targetReloadPos = initialPosition + new Vector3(0, reloadDipDistance, 0);

            // Dip weapon off screen
            float t = 0;
            while(t < halfTime)
            {
                t += Time.deltaTime;
                float pct = t / halfTime;
                pct = pct * pct * (3f - 2f * pct); // Smooth step ease
                transform.localRotation = Quaternion.Slerp(initialRotation, targetReloadRot, pct);
                transform.localPosition = Vector3.Lerp(initialPosition, targetReloadPos, pct);
                yield return null;
            }
            
            // Pop weapon back up
            t = 0;
            while(t < halfTime)
            {
                t += Time.deltaTime;
                float pct = t / halfTime;
                pct = pct * pct * (3f - 2f * pct);
                transform.localRotation = Quaternion.Slerp(targetReloadRot, initialRotation, pct);
                transform.localPosition = Vector3.Lerp(targetReloadPos, initialPosition, pct);
                yield return null;
            }
            
            // Reset state
            transform.localRotation = initialRotation;
            transform.localPosition = initialPosition;
            rotationalRecoil = Vector3.zero;
            positionalRecoil = Vector3.zero;
            Rot = Vector3.zero;
            
            isReloading = false;
        }
    }
}
