using DG.Tweening;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EndCutscene : MonoBehaviour
{
    bool _Active = false;
    bool _CanPlaceBlock = false;

    [Header("Scene Switch")]
    [SerializeField] private SceneSwitch sceneSwitch;

    [Header("Black Screen")]
    [SerializeField] float _FadeDuration = 1f;
    [SerializeField] Image _BlackScreen;

    [Header("Cinemachine")]
    [SerializeField] CinemachineCamera _CinemachineCamera1;
    [SerializeField] CinemachineCamera _CinemachineCamera2;
    [SerializeField] float _ShakeDuration = 7;
    [SerializeField] float _ColourDuration = 10;
    [SerializeField] float _DollyDuration = 30;

    [Header("Waypoints")]
    [SerializeField] float _WalkSpeed = 5f;
    [SerializeField] GameObject _Waypoint0;
    [SerializeField] GameObject _Waypoint1;

    [Header("Extra")]
    [SerializeField] GameObject _Block;
    [SerializeField] GameObject _Stars;
    [SerializeField] GameObject _Place;
    [SerializeField] GameObject _AspireTitle;
    [SerializeField] GameObject _HiddenNPC;

    [Header("Audio")]
    [SerializeField] AK.Wwise.Event _ShakeEvent;
    [SerializeField] AK.Wwise.Event _BlockEvent;
    [SerializeField] AK.Wwise.Event _BlockFadeEvent;

    [SerializeField] AK.Wwise.Event _StartMusicEvent;
    [SerializeField] AK.Wwise.Event _TransitionMusicEvent;
 


    IEnumerator _EndCoroutine;

    public void Activate()
    {
        if (!_Active)
        {
            _Active = true;
            _EndCoroutine = PlayCutscene();
            StartCoroutine(_EndCoroutine);
        }
    }

    private IEnumerator PlayCutscene()
    {
        GameManager.Instance.CanPause = false;
        GameManager.Instance.Ending = true;
        GameObject player = GameManager.Instance.Player;
        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        CharacterController charControl = player.GetComponent<CharacterController>();
        Animator animator = playerMovement.Animator;
        player.GetComponent<PlayerMovement>().CanControl(false);
        CinemachineBasicMultiChannelPerlin noise = _CinemachineCamera1.GetComponent<CinemachineBasicMultiChannelPerlin>();
        CinemachineSplineDolly dolly = _CinemachineCamera2.GetComponent<CinemachineSplineDolly>();
        Renderer blockRenderer = _Block.GetComponent<Renderer>();
        blockRenderer.material.color = Color.black;


        //Fade to black
        _BlackScreen.CrossFadeAlpha(1f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration + 0.5f);

        //Swap to camera
        _CinemachineCamera1.gameObject.SetActive(true);
        Camera.main.backgroundColor = Color.black;
        _HiddenNPC.SetActive(true);
        _Stars.SetActive(true);
        Shader.SetGlobalInteger("_Window_Active", 0);

        //Teleport player to start waypoint
        playerMovement.Teleport(_Waypoint0.transform.position);
        playerMovement.CanMove(false);
        playerMovement.CanControl(false);

        //Unfade
        _BlackScreen.CrossFadeAlpha(0f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration + 0.5f);

        ///////////////////////////
        //Walk to pedastal
        yield return StartCoroutine(ManualWalk(animator, charControl, player.transform, _Waypoint1.transform.position));

        yield return new WaitForSeconds(0.5f);

        _Place.SetActive(true);
        _CanPlaceBlock = true;
        StopAllCoroutines();

        yield return new WaitForSeconds(0.5f);

        playerMovement.ManualJump();
        yield return new WaitForSeconds(0.25f);
        animator.SetFloat("brickPlaceX", 0);
        animator.SetTrigger("Placing");
        player.transform.Find("Player Sprites").Find("Block Sprite").GetComponent<SpriteRenderer>().enabled = false;
        _Block.SetActive(true);
        _BlockEvent.Post(_Block);
        yield return new WaitForSeconds(2.5f);

        //Shake camera
        float colorValue = 0f;
        
        float amplitude = 0f;
        noise.AmplitudeGain = 0f;
        Sequence seq = DOTween.Sequence();
        _ShakeEvent.Post(gameObject);
        seq.SetEase(Ease.InOutSine).OnUpdate(() => noise.AmplitudeGain = amplitude);
        seq.Append(DOTween.To(() => amplitude, x => amplitude = x, 1f, _ShakeDuration / 2f));
        seq.Append(DOTween.To(() => amplitude, x => amplitude = x, 0f, _ShakeDuration / 2f));

        yield return new WaitForSeconds(_ShakeDuration + 2.5f);
       
        _StartMusicEvent.Post(gameObject);
        _BlockFadeEvent.Post(gameObject);

        DOTween.To(() => colorValue, x => colorValue = x, 1f, _ColourDuration * 2f).SetEase(Ease.InOutSine).OnUpdate(() =>
        {
            blockRenderer.material.color = new Color(colorValue, colorValue, colorValue);
            blockRenderer.material.SetColor("_EmissionColor", new Color(colorValue, colorValue, colorValue) * 0.9f);
        });
        yield return new WaitForSeconds(_ColourDuration + 2f);

        Camera.main.DOColor(new Color(1, 0.79f, 0.85f), _ColourDuration);   //Color(1, 0.79f, 0.85f)

        _TransitionMusicEvent.Post(gameObject);

        yield return new WaitForSeconds(_ColourDuration + 5f);

        //Fade to black
        _BlackScreen.CrossFadeAlpha(1f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration + 0.5f);

        _CinemachineCamera1.gameObject.SetActive(false);
        _CinemachineCamera2.gameObject.SetActive(true);
        _AspireTitle.SetActive(true);
        Shader.SetGlobalInteger("_Tower_Active_Color", 1);
        Shader.SetGlobalVector("_Tower_Color", new Vector4(1f, 1f, 1f, 1f));
        Shader.SetGlobalInteger("_Window_Active", 0);
        _Stars.SetActive(false);
        GameManager.Instance.ResetShadowOcean();

        //Unfade
        _BlackScreen.CrossFadeAlpha(0f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration + 0.5f);

        float cameraPosition = 0f;
        dolly.CameraPosition = 0f;
        Tweener tweener = DOTween.To(() => cameraPosition, z => cameraPosition = z, 1f, _DollyDuration).SetEase(Ease.InOutSine).OnUpdate(() => dolly.CameraPosition = cameraPosition);
        yield return new WaitForSeconds(_DollyDuration);

        _BlackScreen.CrossFadeAlpha(1f, _FadeDuration, true);
        yield return new WaitForSeconds(5f);
        sceneSwitch.LoadScene("Ending Scene");
    }

    IEnumerator ManualWalk(Animator _animator, CharacterController _char, Transform _playerTransform, Vector3 _target)
    {
        _animator.SetBool("isWalking", true);
        _animator.SetFloat("inputX", Mathf.Round(-1));
        _animator.SetFloat("inputY", Mathf.Round(0));

        float currentWalkSpeed = 0f;
        while (true)
        {
            if (currentWalkSpeed <= _WalkSpeed)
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

        _animator.SetBool("isWalking", false);
        _animator.SetFloat("inputX", Mathf.Round(0));
        _animator.SetFloat("inputY", Mathf.Round(0));
    }

    private void Start()
    {
        _BlackScreen.gameObject.SetActive(true);
        _BlackScreen.CrossFadeAlpha(0f, 0f, true);

        GameObject player = GameManager.Instance.Player;
        PlayerInput playerInput = player.GetComponent<PlayerInput>();
        playerInput.actions["PlaceBlock"].started += PlaceFinalBlock;
    }

    private void OnDestroy()
    {
        Shader.SetGlobalInteger("_Tower_Active_Color", 0);
    }

    public void PlaceFinalBlock(InputAction.CallbackContext context)
    {
        if (context.started && _CanPlaceBlock)
        {
            _Place.SetActive(false);
            StartCoroutine(_EndCoroutine);
        }
    }
}