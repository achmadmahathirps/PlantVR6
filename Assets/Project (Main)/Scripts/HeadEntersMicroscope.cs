using UnityEngine;

public class HeadEntersMicroscope : MonoBehaviour
{
    public GameObject sphereView;
    public GameObject microscopeVisuals;
    public GameObject binocularViews;

    public void Start()
    {
        sphereView.SetActive(false);
        microscopeVisuals.SetActive(true);
        binocularViews.SetActive(true);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MainCamera") && (sphereView != null))
        {
            sphereView.SetActive(true);
            microscopeVisuals.SetActive(false);
            binocularViews.SetActive(false);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        sphereView.SetActive(false);
        microscopeVisuals.SetActive(true);
        binocularViews.SetActive(true);
    }
}
