using Unity.VRTemplate;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets; // <-- XRKnob lives here in 3.1.x

public class KnobToPanBridge : MonoBehaviour
{
    public enum Axis { Horizontal, Vertical }

    public Axis axis = Axis.Horizontal;
    public LensPanManager panManager;
    public XRKnob knob;   // assign in Inspector

    float _last = -1f;

    void Reset()
    {
        if (!knob) knob = GetComponent<XRKnob>();
    }

    void Update()
    {
        if (!panManager || !knob) return;

        // XRKnob.value is normalized [0..1]
        float v01 = Mathf.Clamp01(knob.value);
        if (Mathf.Approximately(v01, _last)) return;
        _last = v01;

        if (axis == Axis.Horizontal) panManager.SetHorizontal(v01);
        else panManager.SetVertical(v01);
    }
}