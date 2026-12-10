using DG.Tweening;
using System.Collections;
using Unity.Cinemachine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerCamera : MonoBehaviour
{
    public enum RotationMode
    {
        Block,
        Tower
    }
    RotationMode _RotationMode = RotationMode.Tower;
    //Public
    [SerializeField] float _CamRotationDuration = 0.5f;    //Smoothing
    [SerializeField] float _AutoRotationDuration = 0.5f;
    int _RotationSidesOcta = 8;
    int _RotationSidesCube = 4;
    public Ease _Ease = Ease.InOutSine;          //Interpolation

    //Private
    CinemachineCamera _CCamera;
    bool _IsCameraRotating = false;
    float _RotationDegreesOcta = 0f;
    float _RotationDegreesCube = 0f;
    float _TweenRotation = 0f;
    //float _CurrentEndRotation = 0f;
    float _CameraMoveDir;

    float _BlockRotationY = 0f;

    Vector3 _TowerPivotPosition;
    Transform _PlayerTowerTarget;
    Transform _PlayerBlockTarget;

    bool _InsideTower = false;
    bool _BlockTargetActive = false;
    bool _RotateOutside = false;
    GameObject _Player = null;

    Tweener _Tween;
    CinemachineBasicMultiChannelPerlin _Noise;

    void Start()
    {
        _Player = transform.parent.gameObject;

        _TweenRotation = transform.eulerAngles.y;
        _CCamera = GetComponent<CinemachineCamera>();
        if (_RotationSidesOcta != 0)
            _RotationDegreesOcta = 360f / _RotationSidesOcta;
        else
            _RotationDegreesOcta = 360f / 8f;

        if (_RotationSidesCube != 0)
            _RotationDegreesCube = 360f / _RotationSidesCube;
        else
            _RotationDegreesCube = 360f / 4f;

        _PlayerTowerTarget = new GameObject("Player Tower Target").transform;
        _PlayerBlockTarget = new GameObject("Player Block Target").transform;

        _TowerPivotPosition = GameManager.Instance.TowerPivot;
        _PlayerTowerTarget.position = _TowerPivotPosition;
        _PlayerBlockTarget.position = _TowerPivotPosition;
    }

    void Update()
    {
        if (_CCamera.enabled)
        {
            if (_InsideTower)
            {
                Vector3 newPosition = _PlayerTowerTarget.position;
                newPosition.y = transform.parent.position.y;
                _PlayerTowerTarget.position = newPosition;
            }

            if (!_IsCameraRotating)
            {   
                if (_RotateOutside)
                {
                    TweenCameraTarget();
                }
                else if (_CameraMoveDir != 0f)
                {
                    if (_RotationMode == RotationMode.Tower)
                        TweenCamera(_CameraMoveDir * _RotationDegreesOcta);
                    else
                        TweenCamera(_CameraMoveDir * _RotationDegreesCube);
                }
            }
        }
    }

    public void SetPlayerBlockPosition(Vector3 _playerPposition, Vector3 _blockPosition, bool _farFromBlock)
    {
        if (_farFromBlock)
        {
            if (_InsideTower)
                _PlayerBlockTarget.position = _PlayerTowerTarget.position;
            else
                _PlayerBlockTarget.position = _Player.transform.position;
        }
        else
        {
            if (_InsideTower)
                _PlayerBlockTarget.position = Vector3.Lerp(_PlayerTowerTarget.position, _blockPosition, 0.5f);
            else
                _PlayerBlockTarget.position = Vector3.Lerp(_playerPposition, _blockPosition, 0.5f);
        }
    }

    public void SetBlockMode(bool _active)
    {
        _BlockTargetActive = _active;
        if (_BlockTargetActive)
        {
            _CCamera.Target.TrackingTarget = _PlayerBlockTarget;
        }
        else
        {
            if (_InsideTower)
                _CCamera.Target.TrackingTarget = _PlayerTowerTarget;
            else
                _CCamera.Target.TrackingTarget = _Player.transform;
        }
    }

    public void SetInsideMode(bool _inside)
    {
        _InsideTower = _inside;
        if (_InsideTower)
        {
            if (_BlockTargetActive)
                _CCamera.Target.TrackingTarget = _PlayerBlockTarget;
            else
                _CCamera.Target.TrackingTarget = _PlayerTowerTarget;
        }
        else
        {
            if (_BlockTargetActive)
                _CCamera.Target.TrackingTarget = _PlayerBlockTarget;
            else
                _CCamera.Target.TrackingTarget = _Player.transform;
        }
    }

    public void ResetTarget()
    {
        SetInsideMode(_InsideTower);
    }

    public void SetCubeMode(float _blockRotationY)
    {
        _Tween.Kill();
        _RotateOutside = false;
        _IsCameraRotating = false;

        _RotationMode = RotationMode.Block;
        _BlockRotationY = _blockRotationY;

        TweenNearest();
    }

    public void SetOctaMode()
    {
        _RotationMode = RotationMode.Tower;
    }

    void TweenNearest()
    {
        //Debug.Log("Nearest");
        _IsCameraRotating = true;
        _TweenRotation = _CCamera.transform.eulerAngles.y;
        float differenceAngle = _TweenRotation - _BlockRotationY;
        float roundedDifferenceAngle = Mathf.Round((differenceAngle / 90f) + 0.01f) * 90f;
        float nearestAngle = _BlockRotationY + roundedDifferenceAngle;
        float endRotation = _TweenRotation + Mathf.DeltaAngle(_TweenRotation, nearestAngle);
        _Tween = DOTween.To(
            () => _TweenRotation,
            lambaRotation => {
                _TweenRotation = lambaRotation;
                _CCamera.transform.eulerAngles = new Vector3(_CCamera.transform.eulerAngles.x, _TweenRotation, _CCamera.transform.eulerAngles.z);
            },
            endRotation,
            _CamRotationDuration).SetEase(_Ease).OnComplete(() => _IsCameraRotating = false);
    }

    void TweenCamera(float degrees)
    {
        //Debug.Log("Tween");
        _IsCameraRotating = true;
        _TweenRotation = _CCamera.transform.eulerAngles.y;
        float endRotation = _TweenRotation + degrees;
        _Tween = DOTween.To(
            () => _TweenRotation,
            lambaRotation => { _TweenRotation = lambaRotation;
                               _CCamera.transform.eulerAngles = new Vector3(_CCamera.transform.eulerAngles.x, _TweenRotation, _CCamera.transform.eulerAngles.z);
            },
            endRotation,
            _CamRotationDuration).SetEase(_Ease).OnComplete(() => _IsCameraRotating = false);
    }

    public void RotateOutside()
    {
        if (!_RotateOutside && _RotationMode == RotationMode.Tower)
            _RotateOutside = true;
    }
    
    public void TweenCameraTarget()
    {
        //Debug.Log("Target");
        _IsCameraRotating = true;

        Vector3 directionA = _Player.transform.position - GameManager.Instance.TowerPivot;
        float playerTowerRotation = Mathf.Atan2(directionA.x, directionA.z) * Mathf.Rad2Deg + 180f;
        _TweenRotation = _CCamera.transform.eulerAngles.y;
        float deltaAngle = Mathf.DeltaAngle(_TweenRotation, playerTowerRotation);
        float endRotation = _TweenRotation + deltaAngle;
        float deltaSegmentCount = Mathf.Abs(Mathf.Round(deltaAngle / 45f));

        if (_RotationMode == RotationMode.Block)
            endRotation = Mathf.Round(endRotation / 90f) * 90f;
        else if (_RotationMode == RotationMode.Tower)
            endRotation = Mathf.Round(endRotation / 45f) * 45f;

        _Tween = DOTween.To(
            () => _TweenRotation,
            lambaRotation => {
                _TweenRotation = lambaRotation;
                _CCamera.transform.eulerAngles = new Vector3(_CCamera.transform.eulerAngles.x, _TweenRotation, _CCamera.transform.eulerAngles.z);
            },
            endRotation,
            _AutoRotationDuration * deltaSegmentCount).SetEase(_Ease).OnComplete(() => { _IsCameraRotating = false; _RotateOutside = false; });
    }
    

    public void OnCameraMove(InputAction.CallbackContext context)
    {
        _CameraMoveDir = context.ReadValue<float>();
    }

    public void ShakeCamera()
    {
        _Noise = GetComponent<CinemachineBasicMultiChannelPerlin>();

        float amplitude = 0f;
        _Noise.AmplitudeGain = 0f;
        Sequence seq = DOTween.Sequence();
        seq.SetEase(Ease.InOutSine).OnUpdate(() => _Noise.AmplitudeGain = amplitude);
        seq.Append(DOTween.To(() => amplitude, x => amplitude = x, 1f, 1f));
        seq.Append(DOTween.To(() => amplitude, x => amplitude = x, 0f, 1f));
    }
}
