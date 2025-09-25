using UnityEngine;

public class LampLightSwitch : MonoBehaviour
{
    [Header("Light Condition")]
    public Material lampLightMaterial;
    public GameObject lampLight;

    public bool isActivated = false;

    private void Start()
    {
        //lampLightMaterial.DisableKeyword("_EMISSION");
        //lampLight.SetActive(false);
        //isActivated = false;

        lampLightMaterial.EnableKeyword("_EMISSION");
        lampLight.SetActive(true);
        isActivated = true;
    }

    public void LampLightActivator()
    {
        isActivated = !isActivated;

        if (isActivated)
        {
            lampLightMaterial.EnableKeyword("_EMISSION");
            lampLight.SetActive(true);
        }
        else
        {
            lampLightMaterial.DisableKeyword("_EMISSION");
            lampLight.SetActive(false);
        }
    }
}
