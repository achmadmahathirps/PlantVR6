using UnityEngine;

public class TurretLensTrigger : MonoBehaviour
{
    [Header("Lens Image Category")]
    public GameObject lensImage4x;
    public GameObject lensImage10x;
    public GameObject lensImage40x;
    public GameObject lensImage100x;

    private void Start()
    {
        lensImage4x.SetActive(true);
        lensImage10x.SetActive(false);
        lensImage40x.SetActive(false);
        lensImage100x.SetActive(false);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("4xLens"))
        {
            lensImage4x.SetActive(true);
            lensImage10x.SetActive(false);
            lensImage40x.SetActive(false);
            lensImage100x.SetActive(false);
        }

        if (other.CompareTag("10xLens"))
        {
            lensImage4x.SetActive(false);
            lensImage10x.SetActive(true);
            lensImage40x.SetActive(false);
            lensImage100x.SetActive(false);
        }

        if (other.CompareTag("40xLens"))
        {
            lensImage4x.SetActive(false);
            lensImage10x.SetActive(false);
            lensImage40x.SetActive(true);
            lensImage100x.SetActive(false);
        }

        if (other.CompareTag("100xLens"))
        {
            lensImage4x.SetActive(false);
            lensImage10x.SetActive(false);
            lensImage40x.SetActive(false);
            lensImage100x.SetActive(true);
        }
    }
}
