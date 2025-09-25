using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartScene : MonoBehaviour
{
    public void RestartSceneFunction()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }  
    
}
