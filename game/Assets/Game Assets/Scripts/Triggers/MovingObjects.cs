using DG.Tweening;
using UnityEngine;

public class MovingObjects : MonoBehaviour
{
    [SerializeField] Transform _TargetTransform;
    [SerializeField] float _MoveDuration = 2f;
    [SerializeField] float _RotationDuration = 2f;
    [SerializeField] MoveType _MoveType;

    public void Activate()
    {
        if (_MoveType == MoveType.Move)
            transform.DOMove(_TargetTransform.position, _MoveDuration);
        else if (_MoveType == MoveType.Rotate)
            transform.DORotate(_TargetTransform.rotation.eulerAngles, _RotationDuration);

    }
}

public enum MoveType
{
    Move,
    Rotate
}