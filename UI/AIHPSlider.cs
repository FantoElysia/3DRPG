using UnityEngine;
using UnityEngine.UI;

public class AIHPSlider : MonoBehaviour
{
    private Transform mainCamera;
    public Slider slider;
    private Vector3 originScale;
    private CanvasGroup cg;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main.transform;
        slider = GetComponentInChildren<Slider>();
        if (slider==null)
        {
            Debug.LogWarning("sliderΪNull");
        }
        originScale = Vector3.one * 0.01f;
        //slider.gameObject.SetActive(false);
        cg = GetComponent<CanvasGroup>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(mainCamera);
        AdjustSizeAndTransparency();
    }

    private void AdjustSizeAndTransparency()
    {
        if (!gameObject.activeSelf)
        {
            return;
        }
        float disWithCamera = Vector3.Distance(transform.position, mainCamera.position);

        float t = Mathf.InverseLerp(5, 20, disWithCamera);
        float scaleMultiplier = Mathf.Lerp(1f, 0.7f, t);
        transform.localScale = originScale * scaleMultiplier;
        cg.alpha = Mathf.Lerp(1f, 0.3f, t);

    }

    public void ChangeHPValue(float value)
    {
        slider.value = value;
    }

}
