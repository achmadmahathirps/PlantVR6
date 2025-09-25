using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LensPanManager : MonoBehaviour
{
    [Header("Viewport (MainLensCanvas RectTransform)")]
    public RectTransform viewport;

    [Header("Category folders (4x/10x/40x/100x...)")]
    public List<Transform> contentRoots = new List<Transform>();

    [Header("Optional filtering")]
    public string imageTag = "";         // leave empty to ignore tags
    public bool requireGraphic = true;   // only pick objects with Image/RawImage/etc.

    // knob inputs [0..1]
    [Range(0f, 1f)] public float horizontal01 = 0.5f;
    [Range(0f, 1f)] public float vertical01 = 0.5f;

    [Header("Debug / override")]
    public RectTransform forceActiveImage;  // set in Play Mode to test a specific image
    public bool logSelection = false;

    RectTransform _currentContent;
    Vector2 _maxOffsetLocal; // how far we can move in anchoredPosition space

    void Update()
    {
        var active = forceActiveImage ? forceActiveImage : GetActiveImageRecursive();
        if (active != _currentContent)
        {
            _currentContent = active;
            if (logSelection && _currentContent)
                Debug.Log($"[LensPanManager] Active: {_currentContent.name}");
            RecomputeBounds();
            ApplyPan();
        }
        else
        {
            ApplyPan();
        }
    }

    public void SetHorizontal(float v) { horizontal01 = Mathf.Clamp01(v); ApplyPan(); }
    public void SetVertical(float v) { vertical01 = Mathf.Clamp01(v); ApplyPan(); }

    RectTransform GetActiveImageRecursive()
    {
        foreach (var root in contentRoots)
        {
            var hit = FindFirstActiveRect(root);
            if (hit) return hit;
        }
        return null;
    }

    RectTransform FindFirstActiveRect(Transform root)
    {
        if (!root) return null;

        foreach (Transform t in root)
        {
            if (!t.gameObject.activeInHierarchy) continue;

            bool tagOk = string.IsNullOrEmpty(imageTag) || t.CompareTag(imageTag);
            if (tagOk)
            {
                var rt = t as RectTransform;
                if (rt)
                {
                    // require a UI Graphic (Image/RawImage) unless you untick requireGraphic
                    if (!requireGraphic || rt.GetComponent<Graphic>() != null)
                        return rt;
                }
            }

            var childHit = FindFirstActiveRect(t);
            if (childHit) return childHit;
        }
        return null;
    }

    void RecomputeBounds()
    {
        _maxOffsetLocal = Vector2.zero;
        if (!_currentContent || !viewport) return;

        // sizes in WORLD space (accounts for nesting/scales)
        Vector2 viewSizeWorld = Vector2.Scale(viewport.rect.size, viewport.lossyScale);
        Vector2 contentSizeWorld = Vector2.Scale(_currentContent.rect.size, _currentContent.lossyScale);

        Vector2 diffWorld = contentSizeWorld - viewSizeWorld;
        Vector2 maxWorld = new Vector2(
            Mathf.Max(0f, diffWorld.x * 0.5f),
            Mathf.Max(0f, diffWorld.y * 0.5f)
        );

        // convert world offset to the content's LOCAL anchoredPosition units
        Vector3 ls = _currentContent.lossyScale;
        if (ls.x == 0f) ls.x = 0.0001f;
        if (ls.y == 0f) ls.y = 0.0001f;
        _maxOffsetLocal = new Vector2(maxWorld.x / ls.x, maxWorld.y / ls.y);
    }

    void ApplyPan()
    {
        if (!_currentContent) return;

        // map 0..1 to -max..+max; invert Y so knob up moves image up
        float x = Mathf.Lerp(-_maxOffsetLocal.x, _maxOffsetLocal.x, horizontal01);
        float y = Mathf.Lerp(_maxOffsetLocal.y, -_maxOffsetLocal.y, vertical01);

        _currentContent.anchoredPosition = new Vector2(
            Mathf.Clamp(x, -_maxOffsetLocal.x, _maxOffsetLocal.x),
            Mathf.Clamp(y, -_maxOffsetLocal.y, _maxOffsetLocal.y)
        );
    }
}