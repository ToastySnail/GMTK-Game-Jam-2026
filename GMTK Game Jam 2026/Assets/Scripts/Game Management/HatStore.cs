using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class HatStore : Interactable
{
    [SerializeField] private Transform exitPos;
    public static bool cooldown;
    protected override void Interact()
    {

        if (cooldown) return;

        if (InRange())
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.transform.position = exitPos.position;
            cooldown = true;
            StartCoroutine(Cooldown());
        }
    }
    void Update()
    {
        if (Keyboard.current.eKey.IsPressed())
        {
            Interact();
        }
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(1f);
        cooldown = false;
    }
}
