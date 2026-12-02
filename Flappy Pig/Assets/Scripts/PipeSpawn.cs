using UnityEngine;
using DG.Tweening;

public class PipeSpawn : MonoBehaviour
{
    [SerializeField] private GameObject pipe;
    [SerializeField] private float timeSpawn = 2f;
    [SerializeField] private float maxHeight = 5f;
    [SerializeField] private float minHeight = -5f;

    private void Start()
    {
        DOTween.Sequence().AppendCallback(Spawn).AppendInterval(timeSpawn).SetLoops(-1);
    }

    private void Spawn()
    {
        float rdY = Random.Range(minHeight, maxHeight);
        Vector3 spawnPos = new Vector3(transform.position.x, rdY, transform.position.z);
        Instantiate(pipe, spawnPos, Quaternion.identity);
    }


}
