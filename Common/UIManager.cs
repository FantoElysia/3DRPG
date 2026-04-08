using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.VisualScripting;
//using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    private Slider hpSlider;//玩家血条
    private Slider mpSlider;//玩家精力（法力）条
    private Slider epSlider;//玩家体力条
    private Image cpImage;//蓄力条填充图片
    private Image gpImage;//葫芦条填充图片

    private Slider bossHPSlider;//BOSS血条
    private Text bossNameText;//BOSS名字文本
    private Text tex_Conversition;

    private GameObject faHaiSkillsGo;//法海技能区域块
    private GameObject foxSkillGo;//狐妖技能区域块
    private Image[] faHaiSKImages;//法海的每个技能图标
    private Image[] foxSKImages;//狐妖的每个技能图标
    public Sprite[] tipsImages;//提示面板UI图片
    private GameObject tipsGo;//显示提示面板父物体
    private Image img_Tip;//提示面板图像组件
    private bool isShowTipPanel;//是否已经显示提示面板
    private bool canClickOnTipPanel;//是否可以点击提示面板
    public int showTipsCount;//提示面板数量
    private Queue<int> needShowTipIndexs = new Queue<int>();//需要进行显示的提示面板索引
    private GameObject bagPanelGo;//背包面板
    private GameObject selectItemPanel;//选择背包物品后的操作面板
    public GameObject bagItemPrefab;//背包中物品格预制体
    private Transform itemEreaInBag;//背包物品的放置区域
    private int lastSelectItemIDBag;//上一次选择的物品ID
    private int selectItemIDInBag;//此次选择的物品ID
    private GameObject emp_KillBossPanel;//BOSS被击杀显示面板
    private int loadBagItemsCount;//打开背包加载的物品数量（每次打开背包更新）
    private GameObject tittleGo;//标题UI
    private CanvasGroup cg;//标题UI的CanvasGroup
    private GameObject img_Tittle;
    private Image img_Mask;//遮罩面板
    private GameObject emp_MiniMap;//地图物体
    private GameObject emp_ConveyTipPanel;
    private bool cursorLocked;//鼠标锁定状态
    private bool mapOpenState;//地图开启状态

    public GameObject[] mapCameras;
    public Camera mapCamera;

    private void Awake()
    {
        Instance = this;
        tittleGo = transform.Find("Btn_EnterGame").gameObject;
        img_Tittle = tittleGo.transform.Find("Img_Tittle").gameObject;
        cg = tittleGo.GetComponent<CanvasGroup>();
        hpSlider = GameObject.Find("Sli_HP").GetComponent<Slider>();
        mpSlider = GameObject.Find("Sli_MP").GetComponent<Slider>();
        epSlider = GameObject.Find("Sli_EP").GetComponent<Slider>();
        cpImage = GameObject.Find("Img_Charge").GetComponent<Image>();
        gpImage = GameObject.Find("Img_GourdFill").GetComponent<Image>();
        bossHPSlider = GameObject.Find("Sli_Boss").GetComponent<Slider>();
        bossNameText = bossHPSlider.transform.Find("Text_Name").GetComponent<Text>();
        faHaiSkillsGo = transform.GetChild(0).Find("Emp_FaHaiSkills").gameObject;
        foxSkillGo = transform.GetChild(0).Find("Img_Fox").gameObject;
        faHaiSKImages = new Image[faHaiSkillsGo.transform.childCount];
        foxSKImages = new Image[foxSkillGo.transform.GetChild(0).childCount];
        tipsGo = transform.Find("Tips").gameObject;
        img_Tip = tipsGo.transform.GetChild(0).GetComponent<Image>();
        tex_Conversition = GameObject.Find("Tex_Conversition").GetComponent<Text>();
        bagPanelGo = transform.Find("BagPanel").gameObject;
        selectItemPanel = bagPanelGo.transform.Find("SelectPanel").gameObject;
        itemEreaInBag = bagPanelGo.transform.Find("Panel");
        emp_KillBossPanel = transform.Find("Emp_BossKill").gameObject;
        img_Mask = transform.Find("Mask").GetComponent<Image>();
        emp_MiniMap = transform.Find("MiniMapGo").gameObject;
        emp_ConveyTipPanel = emp_MiniMap.transform.Find("TurnPlayerPosPanel").gameObject;

        for (int i = 0; i < faHaiSKImages.Length; i++)
        {
            faHaiSKImages[i] = faHaiSkillsGo.transform.GetChild(i).GetChild(0).GetComponent<Image>();
            faHaiSKImages[i].fillAmount = 0;
        }
        for (int i = 0; i < foxSKImages.Length; i++)
        {
            foxSKImages[i] = foxSkillGo.transform.GetChild(0).GetChild(i).GetChild(0).GetComponent<Image>();
            foxSKImages[i].fillAmount = 0;
        }

        InitCanvas();

    }

    private void InitCanvas()
    {
        //if (GameManager.Instance.GetPlayerIsFirstGame())
        //{
        //    tittleGo.SetActive(true);

        //}
        tittleGo.SetActive(true);
        GameManager.Instance.ChangeGameState(GAMESTATE.PAUSE);
        img_Tittle.SetActive(!GameManager.Instance.GetPlayerIsFirstGame());
        cg.alpha = 1;
        bossHPSlider.gameObject.SetActive(false);
        tipsGo.SetActive(false);
        tex_Conversition.gameObject.SetActive(false);
        selectItemPanel.SetActive(false);
        bagPanelGo.SetActive(false);
        emp_KillBossPanel.SetActive(false);
        img_Mask.color = new Color(1, 1, 1, 0);
        img_Mask.gameObject.SetActive(false);
        emp_MiniMap.SetActive(false);
        emp_ConveyTipPanel.SetActive(false);
        mapCamera.depth = -3;
        mapCamera.gameObject.SetActive(false);
        //for (int i = 0; i < mapCameras.Length; i++)
        //{
        //    mapCameras[i].GetComponent<Camera>().depth = -3;
        //    mapCameras[i].SetActive(false);
            
        //}
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameManager.Instance!=null)
        {
            ChangeUI();
        }
        // += HandleTipPanel;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.IsFox)
        {
            for (int i = 0; i < foxSKImages.Length; i++)
            {
                foxSKImages[i].fillAmount -= 1 / GameManager.Instance.GetSkillInfo(i + 5).cd * Time.deltaTime;
            }
        }
        else
        {
            for (int i = 0; i < faHaiSKImages.Length; i++)
            {
                if (GameManager.Instance.GetSkillInfo(i+1).unLocked)
                {
                    faHaiSKImages[i].fillAmount -= 1 / GameManager.Instance.GetSkillInfo(i + 1).cd * Time.deltaTime;
                }
            }
        }

        if (HasAnyButtonPressed() && isShowTipPanel && canClickOnTipPanel)
        {

            if (needShowTipIndexs.Count > 0)
            {
                canClickOnTipPanel = false;
                ShowTipPanel(needShowTipIndexs.Dequeue());
                DOVirtual.DelayedCall(0.5f, () => { canClickOnTipPanel = true; });
            }
            else
            {
                HideTipPanel();
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            
        }

        UpdateCursorState();
        //HandleMapClick();

    }

    private bool HasAnyButtonPressed()
    {
        return (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
    }

    private void HandleTipPanel()
    {
        if (InputSystem.onAnyButtonPress!=null&&isShowTipPanel && canClickOnTipPanel)
        {
            
            if (needShowTipIndexs.Count > 0)
            {
                canClickOnTipPanel = false;
                ShowTipPanel(needShowTipIndexs.Dequeue());
                DOVirtual.DelayedCall(0.5f, () => { canClickOnTipPanel = true; });
            }
            else
            {
                HideTipPanel();
            }
        }
    }
    
    public void ListenBagPanelCtrlInput(InputAction.CallbackContext context)
    {
        ShowOrHideBagPanel();
    }

    public void ListenMapPanelCtrlInput(InputAction.CallbackContext context)
    {
        ShowOrHideMap();
    }

    private void UpdateCursorState()
    {
        if (cursorLocked)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.Confined;
        }
    }
    /// <summary>
    /// 改变各种UI组件的显示状态
    /// </summary>
    /// <param name="vt">值类型</param>
    /// <param name="value">改变后的值</param>
    public void ChangeUIValue(VALUETYPE vt,float value)
    {
        switch (vt)
        {
            case VALUETYPE.HP:
                hpSlider.value = value;
                break;
            case VALUETYPE.MP:
                mpSlider.value = value;
                break;
            case VALUETYPE.EP:
                epSlider.value = value;
                break;
            case VALUETYPE.CP:
                cpImage.fillAmount = value;
                break;
            case VALUETYPE.GP:
                gpImage.fillAmount = value;
                break;
            case VALUETYPE.BOSSHP:
                bossHPSlider.value = value;
                //print($"BossHpSlider 值：{bossHPSlider.value}");
                break;
        }
    }
    /// <summary>
    /// 显示或者隐藏BOSS血条与名字
    /// </summary>
    /// <param name="show">是否显示</param>
    /// <param name="bossName">BOSS名称</param>
    public void ShowOrHideBossHP(bool show,string bossName)
    {
        if (bossHPSlider.gameObject.activeSelf == show) return;
        //print(bossName + $"血条显示{show}");
        bossHPSlider.gameObject.SetActive(show);
        //print($"BOSSHPSlider Fill状态{bossHPSlider.gameObject.activeSelf}");
        bossHPSlider.value = 1;
        bossNameText.text = bossName;
        //print("血条显示状态设置完成");
    }
    /// <summary>
    /// 改变技能图标
    /// </summary>
    public void ChangeUI()
    {
        faHaiSkillsGo.SetActive(!GameManager.Instance.IsFox);
        foxSkillGo.SetActive(GameManager.Instance.IsFox);
    }
    /// <summary>
    /// 更新显示对话文本
    /// </summary>
    /// <param name="text">文本内容</param>
    /// <param name="closeTime">文本关闭时间</param>
    public void UpdateConversitionText(string text,float closeTime)
    {
        tex_Conversition.gameObject.SetActive(true);
        tex_Conversition.text = text;
        DOVirtual.DelayedCall(closeTime, () => { tex_Conversition.gameObject.SetActive(false); });
    }

    public void ShowConversitionText()
    {
        tex_Conversition.gameObject.SetActive(true);
        tex_Conversition.text = "剧情对话：锟斤拷锟斤拷";
        DOVirtual.DelayedCall(2, () => { tex_Conversition.gameObject.SetActive(false); });
    }
    /// <summary>
    /// 更新技能图标解锁状态
    /// </summary>
    /// <param name="skillID">技能ID</param>
    public void UpdateSkillImageState(int skillID)
    {
        float alpha = GameManager.Instance.GetSkillInfo(skillID).unLocked ? 210 : 255;
        if (!GameManager.Instance.GetSkillInfo(skillID).unLocked)
        {
            faHaiSKImages[skillID-1].fillAmount = 1;
        }
        else
        {
            faHaiSKImages[skillID - 1].fillAmount = 0;
        }
        faHaiSKImages[skillID - 1].color = new Color(1, 1, 1, alpha/255);
    }
    /// <summary>
    /// 重置技能图标遮罩
    /// </summary>
    /// <param name="id"></param>
    public void ResetSkillMask(int id)
    {
        if (!GameManager.Instance.GetSkillInfo(id).unLocked)
        {
            return;
        }
        if (id<5)
        {
            faHaiSKImages[id - 1].fillAmount = 1;
        }
        else
        {
            foxSKImages[id - 5].fillAmount = 1;
        }
    }

    public void RenewSkillMask()
    {
        for (int i = 1; i < 5; i++)
        {
            if (!GameManager.Instance.GetSkillInfo(i).unLocked)
            {
                continue;
            }
            else
            {
                faHaiSKImages[i-1].fillAmount = 0;
            }
        }
    }
    /// <summary>
    /// 判断当前技能是否可以使用
    /// </summary>
    /// <param name="id">指定ID</param>
    /// <returns></returns>
    public bool CanUseSkill(int id)
    {
        if (id<5)
        {
            return faHaiSKImages[id - 1].fillAmount <= 0 && GameManager.Instance.JudgeCanUseSkill(id);
        }
        else
        {
            return foxSKImages[id - 5].fillAmount == 0 && GameManager.Instance.JudgeCanUseSkill(id);
        }
    }
    /// <summary>
    /// 更新TipPanel要显示的图片（多张图片）
    /// </summary>
    /// <param name="tipIndexs">tip图片索引数组（0,...）</param>
    public void UpdateTipPanel(int[] tipIndexs)
    {
        for (int i = 0; i < tipIndexs.Length; i++)
        {
            needShowTipIndexs.Enqueue(tipIndexs[i]);
        }
        ShowTipPanel(needShowTipIndexs.Dequeue());
    }
    /// <summary>
    /// 更新TipPanel要显示的图片（单个图片）
    /// </summary>
    /// <param name="tipIndex">tip图片索引（0,...）</param>
    public void UpdateTipPanel(int tipIndex)
    {
        needShowTipIndexs.Enqueue(tipIndex);
        ShowTipPanel(needShowTipIndexs.Dequeue());
    }
    /// <summary>
    /// 显示TipPanel
    /// </summary>
    /// <param name="tipIndex">要显示的图片索引(0,....)</param>
    public void ShowTipPanel(int tipIndex)
    {
        GameManager.Instance.ChangeGameState(GAMESTATE.PAUSE);
        tipsGo.SetActive(true);
        img_Tip.sprite = tipsImages[tipIndex];
        if (tipIndex==10)
        {
            img_Tip.transform.GetChild(0).gameObject.SetActive(true);
        }
        else
        {
            img_Tip.transform.GetChild(0).gameObject.SetActive(false);
        }
        
        Color tipColor = new Color(1, 1, 1, 0);
        img_Tip.color = tipColor;
        img_Tip.DOColor(new Color(1, 1, 1, 1), 1).OnComplete(()=> { isShowTipPanel = true; });
        //DOTween.To(() => img_Tip.color,endColor => img_Tip.color = endColor,new Color(tipColor.r, tipColor.g, tipColor.b, 255), 1.5f);
        
    }
    /// <summary>
    /// 隐藏TipPanel
    /// </summary>
    public void HideTipPanel()
    {
        Color tipColor = new Color(1, 1, 1, 1);
        img_Tip.color = tipColor;
        DOTween.To(() => img_Tip.color, 
            endColor => img_Tip.color = endColor, 
            new Color(tipColor.r, tipColor.g, tipColor.b, 0), 1f).OnComplete(()=> 
            {
                img_Tip.sprite = null;
                tipsGo.SetActive(false);
                isShowTipPanel = false;
                GameManager.Instance.ChangeGameState(GAMESTATE.NORMAL);
            });
    }
    /// <summary>
    /// 显示或隐藏背包面板
    /// </summary>
    public void ShowOrHideBagPanel()
    {
        if (!bagPanelGo.activeSelf&&GameManager.Instance.currentGameState==GAMESTATE.PAUSE)
        {
            return;
        }
        bagPanelGo.SetActive(!bagPanelGo.activeSelf);
        if (bagPanelGo.activeSelf)
        {
            UpdateBagPanel();
            HideSelectItemPanel();
            GameManager.Instance.ChangeGameState(GAMESTATE.PAUSE);
            cursorLocked = false;

        }
        else
        {
            GameManager.Instance.RecoverGameState();
            cursorLocked = true;
        }
    }
    /// <summary>
    /// 更新背包面板
    /// </summary>
    private void UpdateBagPanel()
    {
        if (loadBagItemsCount==GameManager.Instance.GetPlayerEquipmentCount())
        {
            return;
        }
        //print(GameManager.Instance.GetPlayerEquipmentCount());
        if (itemEreaInBag.childCount>0)
        {
            int count = itemEreaInBag.childCount;
            for (int i = 0; i < count; i++)
            {
                DestroyImmediate(itemEreaInBag.GetChild(0).gameObject);
            }
        }

        for (int i = 0; i < GameManager.Instance.GetPlayerEquipmentCount(); i++)
        {

            //获取稀有度排列第i+1名的物品信息
            //index为背包中排位第i的物品ID
            int index = GameManager.Instance.GetPlayerEquipmentIDsWithRareLevel()[i];
            GameObject gridGo = Instantiate(bagItemPrefab, itemEreaInBag);

            gridGo.GetComponent<Image>().sprite = GameManager.Instance.equipmentSprites[index - 1];
            gridGo.transform.GetChild(0).gameObject.SetActive(false);
            gridGo.GetComponent<Button>().onClick.AddListener(() => { ItemButtonClick(GameManager.Instance.GetEquipmentWithID(index)); });

        }
        loadBagItemsCount = GameManager.Instance.GetPlayerEquipmentCount();

    }
    /// <summary>
    /// 显示遮罩面板
    /// </summary>
    public void ShowMask(float delayHideTime=0,bool needDelayHide=false)
    {
        img_Mask.transform.SetSiblingIndex(15);
        img_Mask.gameObject.SetActive(true);
        img_Mask.color = new Color(0, 0, 0, 0);
        img_Mask.DOFade(1, 0.6f).OnComplete(()=> 
        {
            if (needDelayHide)
            {
                DOVirtual.DelayedCall(delayHideTime, () => { HideMask(); });
            }
            else
            {
                HideMask();
            }
            
        });
    }
    /// <summary>
    /// 隐藏遮罩面板
    /// </summary>
    public void HideMask()
    {
        img_Mask.DOFade(0, 0.6f).OnComplete(()=> { img_Mask.gameObject.SetActive(false); });
    }

    #region 地图相关

    private int selectBuddhaStatueID = -1;
    /// <summary>
    /// 显示或者隐藏地图
    /// </summary>
    public void ShowOrHideMap()
    {
        if (!mapOpenState&&GameManager.Instance.currentGameState==GAMESTATE.PAUSE)
        {
            return;
        }
        mapOpenState = !mapOpenState;
        emp_ConveyTipPanel.SetActive(false);
        if (mapOpenState)
        {
            GameManager.Instance.ChangeGameState(GAMESTATE.PAUSE);
            emp_MiniMap.SetActive(true);
            cursorLocked = false;
            mapCamera.depth = 2;
            mapCamera.gameObject.SetActive(true);
            //for (int i = 0; i < mapCameras.Length; i++)
            //{
            //    mapCameras[i].GetComponent<Camera>().depth = 0;
            //    mapCameras[i].SetActive(true);
                
            //}
        }
        else
        {
            GameManager.Instance.RecoverGameState();
            emp_MiniMap.SetActive(false);
            cursorLocked = true;
            mapCamera.depth = -3;
            mapCamera.gameObject.SetActive(false);
            //for (int i = 0; i < mapCameras.Length; i++)
            //{
            //    mapCameras[i].GetComponent<Camera>().depth = -3;
            //    mapCameras[i].SetActive(false);

            //}
        }
        
    }

    public GraphicRaycaster gr;
    public RawImage ri;
    private Vector2 localVec;

    private void HandleMapClick()
    {
        if (!mapOpenState) return;
        if (Input.GetMouseButtonDown(0))
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle
            (ri.rectTransform, Input.mousePosition, null, out localVec);
            Vector2 textureUV = new Vector2(
                    (localVec.x + ri.rectTransform.rect.width / 2) / ri.rectTransform.rect.width,
                    (localVec.y + ri.rectTransform.rect.height / 2) / ri.rectTransform.rect.height
                );
            // 将 UV 坐标转换到正交摄像机视口
            Ray ray = mapCamera.ViewportPointToRay(textureUV);

            // 使用 GraphicRaycaster 检测 UI
            PointerEventData eventData = new PointerEventData(EventSystem.current);
            eventData.position = mapCamera.WorldToScreenPoint(ray.origin);
            List<RaycastResult> results = new List<RaycastResult>();
            gr.Raycast(eventData, results);

            // 触发点击事件
            foreach (RaycastResult result in results)
            {
                if (result.gameObject.GetComponent<Button>() != null)
                {
                    ExecuteEvents.Execute(result.gameObject, eventData, ExecuteEvents.pointerClickHandler);
                    Debug.Log("World Space UI 按钮被点击！");
                }
            }
        }
    }

    /// <summary>
    /// 显示或者隐藏传送确认面板
    /// </summary>
    /// <param name="selectID">选中的传送点对应ID</param>
    public void ShowOrHideConveyPanel(int selectID)
    {
        if (!emp_MiniMap.activeSelf)
        {
            emp_ConveyTipPanel.SetActive(false);return;
        }
        emp_ConveyTipPanel.SetActive(!emp_ConveyTipPanel.activeSelf);
        selectBuddhaStatueID = emp_ConveyTipPanel.activeSelf ? selectID : -1;
        if (emp_ConveyTipPanel.activeSelf)
        {
            GameManager.Instance.ContainSelectBuddhaStatue(selectID);
        }
        else
        {
            GameManager.Instance.CancelSelectBuddhaStatue();
        }

    }

    #endregion
    /// <summary>
    /// 背包中物品按钮监听事件
    /// </summary>
    /// <param name="e">点击的物品</param>
    private void ItemButtonClick(Equipment e)
    {
        lastSelectItemIDBag = selectItemIDInBag;
        selectItemIDInBag = e.info.equipmentID;
        

        if (selectItemIDInBag!=lastSelectItemIDBag)
        {
            ShowSelectItemPanel(e, Input.mousePosition);
        }
        else
        {
            if (selectItemPanel.activeSelf)
            {
                HideSelectItemPanel();

            }
            else
            {
                ShowSelectItemPanel(e, Input.mousePosition);
            }
        }


    }
    /// <summary>
    /// 显示点击背包中物品后的操作面板
    /// </summary>
    /// <param name="e">所点击的物品对象信息</param>
    private void ShowSelectItemPanel(Equipment e,Vector3 pos)
    {
        selectItemPanel.transform.position = pos;
        selectItemPanel.SetActive(true);
        selectItemPanel.transform.GetChild(0).GetComponent<Button>().enabled = !e.isEquip;
        selectItemPanel.transform.GetChild(1).GetComponent<Button>().enabled = e.isEquip;
    }
    /// <summary>
    /// 隐藏点击背包中物品后的操作面板
    /// </summary>
    private void HideSelectItemPanel()
    {
        selectItemPanel.SetActive(false);
        
    }
    /// <summary>
    /// 玩家装备物品
    /// </summary>
    public void PlayerEquipItem()
    {
        GameManager.Instance.playerTrans.GetComponent<PlayerController>().Equip(selectItemIDInBag);
        HideSelectItemPanel();
    }
    /// <summary>
    /// 玩家卸下装备
    /// </summary>
    public void PlayerUnloadItem()
    {
        GameManager.Instance.playerTrans.GetComponent<PlayerController>().UnloadEquipment(selectItemIDInBag);
        HideSelectItemPanel();
    }
    /// <summary>
    /// 显示BOSS击杀面板
    /// </summary>
    /// <param name="BossName">击杀的BOSS名称</param>
    public void ShowBossKillPanel(string BossName)
    {
        emp_KillBossPanel.SetActive(true);
        emp_KillBossPanel.transform.Find("BossKillPanel/Tex_BossName").GetComponent<Text>().text = BossName;
        emp_KillBossPanel.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
        emp_KillBossPanel.transform.DOScale(Vector3.one, 0.1f);
        DOVirtual.DelayedCall(3, () => { emp_KillBossPanel.SetActive(false); });
    }
    /// <summary>
    /// 开始游戏按钮监听
    /// </summary>
    public void StartGameButton()
    {
        cg.DOFade(0, 0.6f).OnComplete(
            () => 
            { 
                tittleGo.SetActive(false); 
                GameManager.Instance.ChangeGameState(GAMESTATE.NORMAL);
            });
        cursorLocked = true;
        
        if (GameManager.Instance.GetPlayerIsFirstGame())
        {
            //如果是第一次进行游戏，说明当前剧情索引为0
            print("FirstTime__UIManager");
            
            GameManager.Instance.SetCurrentMainStoryIndex();
            GameManager.Instance.HandleMainStory();
        }
    }

    public void ShowStoryText(string testStr)
    {
        UpdateConversitionText(testStr, 1);
    }

    #region 属性接口
    /// <summary>
    /// 获取地图开启状态
    /// </summary>
    /// <returns></returns>
    public bool GetMapState()
    {
        return mapOpenState;
    }

    #endregion

}
