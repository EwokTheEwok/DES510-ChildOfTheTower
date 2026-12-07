using UnityEngine;
using UnityEngine.Events;

public class BlockTriggerNode : MonoBehaviour
{
    public UnityEvent<GameObject, BlockTriggerType> TriggerEvent;
    bool _Active = false;
    [SerializeField] BlockTriggerType _EventType;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Block") && !_Active)
        {
            _Active = true;
            TriggerEvent?.Invoke(gameObject, _EventType);
        }
    }
}

public enum BlockTriggerType
{
    Nothing,
    Door
}
