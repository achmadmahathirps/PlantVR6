using Unity.VRTemplate;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;

public class TurretDetentSnap : MonoBehaviour
{
    public XRKnob xrKnob;            // Drag your XRKnob here
    public Transform handle;         // Drag the Turret here
    public float stepAngle = 90f;    // Snap interval (90° for 4 lenses)
    public float captureWindow = 5f; // Pull toward detent when this close
    public float pullSpeed = 12f;     // Degrees/second while rotating
    public float releaseSnapSpeed = 500f; // Snap speed on release
    public Vector3 localAxis = Vector3.up; // Turret rotation axis

    private bool isSnapping = false;

    void OnEnable()
    {
        if (xrKnob != null)
        {
            xrKnob.selectEntered.AddListener(OnGrab);
            xrKnob.selectExited.AddListener(OnRelease);
        }
    }

    void OnDisable()
    {
        if (xrKnob != null)
        {
            xrKnob.selectEntered.RemoveListener(OnGrab);
            xrKnob.selectExited.RemoveListener(OnRelease);
        }
    }

    void OnGrab(SelectEnterEventArgs _) { isSnapping = false; StopAllCoroutines(); }

    void OnRelease(SelectExitEventArgs _)
    {
        float current = GetCurrentAngle();
        float target = Mathf.Round(current / stepAngle) * stepAngle;
        StartCoroutine(SnapTo(target, releaseSnapSpeed));
    }

    void Update()
    {
        if (isSnapping || xrKnob == null || handle == null) return;

        if (xrKnob.isSelected)
        {
            float current = GetCurrentAngle();
            float target = Mathf.Round(current / stepAngle) * stepAngle;
            float delta = Mathf.DeltaAngle(current, target);

            if (Mathf.Abs(delta) <= captureWindow)
            {
                float move = Mathf.Sign(delta) * pullSpeed * Time.deltaTime;
                if (Mathf.Abs(move) > Mathf.Abs(delta)) move = delta;
                SetAngle(current + move);
            }
        }
    }

    IEnumerator SnapTo(float targetAngle, float speed)
    {
        isSnapping = true;
        float tolerance = 0.1f;

        while (true)
        {
            float current = GetCurrentAngle();
            float delta = Mathf.DeltaAngle(current, targetAngle);

            if (Mathf.Abs(delta) <= tolerance) break;

            float step = Mathf.Min(speed * Time.deltaTime, Mathf.Abs(delta));
            SetAngle(current + Mathf.Sign(delta) * step);
            yield return null;
        }

        SetAngle(targetAngle);
        isSnapping = false;
    }

    float GetCurrentAngle()
    {
        var q = handle.localRotation;
        Vector3 axis = localAxis.normalized;
        Vector3 r = new Vector3(q.x, q.y, q.z);
        Vector3 proj = Vector3.Project(r, axis);
        var twist = new Quaternion(proj.x, proj.y, proj.z, q.w).normalized;

        twist.ToAngleAxis(out float angle, out Vector3 outAxis);
        if (Vector3.Dot(outAxis, axis) < 0f) angle = -angle;

        angle %= 360f;
        if (angle < 0f) angle += 360f;
        return angle;
    }

    void SetAngle(float angle)
    {
        angle %= 360f;
        if (angle < 0f) angle += 360f;
        handle.localRotation = Quaternion.AngleAxis(angle, localAxis.normalized);
    }
}
