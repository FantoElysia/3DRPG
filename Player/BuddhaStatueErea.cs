using DG.Tweening;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class BuddhaStatueErea : MonoBehaviour
{
    private BuddhaStatue bs;
    private PlayerController pc;
    private LineRenderer lr;
    private ParticleSystem ps;
    private float drawPointTime = 0.003f;
    //private float drawTimer = 0;
    private float drawLineCD = 10;
    private float drawLineTimer = 0;
    public Transform targetTrans;

    //private int maxPointCount = 10;
    private float radius=0.1f;//螺旋线半径
    private int circleNum=4;//圈数
    private int segments=30;//线段数量
    private float lineLength=5;//长度
    private float lengthMoveSpeed;//长度增长速度
    private float angleMoveSpeed;//角度增长速度

    private bool isDrawing;
    private Coroutine runDrawCoroutine;
    private Gradient sprialGradient;//螺旋线渐变颜色

    private void Awake()
    {
        bs = GetComponentInParent<BuddhaStatue>();
        //lr = GetComponent<LineRenderer>();
        lr = transform.GetChild(0).GetComponent<LineRenderer>();
        ps = lr.GetComponentInChildren<ParticleSystem>();
        //lr.positionCount = 2;
        lr.startWidth = 0.2f;
        lr.endWidth = 0.1f;
        circleNum = 4;
        lineLength = 5;
        segments = 30;
        radius = 0.1f;
        lengthMoveSpeed = lineLength / segments;
        angleMoveSpeed = (2 * Mathf.PI * circleNum) / segments;
        sprialGradient = new Gradient();

    } 

    void Update()
    {
        if (bs.unLocked)
        {
            enabled = false;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (bs.unLocked||isDrawing||runDrawCoroutine!=null) return;
        pc = other.GetComponent<PlayerController>();
        if (pc!=null)
        {
            //StartCoroutine(DrawPathPreparation());
            //if (isDrawing)
            //{
            //    return;
            //}
            runDrawCoroutine = StartCoroutine(DrawPath());
        }
    }

    IEnumerator DrawPathPreparation()
    {
        if (runDrawCoroutine!=null)
        {
            StopCoroutine(runDrawCoroutine);
            
            runDrawCoroutine = null;
            ResetLineRenderer();
        }
        runDrawCoroutine = StartCoroutine(DrawPath());
        yield return runDrawCoroutine;
    }

    IEnumerator DrawPath()
    {
        if (isDrawing)
        {
            yield break;
        }
        isDrawing = true;
        ps.Play();
        radius = Random.Range(0.1f, 0.3f);
        lr.transform.position = pc.transform.position;
        lr.enabled = true;
        lr.useWorldSpace = true;
        lr.startColor = lr.endColor = new Color(1, 1, 0, 0.35f);
        Quaternion rotation = Quaternion.LookRotation((bs.transform.position - lr.transform.position).normalized);
        lr.transform.rotation = rotation;
        Vector3[] points = new Vector3[segments];
        //lr.positionCount = segments;
        float tempRadius = 0;
        for (int i = 0; i < segments; i++)
        {
            if (!isDrawing) yield break;

            tempRadius = radius * CalculateRadiusProportion(i, segments);

            float x = tempRadius * Mathf.Cos(i * angleMoveSpeed);
            float y = tempRadius * Mathf.Sin(i * angleMoveSpeed);
            float z = i * lengthMoveSpeed;

            Vector3 nextPoint1 = new Vector3(x, y, z);
            //Vector3 nextWorldPoint1 = lr.transform.position + rotation * nextPoint1,
            //    nextWorldPoint2 = lr.transform.position + rotation * nextPoint2;
  
            points[i] = lr.transform.position + rotation * nextPoint1;
            lr.positionCount = Mathf.Max(2, (i + 1));
            lr.SetPositions(points);
            yield return new WaitForSeconds(drawPointTime);
        }
        //lr.positionCount = points.Length;
        ////lr.colorGradient = GenerateGradient(pointColors);
        //lr.SetPositions(points);

        //for (int i = 0; i < segments; i++)
        //{
        //    lr.positionCount = (i + 1) * 2;
        //    yield return new WaitForSeconds(0.005f);
        //}

        //for (int i = 0; i < segments; i++)
        //{
        //    pointColors[i].a = 0.5f;
        //    pointColors[segments + i].a = 0.5f;
        //    //UpdateGradient(pointColors);
        //    //lr.colorGradient = GenerateGradient(pointColors);
        //    yield return new WaitForSeconds(drawPointTime);
        //}

        DOTween.To(() => lr.startColor, toColor => lr.startColor = toColor, new Color(1, 1, 0, 0), 1f);
        DOTween.To(() => lr.endColor, toColor => lr.endColor = toColor, new Color(1, 1, 0, 0), 3.5f)
            .OnComplete(()=> 
            {
                ResetLineRenderer();
                lr.transform.position = bs.transform.position;
                lr.transform.rotation = bs.transform.rotation;
                isDrawing = false;
                runDrawCoroutine = null;
            });
        //yield return new WaitForSeconds(4);
        //isDrawing = false;
        //runDrawCoroutine = null;
    }

    private Gradient GenerateGradient(Color[] colors)
    {
        //Gradient gd = new Gradient();
        GradientColorKey[] colorKeys = new GradientColorKey[4];
        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[4];
        for (int i = 0; i < 4; i ++)
        {
            float time = i / 3f; // 0, 0.33, 0.66, 1
            int sampleIndex = Mathf.FloorToInt(time * (colors.Length - 1));
            colorKeys[i] = new GradientColorKey(colors[sampleIndex], time);
            alphaKeys[i] = new GradientAlphaKey(colors[sampleIndex].a, time);
        }
        sprialGradient.SetKeys(colorKeys, alphaKeys);
        return sprialGradient;
    }

    private void UpdateGradient(Color[] colors)
    {
        GradientAlphaKey[] alphaKeys1 = sprialGradient.alphaKeys;
        int proportion = Mathf.FloorToInt(colors.Length /2/alphaKeys1.Length);
        for (int i = 0; i < alphaKeys1.Length; i++)
        {
            alphaKeys1[i] = new GradientAlphaKey(colors[i * proportion].a, i / (alphaKeys1.Length-1));
        }
        sprialGradient.SetKeys(sprialGradient.colorKeys, alphaKeys1);
    }
    /// <summary>
    /// 计算螺旋线顶点的半径比例
    /// </summary>
    /// <param name="currentIndex">需要绘制的顶点索引</param>
    /// <param name="totalPointCount">总顶点数</param>
    /// <returns></returns>
    private float CalculateRadiusProportion(int currentIndex,int totalPointCount)
    {
        if (currentIndex <= segments / 3)
        {
            return 1;
        }
        else if (currentIndex <= segments * 2 / 3)
        {
            return 0.7f;
        }
        else
        {
            return 0.4f;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        drawLineTimer += Time.deltaTime;
        if (bs.unLocked || drawLineTimer < drawLineCD)
        {
            return;
        }
        
        if (!isDrawing && drawLineTimer>=drawLineCD)
        {
            //StartCoroutine(DrawPathPreparation());
            StartCoroutine(DrawPath());
            drawLineTimer = 0;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (bs.unLocked)
        {
            return;
        }
        //if (pc!=null&&other.GetComponent<PlayerController>()==pc)
        //{
        //    isDrawing = false;
        //    //if (runDrawCoroutine!=null)
        //    //{
        //    //    StopCoroutine(runDrawCoroutine);
        //    //    runDrawCoroutine = null;
        //    //    ResetLineRenderer();
        //    //}
        //    lr.transform.position = bs.transform.position;
        //    pc = null;
        //}
    }
    /// <summary>
    /// 重置LineRenderer
    /// </summary>
    private void ResetLineRenderer()
    {
        //lr.transform.position = bs.transform.position;
        //isDrawing = false;
        lr.positionCount = 0;
        lr.positionCount = 1;
        lr.SetPosition(0, lr.transform.position);
        lr.enabled = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //radius = 10;
    }


}
