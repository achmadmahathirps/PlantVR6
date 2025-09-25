using UnityEngine;

// This is for the 4x lens
public class SampleEnterMicroscope : MonoBehaviour
{

    [Header("PARENT LENS")]
    public GameObject mainLensImage;
    public GameObject leftLensImage;
    public GameObject rightLensImage;

    [Header("MAIN LENS")]

    [Header("Carica Papaya")]
    public GameObject mainKolenkimCS;
    public GameObject mainParenkimCS;
    public GameObject mainSklerenkimCS;

    public GameObject mainKolenkimLS;
    public GameObject mainParenkimLS;
    public GameObject mainSklerenkimLS;

    [Header("Sunflower")]
    public GameObject mainFloemCS;
    public GameObject mainAkarDikotilCS;
    public GameObject mainBatangDikotilCS;

    public GameObject mainFloemLS;
    public GameObject mainAkarDikotilLS;
    public GameObject mainBatangDikotilLS;

    [Header("Corn")]
    public GameObject mainEpidermisStomataCS;
    public GameObject mainAkarMonokotilCS;
    public GameObject mainBatangMonokotilCS;
    public GameObject mainDaunMonokotilCS;

    public GameObject mainEpidermisStomataLS;
    public GameObject mainAkarMonokotilLS;
    public GameObject mainBatangMonokotilLS;
    public GameObject mainDaunMonokotilLS;

    public GameObject mainTrikoma;

    [Header("RIGHT LENS")]

    [Header("Carica Papaya")]
    public GameObject rightKolenkimCS;
    public GameObject rightParenkimCS;
    public GameObject rightSklerenkimCS;

    public GameObject rightKolenkimLS;
    public GameObject rightParenkimLS;
    public GameObject rightSklerenkimLS;

    [Header("Sunflower")]
    public GameObject rightFloemCS;
    public GameObject rightAkarDikotilCS;
    public GameObject rightBatangDikotilCS;

    public GameObject rightFloemLS;
    public GameObject rightAkarDikotilLS;
    public GameObject rightBatangDikotilLS;

    [Header("Corn")]
    public GameObject rightEpidermisStomataCS;
    public GameObject rightAkarMonokotilCS;
    public GameObject rightBatangMonokotilCS;
    public GameObject rightDaunMonokotilCS;

    public GameObject rightEpidermisStomataLS;
    public GameObject rightAkarMonokotilLS;
    public GameObject rightBatangMonokotilLS;
    public GameObject rightDaunMonokotilLS;

    public GameObject rightTrikoma;

    [Header("LEFT LENS")]

    [Header("Carica Papaya")]
    public GameObject leftKolenkimCS;
    public GameObject leftParenkimCS;
    public GameObject leftSklerenkimCS;

    public GameObject leftKolenkimLS;
    public GameObject leftParenkimLS;
    public GameObject leftSklerenkimLS;

    [Header("Sunflower")]
    public GameObject leftFloemCS;
    public GameObject leftAkarDikotilCS;
    public GameObject leftBatangDikotilCS;

    public GameObject leftFloemLS;
    public GameObject leftAkarDikotilLS;
    public GameObject leftBatangDikotilLS;

    [Header("Corn")]
    public GameObject leftEpidermisStomataCS;
    public GameObject leftAkarMonokotilCS;
    public GameObject leftBatangMonokotilCS;
    public GameObject leftDaunMonokotilCS;

    public GameObject leftEpidermisStomataLS;
    public GameObject leftAkarMonokotilLS;
    public GameObject leftBatangMonokotilLS;
    public GameObject leftDaunMonokotilLS;

    public GameObject leftTrikoma;

