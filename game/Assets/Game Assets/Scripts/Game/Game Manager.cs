using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public enum GameEventTypes
{
    Block,
    Fall,
    Checkpoint,
    Restart,
    Shake,
    RainStart,
    RainStop
}

public class GameManager : MonoBehaviour
{
    private static GameManager _Instance;
    public static GameManager Instance { get => _Instance; }
    public Vector3 TowerPivot { get => _TowerCollider.transform.position; }
    public Tower Tower { get => _TowerCollider.GetComponent<Tower>(); }
    public GameObject Player { get => _Player; }
    public GameObject Blocks { get => _Blocks; }
    public GameObject UI { get => _UI; }
    public PlayerCamera PlayerCamera { get => _PlayerCCamera.GetComponent<PlayerCamera>(); }

    [Header("Checkpoint")]
    [SerializeField] string _CheckpointTag = "Checkpoint";
    List<GameObject> _CheckpointList = new();
    GameObject _CurrentCheckpoint = null;

    [Header("Spawn")]
    [SerializeField] GameObject _Spawn;

    [Header("Tower")]
    [SerializeField] GameObject _TowerCollider = null;

    [Header("Height & Sky")]
    [SerializeField] GameObject _HeightObject;
    [SerializeField] Color _StartColor;
    [SerializeField] Color _EndColor;
    float _PlayerTowerHeight = 0f;

    [Header("Shadow Ocean")]
    [SerializeField] GameObject _ShadowOcean = null;
    [SerializeField] float _MinSpeed = 0.5f;
    [SerializeField] float _MaxSpeed = 10f;
    [SerializeField] float _MinDistance = 5f;
    [SerializeField] float _MaxDistance = 30f;
    [SerializeField] float _ResetDistance = -30f;
    bool _Moving = false;
    Vector3 _ShadowInitialPosition;

    [Header("Rain")]
    [SerializeField] GameObject _Rain;
    [SerializeField] GameObject _RainEmitter;

    [Header("Player")]
    [SerializeField] GameObject _PlayerPrefab;
    GameObject _Player = null;
    public bool PlayerDied { get => _PlayerDied; }
    bool _PlayerDied = false;

    GameObject _DeathTrackingTarget;
    CharacterController _CharaController;
    BlockController2 _BlockController;
    InputActionMap _PlayerActionMap;
    CinemachineCamera _PlayerCCamera;
    [SerializeField] GameObject _Blocks = null;


    [Header("Core System Names")]
    [SerializeField] string _UIName = "UI";
    [SerializeField] string _SoundName = "Sound";
    GameObject _UI;


    [Header("Events")]
    [HideInInspector] public UnityEvent<GameEventTypes> GameEvent = new();
    [HideInInspector] public UnityEvent<bool> PauseEvent = new();

    //Flags
    bool _BlockStart = false;

    public bool CanPause { get => _CanPause; set => _CanPause = value; }
    bool _CanPause = true;
    public bool Ending { get => _Ending; set => _Ending = value; }
    bool _Ending = false;

    IEnumerator _RestartCoroutine;

    private bool _Raining = false;
    private ParticleSystem _RainSystem;

    private bool _Paused = false;
    public bool Paused
    {
        get => _Paused;
        set
        {
            Debug.Log("Game Manager: Pause (" + value + ")");
            _Paused = value;
            PauseEvent?.Invoke(value);
        }
    }

