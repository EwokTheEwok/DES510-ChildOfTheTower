using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class TitleScreen : MonoBehaviour
{
    [SerializeField] private string gameSceneName;
    [SerializeField] private string endingSceneName;

    public AK.Wwise.Event StopTitleMusic;

    public void Play()
    {
        StopTitleMusic.Post(gameObject);
        SceneManager.LoadScene(gameSceneName);
    }

    public void Home()
    {
        StopTitleMusic.Post(gameObject);
        SceneManager.LoadScene(endingSceneName);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
