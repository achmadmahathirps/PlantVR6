using UnityEngine;

public class MicroscopeLightSwitch : MonoBehaviour
{
    [Header("Target GameObjects")]
    public GameObject mainLensDarknessImage;
    public GameObject leftLensDarknessImage;
    public GameObject rightLensDarknessImage;

    [Header("Light Condition")]
    public Material microscopeLightMaterial;
    public Material microscopeLensLightMaterial;

    public bool isActivated = false;

    private void Start()
    {
        mainLensDarknessImage.SetActive(true);
        leftLensDarknessImage.SetActive(true);
        rightLensDarknessImage.SetActive(true);

        microscopeLightMaterial.DisableKeyword("_EMISSION");
        microscopeLensLightMaterial.DisableKeyword("_EMISSION");

        isActivated = false;
    }

    public void LightActivator()
    {
        isActivated = !isActivated;

        if (isActivated)
        {
            microscopeLightMaterial.EnableKeyword("_EMISSION");
            microscopeLensLightMaterial.EnableKeyword("_EMISSION");

            mainLensDarknessImage.SetActive(false);
            leftLensDarknessImage.SetActive(false);
            rightLensDarknessImage.SetActive(false);
        } else
        {
            microscopeLightMaterial.DisableKeyword("_EMISSION");
            microscopeLensLightMaterial.DisableKeyword("_EMISSION");

            mainLensDarknessImage.SetActive(true);
            leftLensDarknessImage.SetActive(true);
            rightLensDarknessImage.SetActive(true);
        }
    }
}
