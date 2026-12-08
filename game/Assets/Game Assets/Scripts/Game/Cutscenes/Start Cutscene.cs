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
                StopCoroutine(_IntroCoroutine);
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

        //Unfade
        _BlackScreen.CrossFadeAlpha(0f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration);

        ///////////////////////////
        //Walk to block
        animator.SetBool("isWalking", true);
        animator.SetFloat("inputX", Mathf.Round(1));
        animator.SetFloat("inputY", Mathf.Round(0));

        while (true)
        {
            Vector3 newPosition = Vector3.MoveTowards(player.transform.position, _Waypoint1.transform.position, _WalkSpeed * Time.deltaTime);
            Vector3 displacement = newPosition - player.transform.position;
            displacement.y = -1f;
            charControl.Move(displacement);

            if (Vector3.Distance(player.transform.position, _Waypoint1.transform.position) < 2.5f)
                break;

            yield return null;
        }

        //Drop block
        _Block.transform.DOMove(_FallEndPosition.transform.position, _DropDuration);

        while (true)
        {
            Vector3 newPosition = Vector3.MoveTowards(player.transform.position, _Waypoint2.transform.position, _WalkSpeed * Time.deltaTime);
            Vector3 displacement = newPosition - player.transform.position;
            displacement.y = -1f;
            charControl.Move(displacement);

            if (Vector3.Distance(player.transform.position, _Waypoint2.transform.position) < 2.5f)
                break;

            yield return null;
        }
        animator.SetBool("isWalking", false);
        _BrickFall.Post(gameObject);
        animator.SetFloat("inputX", Mathf.Round(0));
        animator.SetFloat("inputY", Mathf.Round(0));
        //////////////////////////////////

        playerMovement.ManualJump();
        _PlayerJump.Post(gameObject);
        yield return new WaitForSeconds(2f);

        animator.SetBool("isWalking", true);
        animator.SetFloat("inputX", Mathf.Round(1));
        animator.SetFloat("inputY", Mathf.Round(0));

        float currentWalkSpeed = 0f;
        while (true)
        {
            if (currentWalkSpeed <= _WalkSpeed)
                currentWalkSpeed += _WalkSpeed / 100f;

            Vector3 newPosition = Vector3.MoveTowards(player.transform.position, _Waypoint3.transform.position, currentWalkSpeed * Time.deltaTime);
            Vector3 displacement = newPosition - player.transform.position;
            displacement.y = -1f;
            charControl.Move(displacement);

            if (Vector3.Distance(player.transform.position, _Waypoint3.transform.position) < 2.5f)
                break;

            yield return null;
        }

        animator.SetBool("isWalking", false);
        animator.SetFloat("inputX", Mathf.Round(0));
        animator.SetFloat("inputY", Mathf.Round(0));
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
        player.GetComponent<PlayerMovement>().CanControl(true);

        _Finished = true;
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
