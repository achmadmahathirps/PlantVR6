using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class UIVideoItem : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public RawImage thumbnail;          // assign 'Thumbnail'
    public VideoPlayer player;          // assign 'VideoPlayerHost' -> VideoPlayer

    [Header("Config")]
    public int rtWidth = 1280;
    public int rtHeight = 720;
    public bool playOnEnable = true;
    public bool muteByDefault = true;

    RenderTexture _rt;

    void Awake()
    {
        // Create a per-item RT so items don't share one texture
        _rt = new RenderTexture(rtWidth, rtHeight, 0, RenderTextureFormat.ARGB32);
        _rt.name = $"{name}_RT";

        // Wire VideoPlayer -> RT
        player.renderMode = VideoRenderMode.RenderTexture;
        player.targetTexture = _rt;
        player.skipOnDrop = true;

        if (muteByDefault)
            player.audioOutputMode = VideoAudioOutputMode.None;

        // Wire RawImage -> RT
        thumbnail.texture = _rt;
        thumbnail.material = null;    // UI/Default so RectMask2D clips
        thumbnail.maskable = true;
        thumbnail.raycastTarget = false; // smoother scrolling

        // Safety: make sure there's a RectMask2D up the chain (Viewport)
        if (!thumbnail.GetComponentInParent<RectMask2D>(true))
            Debug.LogWarning($"[{name}] No RectMask2D found on Viewport. Add RectMask2D to the Scroll View's Viewport.");
    }

    void OnEnable()
    {
        if (playOnEnable)
        {
            // If clip/URL already set on VideoPlayer, prepare+play
            if (player.clip != null || !string.IsNullOrEmpty(player.url))
                player.Play();
        }
    }

    void OnDisable()
    {
        if (player.isPlaying) player.Pause();
    }

    void OnDestroy()
    {
        if (player) player.targetTexture = null;
        if (_rt) { _rt.Release(); Destroy(_rt); }
    }
}
