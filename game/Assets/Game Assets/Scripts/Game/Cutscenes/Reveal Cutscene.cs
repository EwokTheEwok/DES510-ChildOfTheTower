using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RevealCutscene : MonoBehaviour
{
    bool _Active = false;
    bool _Finished = false;

    [Header("Black Screen")]
    [SerializeField] float _FadeDuration = 1f;
    [SerializeField] Image _BlackScreen;

    [Header("Cinemachine")]
    [SerializeField] CinemachineCamera _CinemachineCamera;
    [SerializeField] float _DollyDuration = 5f;
    [SerializeField] float _ShakeDuration = 2f;

    [Header("Audio Events")]
    [SerializeField] AK.Wwise.Event _ShakeEvent;
    [SerializeField] AK.Wwise.Event _ShadowEvent;

    IEnumerator _RevealCoroutine;

    public void Activate()
    {
        if (!_Active)
        {
            _Active = true;
            _RevealCoroutine = PlayCutscene();
            StartCoroutine(_RevealCoroutine);
        }
    }

    void OnPause(bool paused)
    {
        
        if (_Active && !_Finished)
        {
            if (paused)
            {
                DOTween.PauseAll();
                StopCoroutine(_RevealCoroutine);
            }
            else
            {
                DOTween.PlayAll();
                StartCoroutine(_RevealCoroutine);
            }
        }
    }

    private IEnumerator PlayCutscene()
    {
        GameObject player = GameManager.Instance.Player;
        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        CharacterController charControl = player.GetComponent<CharacterController>();
        Animator animator = playerMovement.Animator;
        CinemachineSplineDolly dolly = _CinemachineCamera.GetComponent<CinemachineSplineDolly>();
        CinemachineBasicMultiChannelPerlin noise = _CinemachineCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();

        //Prevent player control
        playerMovement.CanMove(false);
        playerMovement.CanControl(false);

        //Fade to black
        _BlackScreen.CrossFadeAlpha(1f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration + 0.5f);

        //Swap to camera
        _CinemachineCamera.gameObject.SetActive(true);

        //Unfade
        _BlackScreen.CrossFadeAlpha(0f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration + 1.5f);

        //Move camera
        float cameraPosition = 0f;
        dolly.CameraPosition = 0f;
        _ShadowEvent.Post(gameObject);
        Tweener tweener = DOTween.To(() => cameraPosition, z => cameraPosition = z, 1f, _DollyDuration).SetEase(Ease.InOutSine).OnUpdate(() => dolly.CameraPosition = cameraPosition);
        yield return new WaitForSeconds(1f);

        //Shake camera
        float amplitude = 0f;
        noise.AmplitudeGain = 0f;
        Sequence seq = DOTween.Sequence();
        _ShakeEvent.Post(gameObject);
        seq.SetEase(Ease.InOutSine).OnUpdate(() => noise.AmplitudeGain = amplitude);
        seq.Append(DOTween.To(() => amplitude, x => amplitude = x, 1f, _ShakeDuration / 2f));
        seq.Append(DOTween.To(() => amplitude, x => amplitude = x, 0f, _ShakeDuration / 2f));

        yield return new WaitForSeconds(_DollyDuration + 1f);

        //Fade to black
        _BlackScreen.CrossFadeAlpha(1f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration + 0.5f);

        //Turn off camera
        _CinemachineCamera.gameObject.SetActive(false);

        //Allow player control
        playerMovement.CanMove(true);
        playerMovement.CanControl(true);

        //Unfade
        _BlackScreen.CrossFadeAlpha(0f, _FadeDuration, true);
        yield return new WaitForSeconds(_FadeDuration);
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