    public void Start()
    {

        // Parent lens
        mainLensImage.SetActive(false);
        leftLensImage.SetActive(false);
        rightLensImage.SetActive(false);

        // Main lens
        // - Carica Papaya
        mainKolenkimCS.SetActive(false);
        mainParenkimCS.SetActive(false);
        mainSklerenkimCS.SetActive(false);

        mainKolenkimLS.SetActive(false);
        mainParenkimLS.SetActive(false);
        mainSklerenkimLS.SetActive(false);


        // - Seruni
        mainFloemCS.SetActive(false);
        mainAkarDikotilCS.SetActive(false);
        mainBatangDikotilCS.SetActive(false);

        mainFloemLS.SetActive(false);
        mainAkarDikotilLS.SetActive(false);
        mainBatangDikotilLS.SetActive(false);


        // - Corn
        mainEpidermisStomataCS.SetActive(false);
        mainAkarMonokotilCS.SetActive(false);
        mainBatangMonokotilCS.SetActive(false);
        mainDaunMonokotilCS.SetActive(false);

        mainEpidermisStomataLS.SetActive(false);
        mainAkarMonokotilLS.SetActive(false);
        mainBatangMonokotilLS.SetActive(false);
        mainDaunMonokotilLS.SetActive(false);

        mainTrikoma.SetActive(false);

        // Right lens
        // - Carica Papaya
        rightKolenkimCS.SetActive(false);
        rightParenkimCS.SetActive(false);
        rightSklerenkimCS.SetActive(false);

        rightKolenkimLS.SetActive(false);
        rightParenkimLS.SetActive(false);
        rightSklerenkimLS.SetActive(false);

        // - Seruni
        rightFloemCS.SetActive(false);
        rightAkarDikotilCS.SetActive(false);
        rightBatangDikotilCS.SetActive(false);

        rightFloemLS.SetActive(false);
        rightAkarDikotilLS.SetActive(false);
        rightBatangDikotilLS.SetActive(false);

        // - Corn
        rightEpidermisStomataCS.SetActive(false);
        rightAkarMonokotilCS.SetActive(false);
        rightBatangMonokotilCS.SetActive(false);
        rightDaunMonokotilCS.SetActive(false);

        rightEpidermisStomataLS.SetActive(false);
        rightAkarMonokotilLS.SetActive(false);
        rightBatangMonokotilLS.SetActive(false);
        rightDaunMonokotilLS.SetActive(false);

        rightTrikoma.SetActive(false);

        // Left lens
        // - Carica Papaya
        leftKolenkimCS.SetActive(false);
        leftParenkimCS.SetActive(false);
        leftSklerenkimCS.SetActive(false);

        leftKolenkimLS.SetActive(false);
        leftParenkimLS.SetActive(false);
        leftSklerenkimLS.SetActive(false);

        // - Seruni
        leftFloemCS.SetActive(false);
        leftAkarDikotilCS.SetActive(false);
        leftBatangDikotilCS.SetActive(false);

        leftFloemLS.SetActive(false);
        leftAkarDikotilLS.SetActive(false);
        leftBatangDikotilLS.SetActive(false);

        // - Corn
        leftEpidermisStomataCS.SetActive(false);
        leftAkarMonokotilCS.SetActive(false);
        leftBatangMonokotilCS.SetActive(false);
        leftDaunMonokotilCS.SetActive(false);

        leftEpidermisStomataLS.SetActive(false);
        leftAkarMonokotilLS.SetActive(false);
        leftBatangMonokotilLS.SetActive(false);
        leftDaunMonokotilLS.SetActive(false);

        leftTrikoma.SetActive(false);
    }

