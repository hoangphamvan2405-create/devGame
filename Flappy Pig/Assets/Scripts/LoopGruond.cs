using System.Numerics;
using DG.Tweening;
using UnityEngine;

public class LoopGruond : MonoBehaviour
{
    [SerializeField] private float Speed = 6f;
    [SerializeField] private float MaxGrounds = 10f;

    private void Start()
    {
        Tween speedTween = transform.DOMoveX(-MaxGrounds, 36.5f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
        speedTween.timeScale = Speed;
    }

}
