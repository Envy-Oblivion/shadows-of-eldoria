using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [SerializeField] private string interactionPrompt = "Interact";
    [SerializeField] private UnityEvent onInteract;

    public string InteractionPrompt => interactionPrompt;
    public void Interact() => onInteract?.Invoke();
}