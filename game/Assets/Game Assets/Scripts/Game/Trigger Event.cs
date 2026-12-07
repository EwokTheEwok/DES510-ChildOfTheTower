using UnityEngine;
using UnityEngine.Events;

public class TriggerEvent : MonoBehaviour
{
    [SerializeField] UnityEvent _Event;

    private void OnTriggerEnter(Collider other)
    {
        _Event?.Invoke();
    }
}
