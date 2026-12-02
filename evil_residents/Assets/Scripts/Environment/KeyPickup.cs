using UnityEngine;

namespace Environment
{
    public class KeyPickup : MonoBehaviour, IInteractable
    {
        [Tooltip("Is this Key A or Key B?")]
        public KeyType keyType;
        public AudioClip pickupSound;

        public string GetInteractPrompt()
        {
            string keyName = (keyType == KeyType.KeyA) ? "Key One" : "Key Two";
            return $"Press [E] to Take {keyName}";
        }

        public void Interact(GameObject player)
        {
            PlayerInventory inv = FindFirstObjectByType<PlayerInventory>();
            if (inv == null)
                inv = player.GetComponentInParent<PlayerInventory>();
            
            if (inv != null)
            {
                if (keyType == KeyType.KeyA) inv.hasKeyA = true;
                else if (keyType == KeyType.KeyB) inv.hasKeyB = true;

                Debug.Log($"<color=yellow>Picked up {keyType}!</color>");
                
                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }

                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("[PUZZLE ERROR] PlayerInventory NOT FOUND! Add it to your Player.");
            }
        }
    }
}
