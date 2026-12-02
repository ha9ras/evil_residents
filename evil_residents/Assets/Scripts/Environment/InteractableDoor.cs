using UnityEngine;
using System.Collections;

namespace Environment
{
    public class InteractableDoor : MonoBehaviour, IInteractable
    {
        [Header("Door Settings")]
        public bool isOpen = false;
        public float openAngle = 90f;
        public float animationSpeed = 3f;
        
        private Quaternion closedRotation;
        private Quaternion MathOpenRotation;
        private bool isAnimating = false;

        void Start()
        {
            closedRotation = transform.localRotation;
            MathOpenRotation = transform.localRotation * Quaternion.Euler(0, openAngle, 0);
        }

        public string GetInteractPrompt()
        {
            return $"Press [E] to {(isOpen ? "Close" : "Open")} Door";
        }

        public void Interact(GameObject player)
        {
            if (isAnimating) return;
            StartCoroutine(AnimateDoor(!isOpen));
        }

        private IEnumerator AnimateDoor(bool opening)
        {
            isAnimating = true;
            isOpen = opening;

            Quaternion target = opening ? MathOpenRotation : closedRotation;
            Quaternion start = transform.localRotation;
            
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * animationSpeed;
                float pct = t * t * (3f - 2f * t); // Smooth easing
                transform.localRotation = Quaternion.Slerp(start, target, pct);
                yield return null;
            }

            transform.localRotation = target;
            isAnimating = false;
        }
    }
}
