using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TMPro;

public class LevelMangager : MonoBehaviour
{
    [SerializeField] private Volume volume;
    private Vignette vignette;
    [SerializeField] private float vignetteClearTime;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private string nextScene;
    [SerializeField] private AudioSource music;
    [SerializeField] private AudioClip cheeseTheme;

    private void Start()
    {
        if (dayText != null)
        {
            dayText.CrossFadeAlpha(0f, 0f, false);
            Invoke("SetDayText", 8f);
        }

        if (volume.profile.TryGet(out Vignette vignetteComponent))
        {
            vignette = vignetteComponent;
            vignette.intensity.value = 1f;
            StartCoroutine(ChangeVignette());
        }

        if (Mouse.playCheeseTheme)
        {
            music.PlayOneShot(cheeseTheme);
        }
    }

    IEnumerator ChangeVignette(bool fadeOut = true)
    {
        float elapsedTime = 0f;
        float initialIntensity = vignette.intensity.value;
        while (elapsedTime < vignetteClearTime)
        {
            elapsedTime += Time.deltaTime;
            float newIntensity = Mathf.Lerp(initialIntensity, fadeOut ? 0f : 1f, elapsedTime / vignetteClearTime);
            vignette.intensity.value = newIntensity;
            yield return null;
        }
        vignette.intensity.value = 0f;
    }

    void SetDayText()
    {
        if (dayText != null)
        {
            dayText.CrossFadeAlpha(1f, 0.5f, false);
        }
    }

    public void EndDayAndChangeScene()
    {
        StartCoroutine(EndDay());
    }

    IEnumerator EndDay()
    {
        yield return new WaitForSeconds(10f);
        StartCoroutine(ChangeVignette(false));
        yield return new WaitForSeconds(vignetteClearTime);
        SceneChanger sceneChanger = FindAnyObjectByType<SceneChanger>();
        if (sceneChanger != null)
        {
            sceneChanger.ChangeScene(nextScene);
        }
    }
}
