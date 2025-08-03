using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] float sceneLoadDelay = 2f;
    ScoreKeeper scoreKeeper;
    void Awake()
    {
        scoreKeeper = FindObjectOfType<ScoreKeeper>();
    }
 public void LoadGame()
{
    if (scoreKeeper != null)
    {
        scoreKeeper.ResetScore();
    }
    SceneManager.LoadScene("Game");
}

    public void LoadMainManu()
    {
        SceneManager.LoadScene("Main Menu");
    }
    public void LoadGameOver()
    {
        StartCoroutine(WaitAndLoad("EndScreen", sceneLoadDelay));
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("WHY :( ");
    }
    public void LoadCredits()
{
    SceneManager.LoadScene("Credits");
}


    IEnumerator WaitAndLoad(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
    }
}
