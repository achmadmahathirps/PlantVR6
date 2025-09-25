using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class LockSnappedSample : MonoBehaviour
{
    public XRSocketInteractor socket;

    private void OnEnable()
    {
        socket.selectEntered.AddListener(OnSelectEntered);
    }

    private void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnSelectEntered);
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        XRBaseInteractable snappedObject = args.interactableObject.transform.GetComponent<XRBaseInteractable>();

        if (snappedObject != null)
        {
            snappedObject.interactionLayers = InteractionLayerMask.GetMask("Sample");
        }
    }
}
