using UnityEngine;
using TMPro;
using System.Collections;

public class DialogTrigger : MonoBehaviour
{
    [SerializeField] private TMP_Text dialogText;
    [SerializeField] private string[] lines;
    private const float DIALOG_LINE_DURATION = 4f;
    private bool hasTriggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!hasTriggered && collision.CompareTag("Player"))
        {
            hasTriggered = true;
            dialogText.CrossFadeAlpha(0f, 0f, false);
            StartCoroutine(LineCycle());
        }
    }

    IEnumerator LineCycle()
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
    }
}
