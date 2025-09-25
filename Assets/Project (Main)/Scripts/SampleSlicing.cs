using UnityEngine;

public class SampleSlicing : MonoBehaviour
{
    public GameObject plantSample;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Razor"))
        {
            Instantiate(plantSample, other.transform.position, other.transform.rotation);
        }
    }
}
