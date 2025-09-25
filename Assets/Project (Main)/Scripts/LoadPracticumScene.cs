using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadPracticumScene : MonoBehaviour
{
    public void LoadSelectionScene()
    {
        SceneManager.LoadScene("Laboratory - Selection");
    }

    public void LoadTestScene()
    {
        SceneManager.LoadScene("Laboratory - Empty");
    }

    public void LoadSunflowerScene()
    {
        SceneManager.LoadScene("Laboratory - Sunflower");
    }

    public void LoadJagungScene()
    {
        SceneManager.LoadScene("Laboratory - Jagung");
    }

    public void LoadPapayaScene()
    {
        SceneManager.LoadScene("Laboratory - Pepaya");
    }
}
