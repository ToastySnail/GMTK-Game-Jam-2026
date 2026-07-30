using UnityEngine;
using TMPro;
using System.Collections;
public class EntityDialog : MonoBehaviour
{
    [SerializeField] private TMP_Text dialogText;
    [SerializeField] private string[] dialogLines;
    private const float DIALOG_LINE_DURATION = 4f;
    public static bool isTalking;

    private void Start()
    {
        dialogText.CrossFadeAlpha(0f, 0f, false);
        StartCoroutine(InitialLineCycle());
    }

    IEnumerator InitialLineCycle()
    {
        yield return new WaitForSeconds(10f);

        if (!ElixerQuest.hasGoodMushroom || DragonDialog.killedDragon || Hat.gotEvilHat)
        {
            StartCoroutine(LineCycle(dialogLines));
        }
    }

    public static void StartDialog(MonoBehaviour caller, string[] lines)
    {
        caller.StartCoroutine(caller.GetComponent<EntityDialog>().LineCycle(lines));
    }


    IEnumerator LineCycle(string[] lines)
    {
        isTalking = true;
        foreach (string line in lines)
        {
            dialogText.CrossFadeAlpha(1f, 0.25f, false);
            dialogText.text = line;
            yield return new WaitForSeconds(DIALOG_LINE_DURATION - 0.25f);
            dialogText.CrossFadeAlpha(0f, 0.25f, false);
            yield return new WaitForSeconds(0.5f);
        }
        dialogText.text = "";
        isTalking = false;
    }
}