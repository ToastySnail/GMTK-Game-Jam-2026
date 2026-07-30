using UnityEngine;
using UnityEngine.InputSystem;

public class Hat : Interactable
{
    public static bool hatQuestCompleted;
    public static bool gotEvilHat;
    public bool evilHat;

    protected override void Interact()
    {
        if (InRange())
        {
            hatQuestCompleted = true;

            if (evilHat)
            {
                string[] lines = new string[]
                {
                    "This was your last mistake.",
                    "This hat caused the wizard to grow too strong.",
                    "He has gone mad with power."
                };

                EntityDialog entityDialog = FindAnyObjectByType<EntityDialog>();
                EntityDialog.StartDialog(entityDialog, lines);
                hatQuestCompleted = true;
                gotEvilHat = true;
            }
            else
            {
                string[] lines = new string[]
                {
                    "Good work.",
                    "This will make everything easier."
                };

                EntityDialog entityDialog = FindAnyObjectByType<EntityDialog>();
                EntityDialog.StartDialog(entityDialog, lines);
                hatQuestCompleted = true;
            }

            Destroy(gameObject);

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