    void Awake()
    {
        if (Instance == null)
        {
            _Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        if (transform.parent == null)
            Debug.LogWarning("No 'Core' system container object");
        _UI = transform.parent.Find(_UIName).gameObject;

        List<GameObject> playerList = GameObject.FindGameObjectsWithTag("Player").ToList();
        foreach (GameObject player in playerList)
        {
            Destroy(player);
        }

        _Player = Instantiate(_PlayerPrefab);
        _Player.name = "PLAYER";
        _CharaController = _Player.GetComponent<CharacterController>();
        _CharaController.enabled = false;

        Physics.Raycast(_Spawn.transform.position, Vector3.down, out RaycastHit hitinfo, 50f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        Vector3 newPosition = hitinfo.point;
        newPosition.y += _CharaController.height / 1.95f;
        _Player.transform.position = newPosition;

        _CharaController.enabled = true;
    }
    void Start()
    {
        _CheckpointList = GameObject.FindGameObjectsWithTag(_CheckpointTag).ToList();
        foreach (GameObject checkpointObject in _CheckpointList)
        {
            checkpointObject.GetComponent<Checkpoint>().OnActivate(CheckpointActivate);
        }

        _ShadowOcean.GetComponent<ShadowOcean>().OnActivate(FellInShadow);
        _ShadowOcean.transform.position = new(0f, _ShadowOcean.transform.position.y, 0f);
        _ShadowInitialPosition = _ShadowOcean.transform.position;



        _BlockController = _Player.GetComponent<BlockController2>();
        _PlayerActionMap = _Player.GetComponent<PlayerInput>().actions.FindActionMap("Player");
        _PlayerCCamera = _Player.transform.Find("CCamera").GetComponent<CinemachineCamera>();
        _DeathTrackingTarget = new GameObject("Death Tracking Target");
        _RainSystem = transform.Find("Rain").Find("Rain Emitter").GetComponent<ParticleSystem>();
    }

    private void FixedUpdate()
    {
        if (!_Ending)
        {
            _PlayerTowerHeight = Mathf.InverseLerp(0f, _HeightObject.transform.position.y, _Player.transform.position.y);
            Color skyColor = Color.Lerp(_StartColor, _EndColor, _PlayerTowerHeight);
            Camera.main.backgroundColor = skyColor;
        }

        float distanceFromPlayer = _Player.transform.position.y - _ShadowOcean.transform.position.y;

        if (_Moving && !_Paused)
        {
            float distanceFromMinimum = distanceFromPlayer - _MinDistance;
            float distanceScale = Mathf.Clamp(distanceFromMinimum / (_MaxDistance - _MinDistance), 0f, 1f);
            float speed = Mathf.SmoothStep(_MinSpeed, _MaxSpeed, distanceScale);
            _ShadowOcean.transform.position += new Vector3(0f, speed * Time.fixedDeltaTime, 0f);
        }

        if (_Raining)
        {
            Vector3 rainPosition = _Rain.transform.position;
            rainPosition.x = _TowerCollider.transform.position.x;
            rainPosition.z = _TowerCollider.transform.position.z;
            rainPosition.y = _Player.transform.position.y + 25f;
            Vector3 rainEmitterPosition = _RainEmitter.transform.position;
            rainEmitterPosition.x = _Player.transform.position.x;
            rainEmitterPosition.z = _Player.transform.position.z;

            _RainEmitter.transform.position = rainEmitterPosition;
            _Rain.transform.position = rainPosition;
        }
    }

    private void FellInShadow()
    {
        _PlayerDied = true;
        GameEvent?.Invoke(GameEventTypes.Fall);
        _BlockController.Reset();
        _CharaController.excludeLayers = ~0;
        _PlayerActionMap.Disable();
        
        _DeathTrackingTarget.transform.position = _Player.transform.position;
        _PlayerCCamera.Target.TrackingTarget = _DeathTrackingTarget.transform;
        Debug.Log("death");

        _RestartCoroutine = Restart();
        StartCoroutine(_RestartCoroutine);  
    }

    private IEnumerator Restart()
    {
        yield return new WaitForSeconds(2f);

        Vector3 playerRestartPosition;
        if (_CurrentCheckpoint != null)
            playerRestartPosition = _CurrentCheckpoint.GetComponent<Checkpoint>().RestartPosition();
        else
        {
            Physics.Raycast(_Spawn.transform.position, Vector3.down, out RaycastHit hitinfo, 50f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            Vector3 newPosition = hitinfo.point;
            newPosition.y += _CharaController.height / 1.95f;
            playerRestartPosition = newPosition;
        }

        Vector3 shadowRestartPosition = new (0.0f, playerRestartPosition.y + _ResetDistance, 0.0f);
        if (_ShadowInitialPosition.y > shadowRestartPosition.y)
            _ShadowOcean.transform.position = _ShadowInitialPosition;
        else
            _ShadowOcean.transform.position = shadowRestartPosition;

        _CharaController.excludeLayers = 0;
        _CharaController.detectCollisions = true;
        _CharaController.enabled = false;
        _Player.transform.position = playerRestartPosition;
        _CharaController.enabled = true;
        _CharaController.detectCollisions = true;
        _PlayerActionMap.Enable();
        PlayerCamera.ResetTarget();
        PlayerCamera.RotateOutside();
        GameEvent?.Invoke(GameEventTypes.Restart);
        _PlayerDied = false;

        yield return null;
    }

    private void CheckpointActivate(GameObject checkpointObject, CheckpointData data)
    {
        switch (data.ShadowFlag)
        {
            case ShadowFlag.StartSuppressed:
                _Moving = true;
                break;
            case ShadowFlag.StartShake:
                _PlayerCCamera.gameObject.GetComponent<PlayerCamera>().ShakeCamera();
                GameEvent?.Invoke(GameEventTypes.Shake);
                _Moving = true;
                break;
            case ShadowFlag.Stop:
                _Moving = false;
                break;
            default:
                break;
        }

        switch (data.WorldFlag)
        {
            case WorldFlag.Rain:
                _Raining = true;
                GameEvent?.Invoke(GameEventTypes.RainStart);
                _RainSystem.Play();
                break;
            case WorldFlag.Clear:
                _Raining = false;
                GameEvent?.Invoke(GameEventTypes.RainStop);
                _RainSystem.Stop();
                break;
            case WorldFlag.End:
                //End cutscene
                break;
            default:
                break;
        }

        _Player.GetComponent<BlockController2>().SetBlockLimit(data.BlockLimit);
        _CurrentCheckpoint = checkpointObject;
        GameEvent?.Invoke(GameEventTypes.Checkpoint);
        Debug.Log("Checkpoint: " + _CheckpointList.IndexOf(_CurrentCheckpoint) + " Activated");
    }

    public float ShadowOceanDistance()
    {
        return _Player.transform.position.y - _ShadowOcean.transform.position.y;
    }

    public void InitialBlockStart()
    {
        if (!_BlockStart)
        {
            _BlockStart = true;
            GameEvent?.Invoke(GameEventTypes.Block);
        }
    }

    public bool InitialBlockCheck()
    {
        return _BlockStart;
    }

    public void ResetShadowOcean()
    {
        _ShadowOcean.transform.position = _ShadowInitialPosition;
    }
}