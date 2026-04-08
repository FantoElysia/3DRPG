using UnityEngine;

public class StoneStatue : MonoBehaviour
{



    private void Awake()
    {
        GetComponentInChildren<Animator>().speed = 0;
    }   
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
