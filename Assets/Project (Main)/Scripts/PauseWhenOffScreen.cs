using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class PauseWhenOffscreen : MonoBehaviour
{
    public VideoPlayer player;
    public RawImage thumbnail;

    bool IsVisibleInMask()
    {
        var mask = thumbnail.canvasRenderer;
        // Simple check: any alpha clipped? Better yet, use RectTransformUtility with Viewport rect.
        return thumbnail.IsActive();
    }

    void Update()
    {
        if (!player) return;
        bool shouldPlay = IsVisibleInViewport(thumbnail.rectTransform);
        if (shouldPlay && !player.isPlaying) player.Play();
        if (!shouldPlay && player.isPlaying) player.Pause();
    }

    bool IsVisibleInViewport(RectTransform rt)
    {
        var viewport = rt.GetComponentInParent<RectMask2D>().GetComponent<RectTransform>();
        Rect screenRt = WorldRect(rt);
        Rect screenVp = WorldRect(viewport);
        return screenRt.Overlaps(screenVp, true);
    }

    Rect WorldRect(RectTransform t)
    {
        Vector3[] corners = new Vector3[4];
        t.GetWorldCorners(corners);
        return new Rect(corners[0], corners[2] - corners[0]);
    }
}
