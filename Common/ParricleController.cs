using UnityEngine;

public class ParricleController : MonoBehaviour
{

    private ParticleSystem ps;


    private void Awake()
    {
        //print("Ω¯»ÎAwake");
        ps = GetComponent<ParticleSystem>();
        
        gameObject.SetActive(true);
    }


    public void PlayParticle()
    {
        if (ps!=null&&!ps.isPlaying)
        {
            ps.Play();
        }
        //ps.Play();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        //print("Destroy");
    }
}
