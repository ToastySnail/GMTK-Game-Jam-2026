using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public static class TextFade
{
    // caller: the object that calls this function
    // textObject: the TMP_Text object that the fade will apply to
    // fadeDuration: the amount of time it takes to fade the text in or out
    // textDuration: amount of time in between fading in or out
    // fadeOutFirst: if true, the text will fade out, then in
    // textChange: when fading out first, the text will change to this before fading back in

    public static void FadeInAndOut(MonoBehaviour caller, TMP_Text textObject, float fadeDuration, float textDuration, bool fadeOutFirst = false, string textChange = null)
    {
        if (!caller.isActiveAndEnabled || caller == null || textObject == null)
            return;
        caller.StartCoroutine(FadeCoroutine(textObject, fadeDuration, textDuration, fadeOutFirst, textChange));
    }

    static IEnumerator FadeCoroutine(TMP_Text textObject, float fadeDuration, float textDuration, bool fadeOutFirst = false, string textChange = null)
    {
        if (textObject == null)
            yield break;

        if (!fadeOutFirst)
        {
            textObject.CrossFadeAlpha(1f, fadeDuration, false);
            yield return new WaitForSeconds(textDuration);
            textObject.CrossFadeAlpha(0f, fadeDuration, false);
        }
        else
        {
            textObject.CrossFadeAlpha(0f, fadeDuration, false);
            yield return new WaitForSeconds(textDuration);
            if (textChange != null)
                textObject.text = textChange;

            textObject.CrossFadeAlpha(1f, fadeDuration, false);
        }
    }
}
