using UnityEngine;

public class SampleLiquidActivator : MonoBehaviour
{
    [Header("Liquid/Solution")]
    public GameObject solutionAreaAquades;
    public GameObject solutionAreaAnilinSulfate;


    void Start()
    {
        solutionAreaAquades.SetActive(false);
        solutionAreaAnilinSulfate.SetActive(false);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("AquadesLiquid"))
        {
            solutionAreaAquades.SetActive(true);
        }

        if (other.CompareTag("AnilinSulfateLiquid"))
        {
            solutionAreaAnilinSulfate.SetActive(true);
        }
       
    }
}
