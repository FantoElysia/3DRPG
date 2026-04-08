using UnityEngine;

public class ViewCtrl : MonoBehaviour
{
    private AIController aiCtrl;
    private Vector3 colliderPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        aiCtrl = GetComponentInParent<AIController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance.currentGameState==GAMESTATE.PAUSE)
        {
            return;
        }
        if (other.CompareTag("Player")&&aiCtrl.currentState<AISTATE.CHASE)
        {
            colliderPos = new Vector3(other.transform.position.x, aiCtrl.transform.position.y, other.transform.position.z);
            aiCtrl.CatchLockTarget(other.GetComponent<BaseCtrl>());
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (GameManager.Instance.currentGameState == GAMESTATE.PAUSE|| aiCtrl.GetLockTarget() != null)
        {
            return;
        }
        if (other.CompareTag("Player")
            && aiCtrl.GetLockTarget() == null
            && Vector3.Dot(aiCtrl.transform.forward, (colliderPos - aiCtrl.transform.position).normalized) > 0)
        {
            aiCtrl.CatchLockTarget(other.GetComponent<BaseCtrl>());
        }
    }

    private void OnTriggerExit(Collider other)
    {

    }

}
