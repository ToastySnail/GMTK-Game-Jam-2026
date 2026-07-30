using UnityEngine;
using UnityEngine.InputSystem;

public class Mouse : Interactable
{
    public AudioSource audioSource;
    public AudioClip cheeseTheme;
    public static bool playCheeseTheme;


    protected override void Interact()
    {
        if (InRange())
        {
            audioSource.Stop();
            audioSource.PlayOneShot(cheeseTheme);
            playCheeseTheme = true;
            audioSource.loop = true;
        }
    }

    void Update()
    {
        if (Keyboard.current.eKey.IsPressed())
        {
            Interact();
        }
    }
}
