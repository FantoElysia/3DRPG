using UnityEngine;

public class GhostShadow : MonoBehaviour
{
    private Material material;//存储幻影的材质
    private float duration = 0.3f;
    private float elapsedTime;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;

    /// <summary>
    /// 初始化幻影残影
    /// </summary>
    /// <param name="material">残影使用的材质</param>
    /// <param name="mesh">残影的网格</param>
    public void Initialize(Material material,Mesh mesh)
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        meshFilter.mesh = mesh;
        //复制一份要使用的材质，避免影响使用同一材质的其他物体
        Material ghostInstanceMaterial = new Material(material);
        meshRenderer.material = ghostInstanceMaterial;
        this.material = ghostInstanceMaterial;

    }

    // Update is called once per frame
    void Update()
    {

        if (material ==null)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        if (elapsedTime<=duration)
        {
            float alpha = Mathf.Lerp(0.3f, 0, elapsedTime / duration);
            if (material.HasProperty("_Color"))
            {
                //print(elapsedTime);
                Color color = material.color;
                color.a = alpha;
                material.color = color;

            }
        }
        else
        {
            Destroy(material);
            Destroy(gameObject);
        }

    }
}
