using UnityEngine;

namespace Environment
{
    public interface IInteractable
    {
        string GetInteractPrompt();
        void Interact(GameObject player);
    }
}
