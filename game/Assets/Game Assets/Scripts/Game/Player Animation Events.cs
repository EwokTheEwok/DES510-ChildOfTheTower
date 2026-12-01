using UnityEngine;
using UnityEngine.Events;

public class PlayerAnimationEvents : MonoBehaviour
{
    [SerializeField] UnityEvent WakeUpEvent = new();
    [SerializeField] UnityEvent ResetEvent = new();

    public void WakeUp()
    {
        WakeUpEvent?.Invoke();
    }

    public void ResetTriggers()
    {
        ResetEvent?.Invoke();
    }
}
