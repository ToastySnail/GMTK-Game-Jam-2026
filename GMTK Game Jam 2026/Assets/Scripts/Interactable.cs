using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Unity.Cinemachine;
using System.Collections;

public abstract class Interactable : MonoBehaviour
{
    [SerializeField] protected float interactionDistance;
    [SerializeField] protected TMP_Text interactText;

    protected void Start()
    {
        interactText.CrossFadeAlpha(0f, 0f, false);
    }
    protected abstract void Interact();
    protected bool InRange()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return false;
        float distance = Vector3.Distance(player.transform.position, transform.position);
        return distance <= interactionDistance;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            interactText.CrossFadeAlpha(1f, 0.5f, false);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            interactText.CrossFadeAlpha(0f, 0.5f, false);
        }
    }
}
