
using UnityEngine;
using UnityEngine.InputSystem;

public class DragonDialog : Interactable
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite deadSprite;
    [SerializeField] private ParticleSystem fireballEffect;
    [SerializeField] private GameObject eggs;
    [SerializeField] private BoxCollider2D interactionBox;
    public static bool dragonQuestCompleted = false;
    public static bool killedDragon;
    private bool dead;

    
    private void Update()
    {
        if (dead) return;

        // wake up dragon
        if (Keyboard.current.eKey.IsPressed() )
        {
            Interact();
        }

        // fireball
        if (Keyboard.current.qKey.IsPressed() && InRange())
        {
            Destroy(animator);
            fireballEffect.Play();
            spriteRenderer.sprite = deadSprite;
            Destroy(eggs);
            dead = true;
            interactionBox.enabled = false;
            killedDragon = true;


            string[] lines = new string[]
            {
                "The wrong decision once again.",
                "You have lost a powerful ally in your fight"
            };


            EntityDialog entityDialog = FindAnyObjectByType<EntityDialog>();
            EntityDialog.StartDialog(entityDialog, lines);
            dragonQuestCompleted = true;
        }
    }

    protected override void Interact()
    {
        if (InRange())
        {
            animator.SetTrigger("Wake");
            interactionBox.enabled = false;

            string[] lines = new string[]
            {
                "Wise choice.",
                "This will be useful later..."
            };


            EntityDialog entityDialog = FindAnyObjectByType<EntityDialog>();
            EntityDialog.StartDialog(entityDialog, lines);
            killedDragon = false;

            dragonQuestCompleted = true;

        }   
    }
}
