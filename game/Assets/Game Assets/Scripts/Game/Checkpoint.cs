using System;
using UnityEngine;
using UnityEngine.Events;

public enum ShadowFlag
{
    Default,
    StartSuppressed,
    StartShake,
    Stop
}

public enum WorldFlag
{
    Default,
    Rain,
    Clear,
    End
}

public class Checkpoint : MonoBehaviour
{
    [SerializeField] CheckpointData _CheckpointData;

    public ParticleSystem _FanfarePrefab;

    bool _Activated = false;
    Vector3 _RestartPosition;
    UnityEvent<GameObject, CheckpointData> _ActivateEvent = new();

    void Start()
    {
        _RestartPosition = transform.Find("Restart").position;
    }

    public Vector3 RestartPosition()
    {
        return _RestartPosition;
    }
    
    public void OnActivate(UnityAction<GameObject, CheckpointData> call)
    {
        _ActivateEvent.AddListener(call);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_Activated && other.CompareTag("Player"))
        {
            ParticleSystem fanfare = Instantiate(_FanfarePrefab);
            fanfare.transform.position = _RestartPosition;
            fanfare.Play();
            _Activated = true;
            _ActivateEvent?.Invoke(gameObject, _CheckpointData);
        }
    }
}

[Serializable]
public class CheckpointData
{
    public ShadowFlag ShadowFlag = ShadowFlag.Default;
    public WorldFlag WorldFlag = WorldFlag.Default;
    public int BlockLimit = 10;
}
