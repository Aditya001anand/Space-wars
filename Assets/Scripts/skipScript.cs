using UnityEngine;
using UnityEngine.SceneManagement;

public class skipScript : MonoBehaviour
{
    public string nextSceneName = "Main Menu"; // Replace with your next scene

    public void SkipIntro()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
