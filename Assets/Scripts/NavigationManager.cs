using UnityEngine;
using UnityEngine.SceneManagement;

public class NavigationManager : MonoBehaviour
{
    public void GoToNextScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void GoToPreviousScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void GoToHome(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
