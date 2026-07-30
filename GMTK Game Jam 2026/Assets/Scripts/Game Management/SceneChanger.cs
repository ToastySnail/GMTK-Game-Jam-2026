using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Image crossfadeImage;
    [Header("Auto Change Scene Settings")]
    [SerializeField] private string nextSceneName;
    [SerializeField] private float autoChangeDelay;
    
    private const float TRANSITION_TIME = 0.5f;

    private void Start()
    {
        // move crossfade image to the center
        if (crossfadeImage != null)
        {
            crossfadeImage.rectTransform.anchoredPosition = Vector2.zero;
        }

        // if there is a scene to automatically change to, and a delay is set, start the auto change process
        if (autoChangeDelay > 0 && nextSceneName != string.Empty)
        {
            ChangeSceneAuto(nextSceneName);
        }
        // otherwise just clear the screen
        else if (animator != null)
        {
            animator.SetTrigger("To Clear");
        }
    }

    public void ChangeScene(string sceneName)
    {
        StartCoroutine(SceneTransition(sceneName));
    }

    void ChangeSceneAuto(string sceneName)
    {
        StartCoroutine(SceneTransitionAuto(sceneName));
    }

    IEnumerator SceneTransitionAuto(string sceneName)
    {
        // clear screen animation
        if (animator != null)
        {
            animator.SetTrigger("To Clear");
        }

        // wait for the delay before changing the scene
        yield return new WaitForSeconds(autoChangeDelay);

        // fade to black animation
        if (animator != null)
        {
            animator.SetTrigger("To Black");
        }

        // wait for animation to finish then change the scene
        yield return new WaitForSeconds(TRANSITION_TIME);
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator SceneTransition(string sceneName)
    {
        // clear screen animation
        if (animator != null)
        {
            animator.SetTrigger("To Black");
        }

        // wait for animation to finish then change the scene
        yield return new WaitForSeconds(TRANSITION_TIME);
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
