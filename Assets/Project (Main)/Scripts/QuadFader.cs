using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class QuadFader : MonoBehaviour
{
    [SerializeField] private Renderer quadRenderer;
    [SerializeField, Min(0f)] private float defaultDuration = 0.5f;
    [SerializeField] private bool fadeInOnStart = true;

    private Material mat;
    private Coroutine routine;

    void Awake()
    {
        if (!quadRenderer) quadRenderer = GetComponent<Renderer>();
        mat = quadRenderer.material; // instance copy
        Color c = mat.color;
        c.a = fadeInOnStart ? 1f : 0f;
        mat.color = c;
    }

    void Start()
    {
        if (fadeInOnStart) FadeIn();
    }

    public void FadeIn(float duration = -1f) =>
        StartFade(0f, duration < 0 ? defaultDuration : duration);

    public void FadeOut(float duration = -1f) =>
        StartFade(1f, duration < 0 ? defaultDuration : duration);

    public void LoadSceneWithFade(string sceneName) =>
        StartCoroutine(FadeLoadFade(sceneName, defaultDuration, defaultDuration));

    private void StartFade(float target, float duration)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FadeRoutine(target, duration));
    }

    private IEnumerator FadeRoutine(float targetAlpha, float duration)
    {
        Color c = mat.color;
        float start = c.a;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            c.a = Mathf.Lerp(start, targetAlpha, Mathf.SmoothStep(0f, 1f, t));
            mat.color = c;
            yield return null;
        }
        c.a = targetAlpha;
        mat.color = c;
        routine = null;
    }

    private IEnumerator FadeLoadFade(string sceneName, float outDur, float inDur)
    {
        FadeOut(outDur);
        while (routine != null) yield return null;

        yield return SceneManager.LoadSceneAsync(sceneName);
        yield return null; // one frame to settle XR

        FadeIn(inDur);
    }
}
