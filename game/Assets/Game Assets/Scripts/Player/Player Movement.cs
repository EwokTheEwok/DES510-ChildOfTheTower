using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //Public
    [Header("Player")]
    [SerializeField] float _Gravity = 30f;
    [SerializeField] float _WalkSpeed = 3.5f;
    [SerializeField] float _NormalSpeed = 7.0f;
    float _Speed = 7.0f;
    [SerializeField] float _JumpSpeed = 12.0f;
    [SerializeField] float _MoveAccel = 30.0f;
    [SerializeField] float _MoveDeaccel = 70.0f;
    [SerializeField] float _FallingJumpTime = 0.25f;
    float _FallingTimer = 0f;
    bool _HasJumped = false;

    //Private
    Camera _Camera;
    CharacterController _CharControl;
    PlayerInput _PlayerInput;
    InputActionMap _PlayerActionMap;
    Vector2 _MoveDir;
    Vector3 _Velocity;
    bool _MoveInput = false;
    Vector3 _WorldMoveDir;
    bool _Playing = true;
    bool _CanControl = false;
    bool _CanMove = true;

    //Animator
    [Header("Animation")]
    [SerializeField] float _MinIdleWait = 8.0f;
    [SerializeField] float _MaxIdleWait = 15.0f;
    public Animator Animator { get => _Animator; }
    Animator _Animator;
    readonly float _MinFalldistance = 1.25f;
    float _AirDistance;
    float _RandomMulti;
    float _TotalWaitTime;
    float _GoalWaitTime;

    BlockController2 _BlockController;

    private void Awake()
    {
        _Animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        UpdateIdleWaitTime();
        GameManager.Instance.PauseEvent.AddListener(OnPause);
        _Camera = Camera.main;
        _CharControl = GetComponent<CharacterController>();
        _PlayerInput = GetComponent<PlayerInput>();
        _PlayerActionMap = _PlayerInput.actions.FindActionMap("Player");
        _PlayerActionMap.Enable();

        _BlockController = GetComponent<BlockController2>();
        _BlockController.PlaceAnimationEvent.AddListener(OnPlaceBrick);
        _BlockController.UndoAnimationEvent.AddListener(UndoBlock);
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        _Animator.SetBool("isGrounded", _CharControl.isGrounded);

        PlayIdle2();

        if (_Playing)
        {
            _Animator.SetBool("Retrieving", _BlockController.GetRetrieveState());

            if (_CanControl)
                _WorldMoveDir = Quaternion.AngleAxis(_Camera.transform.eulerAngles.y, new Vector3(0f, 1f, 0f)) * new Vector3(_MoveDir.x, 0f, _MoveDir.y);

            //Vertical movement (gravity)
            if (_CharControl.isGrounded && _Velocity.y < 0)
                _Velocity.y = -1.0f;
            else
                _Velocity.y -= _Gravity * deltaTime;

            //Horizontral movement
            if (_MoveInput)
                _Velocity = Vector3.MoveTowards(_Velocity, new Vector3(_WorldMoveDir.x * _Speed, _Velocity.y, _WorldMoveDir.z * _Speed), _MoveAccel * deltaTime);
            else
                _Velocity = Vector3.MoveTowards(_Velocity, new Vector3(0f, _Velocity.y, 0f), _MoveDeaccel * deltaTime);


            _CharControl.Move(_Velocity * deltaTime);

            HandleAnimation();
        }

        if (!_CharControl.isGrounded)
        {
            _FallingTimer += deltaTime;
            _AirDistance += Mathf.Abs(_Velocity.y) * deltaTime;

            if (_AirDistance > _MinFalldistance && _Velocity.y < 0f)
            {
                _Animator.SetBool("Falling", true);
            }
        }
        else if (_CharControl.isGrounded)
        {

            _Animator.SetBool("Falling", false);
            if (_AirDistance > _MinFalldistance)
            {
                ResetAnimationTriggers();
                _Animator.SetTrigger("Landed");
            }

            _HasJumped = false;
            _FallingTimer = 0f;
            _AirDistance = 0.0f;
        }
    }

    void HandleAnimation()
    {
        if (_CanMove)
        {
            _Animator.SetFloat("inputX", Mathf.Round(_MoveDir.x));
            _Animator.SetFloat("inputY", Mathf.Round(_MoveDir.y));

            if (_WorldMoveDir.magnitude > 0f)
            {
                _Animator.SetBool("isWalking", true);
            }
            else
            {
                _Animator.SetBool("isWalking", false);
            }
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        _MoveDir = context.ReadValue<Vector2>();

        if (_MoveDir.magnitude > 0.0f)
            _MoveInput = true;
        else
            _MoveInput = false;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started && (_CharControl.isGrounded || _FallingTimer <= _FallingJumpTime) && !_HasJumped && _Playing && _CanControl)
        {
            _HasJumped = true;
            ResetAnimationTriggers();
            _Animator.SetTrigger("Jumping");
            _Velocity.y = _JumpSpeed;
        }
    }

    public void OnPlaceBrick(int direction)
    {
        _Animator.SetFloat("brickPlaceX", direction);
        ResetAnimationTriggers();
        _Animator.SetTrigger("Placing");

    }

    public void UndoBlock(int direction, bool ended)
    {
        _Animator.SetFloat("brickRetrieve", direction);
        if (ended)
        {
            ResetAnimationTriggers();
            _Animator.SetTrigger("Retrieved");
        }
    }

    void PlayIdle2()
    {
 
        if (_CharControl.velocity.magnitude == 0f)
        {
            _TotalWaitTime += Time.deltaTime;

            if (_TotalWaitTime > _GoalWaitTime)
            {
                int idleNum = Random.Range(1, 3);

                if (idleNum == 1)
                {
                    ResetAnimationTriggers();
                    _Animator.SetTrigger("Play Idle 2");
                    _TotalWaitTime = 0f;
                    UpdateIdleWaitTime();

                } else if (idleNum == 2){

                    ResetAnimationTriggers();
                    _Animator.SetTrigger("Play Idle 3");
                    _TotalWaitTime = 0f;
                    UpdateIdleWaitTime();

                }

            }
        }
        else
        {
            _TotalWaitTime = 0f;
        }
    }

    void UpdateIdleWaitTime()
    {
        _RandomMulti = Random.Range(0.0f, 1.0f);
        _GoalWaitTime = _MinIdleWait + ((_MaxIdleWait - _MinIdleWait) * _RandomMulti);
    }

    public void OnPause(bool value)
    {
        _Playing = !value;
        if (_Playing)
        {
            _PlayerActionMap.Enable();
            _Animator.speed = 1f;
            _MoveDir = Vector2.zero;
        }
        else
        {
            _PlayerActionMap.Disable();
            _Animator.speed = 0f;
        }
    }

    public void CanControl(bool value)
    {
        _CanControl = value;
        if (!value)
        {
            _WorldMoveDir = Vector3.zero;
            _Animator.SetFloat("inputX", Mathf.Round(_MoveDir.x));
            _Animator.SetFloat("inputY", Mathf.Round(_MoveDir.y));
        }
    }

    public void CanMove(bool value)
    {
        _CanMove = value;
        if (!value)
        {
            _Animator.SetBool("isWalking", false);
            _Animator.SetFloat("inputX", Mathf.Round(0));
            _Animator.SetFloat("inputY", Mathf.Round(0));
        }
    }

    public void ResetAnimationTriggers()
    {
        _Animator.ResetTrigger("Retrieved");
        _Animator.ResetTrigger("Jumping");
        _Animator.ResetTrigger("Placing");
        _Animator.ResetTrigger("Play Idle 2");
        _Animator.ResetTrigger("Landed");
    }

    public void Teleport(Vector3 _position)
    {
        _CharControl.enabled = false;
        _CanMove = false;
        transform.position = _position;
        _CharControl.enabled = true;
        _CanMove = true;
    }

    public void ManualJump()
    {
        _Velocity.y = _JumpSpeed;
        _Animator.SetTrigger("Jumping");
    }

    public void WalkMode(bool walking)
    {
        if (walking)
            _Speed = _WalkSpeed;
        else
            _Speed = _NormalSpeed;
    }
}