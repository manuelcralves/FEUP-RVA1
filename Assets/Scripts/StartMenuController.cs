using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    [SerializeField] private string gardenSceneName = "Garden";

    public void StartGame()
    {
        SceneManager.LoadScene(gardenSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        Debug.Log("QuitGame called (Editor will not quit).");
#else
        Application.Quit();
#endif
    }
}
