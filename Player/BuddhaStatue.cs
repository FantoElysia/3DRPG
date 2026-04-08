using UnityEngine;
using UnityEngine.UI;

public class BuddhaStatue : MonoBehaviour
{
    public Transform sitTrans;
    public GameObject lightGo;
    public ParticleSystem lightPS;
    private BaseCtrl bc;
    public int ID;
    public bool interactive;
    public bool unLocked;
    private GameObject emp_Minimap;
    private Button btnInMinimap;


    private void Awake()
    {
        emp_Minimap = transform.Find("Emp_Minimap").gameObject;
        btnInMinimap = emp_Minimap.transform.Find("Canvas/Button").GetComponent<Button>();
        btnInMinimap.onClick.AddListener(MinimapButtonListener);
        btnInMinimap.interactable = false;
        emp_Minimap.SetActive(false);
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //unLocked = false;
        
        unLocked = GameManager.Instance.GetBuddhaStatueState(ID);
        lightPS.gameObject.SetActive(!unLocked);
        lightGo.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMinimapButton();
        if (bc == null)
        {
            return;
        }
        if (bc.Judge(BEHAVIOUR.MOVETOMEDITATE))
        {
            Vector3 bcBasePos = transform.position;
            bcBasePos.y = bc.transform.position.y;
            bc.transform.rotation = Quaternion.Lerp(bc.transform.rotation,
                Quaternion.LookRotation((bcBasePos - bc.transform.position)), 10 * Time.deltaTime);
            if (Vector3.Distance(sitTrans.position, bc.transform.position) <= 0f)
            {
                Invoke("EndOfMeditate", 5f);
            }
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        bc = other.GetComponent<BaseCtrl>();
        bc.SetNearestBuddhaStatue(this);
    }

    private void OnTriggerStay(Collider other)
    {
        if (bc==null)
        {
            return;
        }
        if (other.CompareTag("Player") && bc.CanMeditate())
        {
            bc.ToMeditatePos(sitTrans);

        }
    }

    private void OnTriggerExit(Collider other)
    {
        bc.SetNearestBuddhaStatue(null);
        bc = null;
    }

    private void EndOfMeditate()
    {
        lightPS.Stop();
        lightGo.SetActive(true);
        unLocked = true;
        GameManager.Instance.SetBuddhaStatueState(ID, true);
        GameManager.Instance.SaveGame();
    }

    private void UpdateMinimapButton()
    {
        emp_Minimap.SetActive(UIManager.Instance.GetMapState());
        btnInMinimap.interactable = UIManager.Instance.GetMapState()&&unLocked;
        //if (!UIManager.Instance.GetMapState()||!unLocked)
        //{
        //    btnInMinimap.interactable = false;
        //}
    }

    private void MinimapButtonListener()
    {
        UIManager.Instance.ShowOrHideConveyPanel(ID);
    }

    public void ButtonTest()
    {
        print("ButtonClick");
    }

}
