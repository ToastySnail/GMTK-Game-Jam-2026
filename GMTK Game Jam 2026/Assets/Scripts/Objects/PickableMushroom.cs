using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PickableMushroom : Interactable
{
    [SerializeField] private bool goodMushroom;
    [SerializeField] private GameObject goodMushroomObject;
    [SerializeField] private GameObject returnPortal;


    private void Update()
    {
        if (Keyboard.current.eKey.IsPressed())
        {
            Interact();
        }
    }

   protected override void Interact()
   {
        if (InRange())
        {
            ElixerQuest.mushroomCount++;
            ElixerQuest.hasGoodMushroom = goodMushroom;
            Destroy(gameObject);

            if (!goodMushroom)
            {
                string[] badMushroomLines = new string[] { 
                    "Once again, the wrong choice.",
                    "Now you must suffer its consequences once more.",
                    "We will try again the next time around."
                };

                EntityDialog entityDialog = FindAnyObjectByType<EntityDialog>();
                EntityDialog.StartDialog(entityDialog, badMushroomLines);
                Destroy(goodMushroomObject);
            }
            else
            {
                string[] goodMushroomLines = new string[] { 
                    "Finaly, you understood your error and made the right choice.",
                    "You are one step closer towards redemption.",
                };
                EntityDialog entityDialog = FindAnyObjectByType<EntityDialog>();
                EntityDialog.StartDialog(entityDialog, goodMushroomLines);
                ElixerQuest.hasGoodMushroom = true;
                Destroy(goodMushroomObject);
            }
        }
   }
}
