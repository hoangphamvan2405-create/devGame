using UnityEngine;
using DG.Tweening;
using System.Globalization;
using System.Collections.Generic;


public class PipeMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float moveDistance = 10f;

    private void Start()
    {
        transform.DOMoveX(-moveDistance, moveSpeed).SetEase(Ease.Linear).OnComplete(() => Destroy(gameObject));
    }
}

