using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class RodColliderControlOnSocket : MonoBehaviour
{
    public XRSocketInteractor socket;
    public string colliderNameToDisable = "RodCollider";

    private Transform currentObject;
    private Collider cachedRodCollider;
    private bool isSnapped = false;
    private bool isHovering = false;

    private void OnEnable()
    {
        socket.hoverEntered.AddListener(OnHoverEntered);
        socket.hoverExited.AddListener(OnHoverExited);
        socket.selectEntered.AddListener(OnSelectEntered);
        socket.selectExited.AddListener(OnSelectExited);
    }

    private void OnDisable()
    {
        socket.hoverEntered.RemoveListener(OnHoverEntered);
        socket.hoverExited.RemoveListener(OnHoverExited);
        socket.selectEntered.RemoveListener(OnSelectEntered);
        socket.selectExited.RemoveListener(OnSelectExited);
    }

    private void OnHoverEntered(HoverEnterEventArgs args)
    {
        currentObject = args.interactableObject.transform;
        cachedRodCollider = FindTargetCollider(currentObject);
        
        if (cachedRodCollider != null)
        {
            cachedRodCollider.enabled = false;
            isHovering = true;
        }
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        isSnapped = true;

        if (cachedRodCollider != null)
        {
            cachedRodCollider.enabled = false;
        }
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        isSnapped = false;
        TryReenableCollider();
    }

    private void OnHoverExited(HoverExitEventArgs args)
    {
        isHovering = false;
        TryReenableCollider();
    }

    private void TryReenableCollider()
    {
        if (!isSnapped && !isHovering && cachedRodCollider != null)
        {
            cachedRodCollider.enabled = true;
            cachedRodCollider = null;
            currentObject = null;
        }
    }

    Collider FindTargetCollider(Transform obj)
    {
        if (obj == null)
        {
            return null;
        }

        Transform rod = obj.Find(colliderNameToDisable);
        if (rod != null && rod.TryGetComponent(out Collider col))
        {
            return col;
        }

        return null;
    }
}
