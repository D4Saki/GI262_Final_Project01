using UnityEngine;

public interface IInteractable
{
    bool CanInteract();
    string GetInteractPrompt();
    void Interact(GameObject interactor);
}