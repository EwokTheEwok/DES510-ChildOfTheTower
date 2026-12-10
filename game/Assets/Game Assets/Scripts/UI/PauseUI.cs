using UnityEngine;

public class pauseUI : MonoBehaviour
{
    [SerializeField] private GameObject PauseUIContainer;
    [SerializeField] private GameObject PauseContainer;
    [SerializeField] private GameObject ControlsContainer;
    GameManager _GameManagerInstance;

    private void Update()
    {
        
        if (_GameManagerInstance.Paused || !_GameManagerInstance.CanPause)
            PauseUIContainer.SetActive(false);
        else
            PauseUIContainer.SetActive(true);
    }

    private void Start()
    {
        _GameManagerInstance = GameManager.Instance;
    }
}