    public void OnTriggerEnter(Collider other)
    {
        mainLensImage.SetActive(true);
        leftLensImage.SetActive(true);
        rightLensImage.SetActive(true);

        // Carica Papaya
        // CS
        if (other.CompareTag("KolenkimCS"))
        {
            leftKolenkimCS.SetActive(true);
            rightKolenkimCS.SetActive(true);
            mainKolenkimCS.SetActive(true);
        }

        if (other.CompareTag("ParenkimCS"))
        {
            leftParenkimCS.SetActive(true);
            rightParenkimCS.SetActive(true);
            mainParenkimCS.SetActive(true);
        }

        if (other.CompareTag("SklerenkimCS"))
        {
            leftSklerenkimCS.SetActive(true);
            rightSklerenkimCS.SetActive(true);
            mainSklerenkimCS.SetActive(true);
        }

        // LS
        if (other.CompareTag("KolenkimLS"))
        {
            leftKolenkimLS.SetActive(true);
            rightKolenkimLS.SetActive(true);
            mainKolenkimLS.SetActive(true);
        }

        if (other.CompareTag("ParenkimLS"))
        {
            leftParenkimLS.SetActive(true);
            rightParenkimLS.SetActive(true);
            mainParenkimLS.SetActive(true);
        }

        if (other.CompareTag("SklerenkimLS"))
        {
            leftSklerenkimLS.SetActive(true);
            rightSklerenkimLS.SetActive(true);
            mainSklerenkimLS.SetActive(true);
        }

        // Seruni
        // CS
        if (other.CompareTag("FloemCS"))
        {
            leftFloemCS.SetActive(true);
            rightFloemCS.SetActive(true);
            mainFloemCS.SetActive(true);
        }

        if (other.CompareTag("AkarDikotilCS"))
        {
            leftAkarDikotilCS.SetActive(true);
            rightAkarDikotilCS.SetActive(true);
            mainAkarDikotilCS.SetActive (true);
        }

        if (other.CompareTag("BatangDikotilCS"))
        {
            leftBatangDikotilCS.SetActive(true);
            rightBatangDikotilCS.SetActive(true);
            mainBatangDikotilCS.SetActive(true);
        }

        // LS
        if (other.CompareTag("FloemLS"))
        {
            leftFloemLS.SetActive(true);
            rightFloemLS.SetActive(true);
            mainFloemLS.SetActive(true);
        }

        if (other.CompareTag("AkarDikotilLS"))
        {
            leftAkarDikotilLS.SetActive(true);
            rightAkarDikotilLS.SetActive(true);
            mainAkarDikotilLS.SetActive(true);
        }

        if (other.CompareTag("BatangDikotilLS"))
        {
            leftBatangDikotilLS.SetActive(true);
            rightBatangDikotilLS.SetActive(true);
            mainBatangDikotilLS.SetActive(true);
        }

        // Jagung
        // CS
        if (other.CompareTag("EpidermisStomataCS"))
        {
            leftEpidermisStomataCS.SetActive(true);
            rightEpidermisStomataCS.SetActive (true);
            mainEpidermisStomataCS.SetActive(true);
        }

        if (other.CompareTag("AkarMonokotilCS"))
        {
            leftAkarMonokotilCS.SetActive(true);
            rightAkarMonokotilCS.SetActive(true);
            mainAkarMonokotilCS.SetActive(true);
        }

        if (other.CompareTag("BatangMonokotilCS"))
        {
            leftBatangMonokotilCS.SetActive(true);
            rightBatangMonokotilCS.SetActive(true);
            mainBatangMonokotilCS.SetActive(true);
        }

        if (other.CompareTag("DaunMonokotilCS"))
        {
            leftDaunMonokotilCS.SetActive(true);
            rightDaunMonokotilCS.SetActive(true);
            mainDaunMonokotilCS.SetActive(true);
        }

        // LS
        if (other.CompareTag("EpidermisStomataLS"))
        {
            leftEpidermisStomataLS.SetActive(true);
            rightEpidermisStomataLS.SetActive(true);
            mainEpidermisStomataLS.SetActive(true);
        }

        if (other.CompareTag("AkarMonokotilLS"))
        {
            leftAkarMonokotilLS.SetActive(true);
            rightAkarMonokotilLS.SetActive(true);
            mainAkarMonokotilLS.SetActive(true);
        }

        if (other.CompareTag("BatangMonokotilLS"))
        {
            leftBatangMonokotilLS.SetActive(true);
            rightBatangMonokotilLS.SetActive(true);
            mainBatangMonokotilLS.SetActive(true);
        }

        if (other.CompareTag("DaunMonokotilLS"))
        {
            leftDaunMonokotilLS.SetActive(true);
            rightDaunMonokotilLS.SetActive(true);
            mainDaunMonokotilLS.SetActive(true);
        }

        // Others
        if (other.CompareTag("Trikoma"))
        {
            leftTrikoma.SetActive(true);
            rightTrikoma.SetActive(true);
            mainTrikoma.SetActive(true);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        // Parent lens
        mainLensImage.SetActive(false);
        leftLensImage.SetActive(false);
        rightLensImage.SetActive(false);

        // Main lens
        // - Carica Papaya
        mainKolenkimCS.SetActive(false);
        mainParenkimCS.SetActive(false);
        mainSklerenkimCS.SetActive(false);

        mainKolenkimLS.SetActive(false);
        mainParenkimLS.SetActive(false);
        mainSklerenkimLS.SetActive(false);


        // - Seruni
        mainFloemCS.SetActive(false);
        mainAkarDikotilCS.SetActive(false);
        mainBatangDikotilCS.SetActive(false);

        mainFloemLS.SetActive(false);
        mainAkarDikotilLS.SetActive(false);
        mainBatangDikotilLS.SetActive(false);


        // - Corn
        mainEpidermisStomataCS.SetActive(false);
        mainAkarMonokotilCS.SetActive(false);
        mainBatangMonokotilCS.SetActive(false);
        mainDaunMonokotilCS.SetActive(false);

        mainEpidermisStomataLS.SetActive(false);
        mainAkarMonokotilLS.SetActive(false);
        mainBatangMonokotilLS.SetActive(false);
        mainDaunMonokotilLS.SetActive(false);

        mainTrikoma.SetActive(false);

        // Right lens
        // - Carica Papaya
        rightKolenkimCS.SetActive(false);
        rightParenkimCS.SetActive(false);
        rightSklerenkimCS.SetActive(false);

        rightKolenkimLS.SetActive(false);
        rightParenkimLS.SetActive(false);
        rightSklerenkimLS.SetActive(false);

        // - Seruni
        rightFloemCS.SetActive(false);
        rightAkarDikotilCS.SetActive(false);
        rightBatangDikotilCS.SetActive(false);

        rightFloemLS.SetActive(false);
        rightAkarDikotilLS.SetActive(false);
        rightBatangDikotilLS.SetActive(false);

        // - Corn
        rightEpidermisStomataCS.SetActive(false);
        rightAkarMonokotilCS.SetActive(false);
        rightBatangMonokotilCS.SetActive(false);
        rightDaunMonokotilCS.SetActive(false);

        rightEpidermisStomataLS.SetActive(false);
        rightAkarMonokotilLS.SetActive(false);
        rightBatangMonokotilLS.SetActive(false);
        rightDaunMonokotilLS.SetActive(false);

        rightTrikoma.SetActive(false);

        // Left lens
        // - Carica Papaya
        leftKolenkimCS.SetActive(false);
        leftParenkimCS.SetActive(false);
        leftSklerenkimCS.SetActive(false);

        leftKolenkimLS.SetActive(false);
        leftParenkimLS.SetActive(false);
        leftSklerenkimLS.SetActive(false);

        // - Seruni
        leftFloemCS.SetActive(false);
        leftAkarDikotilCS.SetActive(false);
        leftBatangDikotilCS.SetActive(false);

        leftFloemLS.SetActive(false);
        leftAkarDikotilLS.SetActive(false);
        leftBatangDikotilLS.SetActive(false);

        // - Corn
        leftEpidermisStomataCS.SetActive(false);
        leftAkarMonokotilCS.SetActive(false);
        leftBatangMonokotilCS.SetActive(false);
        leftDaunMonokotilCS.SetActive(false);

        leftEpidermisStomataLS.SetActive(false);
        leftAkarMonokotilLS.SetActive(false);
        leftBatangMonokotilLS.SetActive(false);
        leftDaunMonokotilLS.SetActive(false);

        leftTrikoma.SetActive(false);

    }
}
