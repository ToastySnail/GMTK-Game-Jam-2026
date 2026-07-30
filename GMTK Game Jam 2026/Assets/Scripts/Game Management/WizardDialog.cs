using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using System.Collections;

public class WizardDialog : Interactable
{

    [SerializeField] private TMP_Text dialogText;
    [SerializeField] private BoxCollider2D wall;
    [TextArea(3, 10)]
    [SerializeField] private string[] startingLines;
    [TextArea(3, 10)]
    [SerializeField] private string[] questCompletionLines;
    private const float DIALOG_LINE_DURATION = 3f;
    private bool startedQuest = false;
    public bool finalTalk;
    private bool onCooldown = false;
    private SpriteRenderer spriteRenderer;
    public Sprite frontFacing;
    private ParticleSystem attackEffect;
    public static bool goodEnding = false;

    new void Start()
    {
        interactText.CrossFadeAlpha(0f, 0f, false);
        dialogText.CrossFadeAlpha(0f, 0f, false);
        spriteRenderer = GetComponent<SpriteRenderer>();
        attackEffect = GetComponent<ParticleSystem>();

        if (ElixerQuest.mushroomCount > 0)
        {
            ElixerQuest.mushroomCount = 0;
        }

    }

    void Update()
    {
        if (Keyboard.current.eKey.IsPressed() && !onCooldown)
        {
            Interact();
        }
    }


    protected override void Interact()
    {
        if (InRange())
        {
            CinemachineCamera cam = Object.FindAnyObjectByType<CinemachineCamera>();
            cam.Follow = transform;
            interactText.CrossFadeAlpha(0f, 0f, false);
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player.transform.position.x > transform.position.x)
            {
                GetComponent<SpriteRenderer>().flipX = true;
            }
            else
            {
                GetComponent<SpriteRenderer>().flipX = false;
            }


            wall.enabled = false;
            if (player != null)
            {
                PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
                if (playerMovement != null)
                {
                    playerMovement.StopMovement();

                }
            }

            if (!startedQuest)
            {
                StartCoroutine(LineCycle(player, cam, startingLines));
                startedQuest = true;
                StartCoroutine(Cooldown());



                if (finalTalk)
                {
                   
                    StartCoroutine(Attack());
                }

                return;
            }
            else
            {
                StartCoroutine(LineCycle(player, cam, questCompletionLines));
                LevelMangager levelManager = FindAnyObjectByType<LevelMangager>();
                if (levelManager != null)
                {
                    levelManager.EndDayAndChangeScene();
                }

            }
        }



        IEnumerator LineCycle(GameObject player, CinemachineCamera camera, string[] lines)
        {
            foreach (string line in lines)
            {
                dialogText.CrossFadeAlpha(1f, 0.25f, false);
                dialogText.text = line;
                yield return new WaitForSeconds(DIALOG_LINE_DURATION - 0.25f);
                dialogText.CrossFadeAlpha(0f, 0.25f, false);
                yield return new WaitForSeconds(0.5f);
            }
            dialogText.text = "";
            player.GetComponent<PlayerMovement>().StopMovement(false);
            camera.Follow = player.transform;
        }
    }

    IEnumerator Cooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(1f);
        onCooldown = false;
    }

    IEnumerator Attack()
    {
        yield return new WaitForSeconds(3f);
        Destroy(GetComponent<Animator>());
        spriteRenderer.sprite = frontFacing;
        yield return new WaitForSeconds(5f);

        
        bool isGoodEnding = ElixerQuest.hasGoodMushroom && !DragonDialog.killedDragon && !Hat.gotEvilHat;
        if (isGoodEnding)
        {
            string[] lines = new string[] 
            {
                "You have successfully corrected your past mistakes.",
                "He is no longer the powerful wizard he used to be",
                "Good work Kevin."
            };

            EntityDialog entity = FindAnyObjectByType<EntityDialog>();
            EntityDialog.StartDialog(entity, lines);

            LevelMangager levelManager = FindAnyObjectByType<LevelMangager>();
            if (levelManager != null)
            {
                levelManager.EndDayAndChangeScene();
            }
        }
        else
        {
            if (attackEffect != null)
            {
                attackEffect.Play();
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Debug.Log("Found player");
            if (player != null)
            {
                Rigidbody2D body = player.GetComponent<Rigidbody2D>();
                if (body != null)
                {
                    Debug.Log("Found rb");
                    Vector3 launchDirection = new Vector3(-1f, 0.5f, 0f).normalized;
                    float launchImpulse = 12f;
                    body.AddForce(launchDirection * launchImpulse, ForceMode2D.Impulse);
                    PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
                    if (playerMovement != null)
                    {
                        playerMovement.StopMovement();
                        playerMovement.moveSpeed = 0f;
                        player.transform.rotation = Quaternion.Euler(0, 0, 90f);


                        string[] lines = new string[]
                        {
                            "He was too powerfull.",
                            "You have lost.",
                            "Try again to correct your mistakes."
                        };

                        EntityDialog entity = FindAnyObjectByType<EntityDialog>();
                        EntityDialog.StartDialog(entity, lines);

                        LevelMangager levelManager = FindAnyObjectByType<LevelMangager>();
                        if (levelManager != null)
                        {
                            levelManager.EndDayAndChangeScene();
                        }
                    }
                }
            }
        }
    }
}