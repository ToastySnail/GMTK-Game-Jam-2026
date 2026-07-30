using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Portal : Interactable
{
    [SerializeField] private Portal exit;
    [SerializeField] private AudioSource music;
    [SerializeField] private AudioClip musicClip;
    public static bool onCooldown;

    void Update()
    {
        if (Keyboard.current.eKey.IsPressed())
        {
            Interact();
        }
    }

    protected override void Interact()
    {
        if (exit == null || !InRange() || onCooldown) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = exit.transform.position;
            Debug.Log(exit.transform.position);
            onCooldown = true;
            if (music != null && !Mouse.playCheeseTheme)
            {
                music.Stop();
                music.PlayOneShot(musicClip);
            }

            StartCoroutine(Cooldown());
        }
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(1f);
        onCooldown = false;
    }


}
