using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class StartCutscene : MonoBehaviour
{
    bool _Active = false;
    bool _Finished = false;

    [Header("Black Screen")]
    [SerializeField] float _FadeDuration = 1f;
    [SerializeField] Image _BlackScreen;

    [Header("Cinemachine")]
    [SerializeField] CinemachineCamera _CinemachineCamera;

    [Header("Waypoints")]
    [SerializeField] float _WalkSpeed = 7f;
    [SerializeField] GameObject _Waypoint0;
    [SerializeField] GameObject _Waypoint1;
    [SerializeField] GameObject _Waypoint2;
    [SerializeField] GameObject _Waypoint3;

    [Header("Block")]
    [SerializeField] GameObject _Block;
    [SerializeField] GameObject _FallEndPosition;
    [SerializeField] float _DropDuration = 0.2f;

    [Header("Audio Events")]
    [SerializeField] AK.Wwise.Event _PlayerJump;
    [SerializeField] AK.Wwise.Event _GrabBrick;
    [SerializeField] AK.Wwise.Event _BrickFall;
    [SerializeField] AK.Wwise.Event _IntroMusic;

    IEnumerator _IntroCoroutine;


    public void Activate()
    {
        if (!_Active)
        {
            _Active = true;
            _IntroCoroutine = PlayCutscene();
            StartCoroutine(_IntroCoroutine);
            _IntroMusic.Post(gameObject);
        }
    }

    void OnPause(bool paused)
    {
        if (_Active && !_Finished)
        {
            if (paused)
                StopAllCoroutines();
            else
                StartCoroutine(_IntroCoroutine);
        }
    }

    private IEnumerator PlayCutscene()
    {
        GameObject player = GameManager.Instance.Player;
        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        CharacterController charControl = player.GetComponent<CharacterController>();
        Animator animator = playerMovement.Animator;
        player.GetComponent<PlayerMovement>().CanControl(false);

        //Fade to black
        _BlackScreen.CrossFadeAlpha(1f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration);

        //Swap to camera
        _CinemachineCamera.gameObject.SetActive(true);

        //Teleport player to start waypoint
        playerMovement.Teleport(_Waypoint0.transform.position);
        playerMovement.CanMove(false);
        playerMovement.CanControl(false);

        //Unfade
        _BlackScreen.CrossFadeAlpha(0f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration);

        ///////////////////////////
        //Walk to block
        yield return StartCoroutine(ManualWalk(animator, charControl, player.transform, _Waypoint1.transform.position, 1));

        //Drop block
        _Block.transform.DOMove(_FallEndPosition.transform.position, _DropDuration);

        yield return StartCoroutine(ManualWalk(animator, charControl, player.transform, _Waypoint2.transform.position, 2));

        _BrickFall.Post(gameObject);
        //////////////////////////////////

        playerMovement.ManualJump();
        _PlayerJump.Post(gameObject);
        yield return new WaitForSeconds(2f);

        yield return StartCoroutine(ManualWalk(animator, charControl, player.transform, _Waypoint3.transform.position, 3));
        
        yield return new WaitForSeconds(0.5f);

        _Block.SetActive(false);
        animator.SetFloat("brickRetrieve", 0);
        _GrabBrick.Post(gameObject);
        playerMovement.Animator.SetTrigger("Retrieved");
        player.transform.Find("Player Sprites").Find("Block Sprite").GetComponent<SpriteRenderer>().enabled = true;

        _BlackScreen.CrossFadeAlpha(1f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration);
        _CinemachineCamera.gameObject.SetActive(false);

        _BlackScreen.CrossFadeAlpha(0f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration);
        playerMovement.CanMove(true);
        playerMovement.CanControl(true);

        _Finished = true;
        GameManager.Instance.InitialBlockStart();
    }

    IEnumerator ManualWalk(Animator _animator, CharacterController _char, Transform _playerTransform, Vector3 _target, int index)
    {
        if (index == 1 || index == 3)
        {
            _animator.SetBool("isWalking", true);
            _animator.SetFloat("inputX", Mathf.Round(1));
            _animator.SetFloat("inputY", Mathf.Round(0));
        }

        float currentWalkSpeed = index == 3 ? 0f : _WalkSpeed;
        while (true)
        {
            if (index == 3 && currentWalkSpeed <= _WalkSpeed)
                currentWalkSpeed += _WalkSpeed / 100f;

            Vector3 playerPos = _playerTransform.position;
            Vector3 newPosition = Vector3.MoveTowards(playerPos, _target, currentWalkSpeed * Time.deltaTime);
            Vector3 displacement = newPosition - playerPos;
            displacement.y = -1f;
            _char.Move(displacement);
            if (Vector3.Distance(playerPos, _target) < 2.5f)
                break;

            yield return null;
        }

        if (index == 2 || index == 3)
        {
            _animator.SetBool("isWalking", false);
            _animator.SetFloat("inputX", Mathf.Round(0));
            _animator.SetFloat("inputY", Mathf.Round(0));
        }
    }

    private void Start()
    {
        _BlackScreen.gameObject.SetActive(true);
        _BlackScreen.CrossFadeAlpha(0f, 0f, true);
        GameManager.Instance.PauseEvent.AddListener(OnPause);
    }

    void Update()
    {
        
    }

}
