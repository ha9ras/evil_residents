using UnityEngine;

namespace Combat
{
    /// <summary>
    /// A generic health component that can be attached to any object
    /// that should take damage and be destroyed (like Zombies or Test Cubes).
    /// </summary>
    public class Damageable : MonoBehaviour
    {
        [Header("Health Settings")]
        [Tooltip("How many hits this entity can take before dying.")]
        public int currentHealth = 3;

        public void TakeDamage(int damageAmount)
        {
            currentHealth -= damageAmount;
            Debug.Log($"{gameObject.name} took {damageAmount} damage! Health remaining: {currentHealth}");

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            Debug.Log($"{gameObject.name} was destroyed!");
            
            // Notify player of the kill to trigger regeneration
            if (PlayerHealth.Instance != null && gameObject.name.Contains("Zombie"))
            {
                PlayerHealth.Instance.AddKill();
            }

            // Stop looping sounds before death
            AudioSource audio = GetComponent<AudioSource>();
            if (audio != null) audio.Stop();
            
            Destroy(gameObject);
        }
    }
}
