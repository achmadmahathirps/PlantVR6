using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadMenuScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LoadFirstMenuScene()
    {
        SceneManager.LoadScene("1 - First Menu");
    }

    public void LoadSecondMenuScene()
    {
        SceneManager.LoadScene("2 - Second Menu");
    }

    public void LoadThirdMenuScene()
    {
        SceneManager.LoadScene("3 - Third Menu");
    }

    public void LoadFourthMenuScene()
    {
        SceneManager.LoadScene("4 - Fourth Menu");
    }
}
