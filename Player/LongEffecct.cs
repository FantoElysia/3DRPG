using DG.Tweening;
using UnityEngine;

public class LongEffecct : MonoBehaviour
{
    public GameObject model;
    public GameObject effect;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 10);
    }

    public void MoveToTarget(Vector3 targetPos)
    {
        DOVirtual.DelayedCall(2.167f, () => 
        {
            transform.DOMove(targetPos, 0.2f)
            .OnComplete(() => 
            {
                ShowEffect();
            });
        });
    }

    private void ShowEffect()
    {
        model.SetActive(false);
        effect.SetActive(true);
    }

}
