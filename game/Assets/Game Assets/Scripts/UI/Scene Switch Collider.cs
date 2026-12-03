using UnityEngine;

public class SceneSwitchCollider : MonoBehaviour
{
    [SerializeField] private SceneSwitch sceneSwitch;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            sceneSwitch.LoadScene("Ending Scene");
        }
    }
}
