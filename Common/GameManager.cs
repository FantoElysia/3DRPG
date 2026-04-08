using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool IsFox { get; set; }

    //最大值
    private int playerHP;
    private int playerMP;//精力（法力）
    private int playerEP;//体力
    private int playerCP;//蓄力
    private int playerGP;//葫芦值
    private int bossHP;
    //当前值
    private float currentHP;
    private float currentMP;
    private float currentEP;
    private float currentCP;
    private float currentGP;
    private float currentBossHP;
    //目标值
    private float targetHP;
    private float targetMP;
    private float targetEP;
    private float targetCP;
    private float targetGP;
    private float targetBossHP;
    //所有技能列表
    public Dictionary<int, SkillInfo> skillsDict;

    public AudioSource musicAudio;//音乐播放器
    public AudioSource soundAudio;//音效播放器
    public AudioSource walkAudio;//走路音效播放器
    public AudioClip[] music;//背景音乐资源
    public AudioClip[] skeletonSounds;//骷髅兵语音
    public string[] skeletonTexts;//骷髅兵说话文本，与上面语音一一对应

    public GAMESTATE currentGameState;//当前游戏状态
    private GAMESTATE lastGameState;//上一游戏状态
    private CameraFollow cameraFollow;//相机控制脚本
    public int[] bossSaveState;//BOSS的击败情况存储（PlayerPrefs存储读取用）
    private int[] buddhaStatueState;//存档点解锁情况
    private BuddhaStatue selectBuddhaStatue;//地图上选中的存档点，用于传送
    private List<BuddhaStatue> buddhaStatueList = new List<BuddhaStatue>();

    private bool playerIsPlus;//玩家角色是否已经升华
    public GameObject playerPlusViewGo;//玩家角色变身时的TimeLine

    private BagManager playerBag;//玩家背包
    public Sprite[] equipmentSprites;//所有装备图片
    //所有的装备物品列表
    private List<Equipment> allEquipmentList = new List<Equipment>();
    //玩家角色拥有的装备ID列表
    private List<int> playerHasEquipmentIDs = new List<int>();

    private StoryManager mainStoryManager;
    //主线剧情导演物体
    public PlayableDirector mainStoryDirector;
    //所有主线剧情的片段
    public TimelineAsset[] mainStoryTimeLines;
    //所有主线剧情的通过状态（0.未播放;1.已播放）
    public int[] mainStoryStates;

    public List<StoryErea> mainStoryEreaList = new List<StoryErea>();

    private InputActionAsset playerInputActionAsset;

    private void Awake()
    {
        Instance = this;
        //DontDestroyOnLoad(gameObject);
        PlayerPlusViewpointMove(false);
        bossSaveState = new int[] { 1, 1, 1, 1, 1 };
        buddhaStatueState = new int[5];
        playerTrans = GameObject.Find("Player").transform;
        playerHP = 300;
        playerGP = 200;
        currentHP = targetHP = 300;
        currentGP = targetGP = 200;
        playerMP = playerEP = playerCP = 100;
        currentMP = currentEP = targetMP = targetEP = 100;
        currentCP = targetCP = 0;
        playerBag = new BagManager();
        RegisterEquipmentData();
        InitStoryManager();
        mainStoryStates = new int[mainStoryTimeLines.Length];
        skillsDict = new Dictionary<int, SkillInfo>()
        {
            {1,new SkillInfo{skillID=1,unLocked=false,skillName="定身法",cd=30f,cost=30,instruction="这个法术叫定身法" } },
            {2,new SkillInfo{skillID=2,unLocked=false,skillName="禅定法",cd=25f,cost=20,instruction="这个法术叫禅定法" } },
            {3,new SkillInfo{skillID=3,unLocked=false,skillName="化身法",cd=60f,cost=0,instruction="无论出于被逼无奈亦或是被物理降服，曾经击败过的强敌“心甘情愿”地将自身的能力赋予法海并助其二臂之力。你被强化了，快上！" } },
            {4,new SkillInfo{skillID=4,unLocked=false,skillName="大威天龙",cd=60f,cost=60,instruction="法海一眼就看出敌方不是人，即刻气沉丹田，大叫一声“般若波罗蜜”并使出大威天龙大法，召唤天龙并对敌方使用龙头锤击！！" } },
            {5,new SkillInfo{skillID=5,unLocked=true,skillName="斩击",cd=1f,cost=2,instruction="普通的斩击" } },
            {6,new SkillInfo{skillID=6,unLocked=true,skillName="冲刺",cd=1f,cost=10,instruction="更加普通的冲刺" } },
        };
        cameraFollow = Camera.main.GetComponent<CameraFollow>();
        IsFox = true;//首先设置为狐妖状态，便于playercontroller脚本中start初始化
        ChangeGameState(GAMESTATE.NORMAL);
        
        //LoadGame();
        //ClearData();
        //LoadTestData(5,3,4);
        
        LoadGame();
        //PlayStoryTest();
        mainStoryManager.Init();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 4; i++)
        {
            UIManager.Instance.UpdateSkillImageState(i + 1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        currentHP = ChangeToTargetValue(currentHP, targetHP, playerHP, VALUETYPE.HP);
        currentMP = ChangeToTargetValue(currentMP, targetMP, playerMP, VALUETYPE.MP);
        currentEP = ChangeToTargetValue(currentEP, targetEP, playerEP, VALUETYPE.EP);
        currentCP = ChangeToTargetValue(currentCP, targetCP, playerCP, VALUETYPE.CP);
        currentGP = ChangeToTargetValue(currentGP, targetGP, playerGP, VALUETYPE.GP);
        currentBossHP = ChangeToTargetValue(currentBossHP, targetBossHP, bossHP, VALUETYPE.BOSSHP);
    }

    private void PlayStoryTest()
    {
        ChangeGameState(GAMESTATE.PAUSE);
        //mainStoryDirector.extrapolationMode = DirectorWrapMode.Loop;
        mainStoryDirector.Play();
        
    }
    /// <summary>
    /// 初始化剧情管理器
    /// </summary>
    public void InitStoryManager()
    {
        mainStoryManager = new StoryManager();
        RegisterAllMainStoryUnits();
        //mainStoryManager.Init();
    }
    /// <summary>
    /// 处理主线剧情逻辑
    /// </summary>
    public void HandleMainStory()
    {
        print(currentGameState);
        if (currentGameState==GAMESTATE.PAUSE)
        {
            //return;
        }
        print("播放剧情");
        ChangeGameState(GAMESTATE.PAUSE);
        if (currentMainStoryIndex==0)
        {
            mainStoryDirector.extrapolationMode = DirectorWrapMode.Loop;
        }
        else
        {
            mainStoryDirector.extrapolationMode = DirectorWrapMode.None;
        }
        if (currentMainStoryIndex>1)
        {
            playerTrans.GetComponent<PlayerController>().StartPlayStory();
        }
        //playerTrans.GetComponent<PlayerController>().StartPlayStory();
        mainStoryManager.HandleStories();
    }
    /// <summary>
    /// 播放当前主线剧情
    /// </summary>
    public void PlayMainStory(TimelineAsset ta)
    {
        ChangeGameState(GAMESTATE.PAUSE);
        mainStoryDirector.Play(ta);
    }
    /// <summary>
    /// 当前剧情播放完成后的处理
    /// </summary>
    public void EndCurrentStory()
    {
        RecoverGameState();

        mainStoryStates[currentMainStoryIndex] = 1;//更新当前剧情的播放状态
        if (currentMainStoryIndex == 1)
        {
            UIManager.Instance.UpdateTipPanel(new int[] { 1, 2, 3, 4 });
            currentMainStoryIndex++;
        }
        UpdateMainStoryErea();
        playerTrans.GetComponent<PlayerController>().OnStopStory();
        SaveDataInGame();
        //if (currentMainStoryIndex!=5)
        //{
        //    currentMainStoryIndex++;
        //}
        
    }
    /// <summary>
    /// 初始化注册所有装备数据
    /// </summary>
    public void RegisterEquipmentData()
    {
        allEquipmentList.Add(new Equipment(new EquipmentInfo 
        { equipmentID = 1, name = "青蛙帽", currentCount = 0, maxCount = 1, rareLevel = 3 }, false, 0,equipmentSprites[0]));
        allEquipmentList.Add(new Equipment(new EquipmentInfo 
        { equipmentID = 2, name = "炫酷墨镜", currentCount = 0, maxCount = 1, rareLevel = 2 }, false, 0, equipmentSprites[1]));
    }
    /// <summary>
    /// 注册所有主线剧情单元
    /// </summary>
    public void RegisterAllMainStoryUnits()
    {
        for (int i = 0; i < mainStoryTimeLines.Length; i++)
        {
            StoryUnit su = new StoryUnit(i, mainStoryTimeLines[i]);
            mainStoryManager.AddStoryUnit(su);
        }
    }
    /// <summary>
    /// 玩家获得装备
    /// </summary>
    /// <param name="e">装备物品信息</param>
    /// <param name="count">获得数量</param>
    public void PlayerGetEquipment(Equipment e,int count)
    {
        playerBag.AddEquipment(e, count);
        playerHasEquipmentIDs.Add(e.info.equipmentID);
    }
    /// <summary>
    /// 玩家失去装备
    /// </summary>
    /// <param name="e">装备物品</param>
    /// <param name="count">失去数量</param>
    public void PlayerLostEquipment(Equipment e,int count)
    {
        playerBag.RemoveEquipment(e.info.name, count);
        if (count>=e.info.currentCount)
        {
            playerHasEquipmentIDs.Remove(e.info.equipmentID);
        }
    }
    /// <summary>
    /// 将对应值类型向目标值进行渐变
    /// </summary>
    /// <param name="curValue">当前值</param>
    /// <param name="tarValue">目标值</param>
    /// <param name="i">填充比例</param>
    /// <param name="vt">值类型</param>
    private float ChangeToTargetValue(float curValue,float tarValue,float i,VALUETYPE vt)
    {
        //if (curValue!=tarValue)
        //{
        //    curValue = Mathf.MoveTowards(curValue, tarValue, Time.deltaTime * 50);
        //    UIManager.Instance.ChangeUIValue(vt, curValue / i);
        //}
        if (curValue == tarValue) return curValue;
        curValue = Mathf.MoveTowards(curValue, tarValue, Time.deltaTime * 50);
        UIManager.Instance.ChangeUIValue(vt, curValue / i);
        return curValue;
    }
    /// <summary>
    /// 改变值数据
    /// </summary>
    /// <param name="value">减去的值</param>
    /// <param name="vt">值类型</param>
    public void ChangePlayerValue(float value,VALUETYPE vt)
    {
        //由于在UpDate方法内会实时更新current值，因此外部只需要改变target值即可
        switch (vt)
        {
            case VALUETYPE.HP:
                targetHP -= value;
                targetHP = Mathf.Clamp(targetHP, 0, playerHP);
                break;
            case VALUETYPE.MP:
                targetMP -= value;
                targetMP = Mathf.Clamp(targetMP, 0, playerMP);
                break;
            case VALUETYPE.EP:
                targetEP -= value;
                targetEP = Mathf.Clamp(targetEP, 0, playerEP);
                break;
            case VALUETYPE.CP:
                targetCP -= value;
                targetCP = Mathf.Clamp(targetCP, 0, playerCP);
                break;
            case VALUETYPE.GP:
                targetGP -= value;
                targetGP = Mathf.Clamp(targetGP, 0, playerGP);
                break;
            case VALUETYPE.BOSSHP:
                targetBossHP -= value;
                targetBossHP = Mathf.Clamp(targetBossHP, 0, bossHP);
                //print("BOSS TakeDamage");
                break;
        }
    }
    /// <summary>
    /// 改变数据值
    /// </summary>
    /// <param name="vt">数据值类型</param>
    /// <param name="targetValue">改变后的结果值</param>
    public void ChangePlayerValue(VALUETYPE vt,float targetValue)
    {
        //由于在UpDate方法内会实时更新current值，因此外部只需要改变target值即可
        switch (vt)
        {
            case VALUETYPE.HP:
                targetHP = targetValue;
                targetHP = Mathf.Clamp(targetHP, 0, playerHP);
                break;
            case VALUETYPE.MP:
                targetMP = targetValue;
                targetMP = Mathf.Clamp(targetMP, 0, playerMP);
                break;
            case VALUETYPE.EP:
                targetEP = targetValue;
                targetEP = Mathf.Clamp(targetEP, 0, playerEP);
                break;
            case VALUETYPE.CP:
                targetCP = targetValue;
                targetCP = Mathf.Clamp(targetCP, 0, playerCP);
                break;
            case VALUETYPE.GP:
                targetGP = targetValue;
                targetGP = Mathf.Clamp(targetGP, 0, playerGP);
                break;
            case VALUETYPE.BOSSHP:
                targetBossHP = targetValue;
                targetBossHP = Mathf.Clamp(targetBossHP, 0, bossHP);
                break;
        }
    }
    /// <summary>
    /// 通过ID获取对应技能信息
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public SkillInfo GetSkillInfo(int id)
    {
        return skillsDict[id];
    }
    /// <summary>
    /// 设置当前战斗中BOSS的血量
    /// </summary>
    /// <param name="hp"></param>
    public void SetBossHP(int hp)
    {
        //print($"设置血量{hp}");
        bossHP = hp;
        currentBossHP = targetBossHP = bossHP;
        //print("血量设置完成");
    }
    /// <summary>
    /// 判断指定技能当前是否可以使用
    /// </summary>
    /// <param name="id">指定ID</param>
    /// <returns></returns>
    public bool JudgeCanUseSkill(int id)
    {
        return skillsDict[id].cost <= currentMP&&skillsDict[id].unLocked;
    }
    /// <summary>
    /// 播放或者停止音乐播放
    /// </summary>
    /// <param name="index">声音片段索引</param>
    /// <param name="play">是否播放</param>
    public void PlayOrStopMusic(int index,bool play = true)
    {
        musicAudio.clip = music[index];
        if (!musicAudio.isPlaying)
        {
            if (play)
            {
                musicAudio.Play();
            }
            else
            {
                musicAudio.Stop();
            }
        }
        if (musicAudio.isPlaying&&!play)
        {
            musicAudio.Stop();
            musicAudio.clip = null;
        }
    }
    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="sound">声音片段</param>
    public void PlaySound(AudioClip sound)
    {
        soundAudio.PlayOneShot(sound);
    }
    /// <summary>
    /// 播放走路音效
    /// </summary>
    /// <param name="sound">声音片段</param>
    public void PlayWalkSound(AudioClip sound)
    {

        walkAudio.volume = 1;
        walkAudio.pitch = Random.Range(0.8f, 1.2f);
        walkAudio.PlayOneShot(sound);
    }
    /// <summary>
    /// 停止播放走路音效
    /// </summary>
    public void StopWalkSound()
    {
        DOTween.To(() => walkAudio.volume, toVolume => walkAudio.volume = toVolume, 0, 0.4f);
    }
    /// <summary>
    /// 改变音乐播放器音量
    /// </summary>
    /// <param name="value">改变后的音量大小</param>
    public void ChangeMusicVolume(float value)
    {
        musicAudio.volume = value;
    }
    /// <summary>
    /// 改变音效播放器的音量
    /// </summary>
    /// <param name="value">改变后的音量大小</param>
    public void ChangeSoundVolume(float value)
    {
        walkAudio.volume = value;
        soundAudio.volume = value;
    }
    public void PlaySkeletonSound()
    {
        int randomSkeletonID = Random.Range(0, skeletonSounds.Length);
        PlaySound(skeletonSounds[randomSkeletonID]);
        UIManager.Instance.UpdateConversitionText(skeletonTexts[randomSkeletonID], skeletonSounds[randomSkeletonID].length);
    }
    /// <summary>
    /// 相机振动
    /// </summary>
    /// <param name="damage"></param>
    public void ShakeCamera(int damage)
    {
        cameraFollow.ShakeCamera(damage);
    }
    /// <summary>
    /// 顿帧
    /// </summary>
    public void StopFrame()
    {
        Time.timeScale = 0.1f;
        DOVirtual.DelayedCall(0.03f, () => 
        {
            DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 1f, 0.05f);
        });
    }
    /// <summary>
    /// 改变玩家击败BOSS数据
    /// </summary>
    /// <param name="bossSaveID">BOSS的保存ID</param>
    /// <param name="defeated">BOSS是否被打败</param>
    public void ChangeBossSaveState(int bossSaveID,bool defeated)
    {
        bossSaveState[bossSaveID] = defeated ? 0 : 1;
    }
    /// <summary>
    /// 改变游戏状态
    /// </summary>
    /// <param name="gameState">改变后的状态</param>
    public void ChangeGameState(GAMESTATE gameState)
    {
        lastGameState = currentGameState;
        currentGameState = gameState;
    }
    /// <summary>
    /// 将游戏状态恢复为上一状态
    /// </summary>
    public void RecoverGameState()
    {
        if (lastGameState!=GAMESTATE.PAUSE)
        {
            currentGameState = lastGameState;
        }
        else
        {
            currentGameState = GAMESTATE.NORMAL;
        }
    }
    /// <summary>
    /// 判断玩家背包中是否有指定装备
    /// </summary>
    /// <param name="id">指定ID</param>
    /// <returns></returns>
    public bool JudgePlayerBagHasItem(int id)
    {
        return playerBag.HasItem(id);
    }
    /// <summary>
    /// 根据物品ID获取到所有装备库中的装备信息
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Equipment GetEquipmentWithID(int id)
    {
        return allEquipmentList.Find(item => item.info.equipmentID == id);
    }
    /// <summary>
    /// 根据装备ID获取背包中的装备物品
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Equipment GetEquipmentFromBag(int id)
    {
        return playerBag.GetEquipmentWithID(id);
    }
    /// <summary>
    /// 设置角色背包中制定装备的装备状态
    /// </summary>
    /// <param name="id">指定ID</param>
    /// <param name="equip">是否装备</param>
    public void SetEquipmentStateInBag(int id,bool equip)
    {
        playerBag.SetEquipmentState(id, equip);
    }
    /// <summary>
    /// 设置存档点的解锁状态
    /// </summary>
    /// <param name="buddhaStatueID">存档点ID</param>
    /// <param name="unlocked">是否解锁</param>
    public void SetBuddhaStatueState(int buddhaStatueID,bool unlocked)
    {
        buddhaStatueState[buddhaStatueID] = unlocked ? 1 : 0;
    }
    /// <summary>
    /// 获取指定存档点的解锁状态
    /// </summary>
    /// <param name="buddhaStatueID">指定ID</param>
    /// <returns></returns>
    public bool GetBuddhaStatueState(int buddhaStatueID)
    {
        return buddhaStatueState[buddhaStatueID] == 1;
    }
    /// <summary>
    /// 添加剧情区域物体至列表中
    /// </summary>
    /// <param name="se"></param>
    public void AddStoryEreaToList(StoryErea se)
    {
        if (mainStoryEreaList.Find(item => item.storyID == se.storyID))
        {
            Debug.LogWarning("添加的剧情物体已存在：" + se.storyID);
            return;
        }
        mainStoryEreaList.Add(se);
    }
    /// <summary>
    /// 更新剧情物体状态
    /// </summary>
    public void UpdateMainStoryErea()
    {
        //print("当前剧情物体个数：" + mainStoryEreaList.Count);
        for (int i = 0; i < mainStoryEreaList.Count; i++)
        {
            mainStoryEreaList[i].UpdateStoryEreaState();
        }
    }
    /// <summary>
    /// 确定在地图中选中的传送点
    /// </summary>
    /// <param name="buddhaStatyueID">选定ID</param>
    public void ContainSelectBuddhaStatue(int buddhaStatyueID)
    {
        selectBuddhaStatue = buddhaStatueList.Find(item => item.ID == buddhaStatyueID);
        if (selectBuddhaStatue==null)
        {
            print($"{buddhaStatyueID}号传送点赋值失败");
        }
    }
    /// <summary>
    /// 取消选中地图中传送点
    /// </summary>
    public void CancelSelectBuddhaStatue()
    {
        selectBuddhaStatue = null;
    }
    /// <summary>
    /// 玩家传送
    /// </summary>
    public void ConveyPlayerPos()
    {
        if (selectBuddhaStatue==null)
        {
            Debug.LogWarning("所选传送点为空！");return;
        }
        ChangeGameState(GAMESTATE.PAUSE);
        Vector3 endPos = new Vector3(selectBuddhaStatue.sitTrans.position.x, playerTrans.position.y, selectBuddhaStatue.sitTrans.position.z);
        UIManager.Instance.ShowMask();
        playerTrans.position = endPos;
        DOVirtual.DelayedCall(1.5f, () => { UIManager.Instance.HideMask();RecoverGameState(); });
    }

    #region 属性接口
    /// <summary>
    /// 获取当前葫芦剩余量
    /// </summary>
    /// <returns></returns>
    public int LeftValue()
    {
        return (int)currentGP;
    }
    /// <summary>
    /// 获取当前剩余体力值
    /// </summary>
    /// <returns></returns>
    public float GetCurrentEP()
    {
        return currentEP;
    }
    /// <summary>
    /// 获取当前精力（法力）值
    /// </summary>
    /// <returns></returns>
    public float GetCurrentMP()
    {
        return currentMP;
    }
    /// <summary>
    /// 设置玩家是否已经升华
    /// </summary>
    /// <param name="isPlus">玩家升华状态</param>
    public void SetPlayerPlus(bool isPlus)
    {
        playerIsPlus = isPlus;
    }
    /// <summary>
    /// 获取玩家是否已经升华
    /// </summary>
    /// <returns></returns>
    public bool GetPlayerPlus()
    {
        return playerIsPlus;
    }
    /// <summary>
    /// 获取到玩家背包中的装备总数
    /// </summary>
    /// <returns></returns>
    public int GetPlayerEquipmentCount()
    {
        return playerBag.GetCount();
    }
    /// <summary>
    /// 获取玩家拥有指定装备的数量
    /// </summary>
    /// <param name="equipmentID">制定装备ID</param>
    /// <returns></returns>
    public int GetPlayerHasEquipmentCount(int equipmentID)
    {
        return playerBag.GetEquipmentCount(equipmentID);
    }
    /// <summary>
    /// 根据稀有等级排列获取到玩家背包中所有装备ID
    /// </summary>
    /// <returns></returns>
    public int[] GetPlayerEquipmentIDsWithRareLevel()
    {
        return playerBag.GetItemIDsUnderRareLevel();
    }
    /// <summary>
    /// 获取当前主线剧情索引
    /// </summary>
    /// <returns></returns>
    public int GetCurrentMainStoryIndex()
    {
        return currentMainStoryIndex;
    }
    /// <summary>
    /// 使当前主线剧情索引进行一次自增（外部调用）
    /// </summary>
    public void SetCurrentMainStoryIndex()
    {
        mainStoryStates[currentMainStoryIndex] = 1;
        currentMainStoryIndex++;
    }
    /// <summary>
    /// 获取玩家是否第一次运行游戏
    /// </summary>
    /// <returns></returns>
    public bool GetPlayerIsFirstGame()
    {
        return !PlayerPrefs.HasKey(FirstTimeKey);
    }
    /// <summary>
    /// 获取当前剧情播放器的播放状态
    /// </summary>
    /// <returns></returns>
    public PlayState GetStoryDirectorCurrentState()
    {
        return mainStoryDirector.state;
    }
    /// <summary>
    /// 获取当前剧情索引对应剧情的播放完成状态
    /// </summary>
    /// <returns></returns>
    public int GetCurrentMainStoryState()
    {
        return mainStoryStates[currentMainStoryIndex];
    }
    /// <summary>
    /// 获取到指定的剧情播放完成状态
    /// </summary>
    /// <param name="assignID">指定ID</param>
    /// <returns></returns>
    public int GetAssignMainStoryState(int assignID)
    {
        return mainStoryStates[assignID];
    }
    /// <summary>
    /// 获取玩家输入系统配置文件
    /// </summary>
    /// <returns></returns>
    public InputActionAsset GetPlayerInputActionAsset()
    {
        return playerInputActionAsset;
    }
    /// <summary>
    /// 设置玩家输入系统配置文件
    /// </summary>
    /// <param name="iaa"></param>
    public void SetPlayerInputActionAsset(InputActionAsset iaa)
    {
        playerInputActionAsset = iaa;
    }

    #endregion

    #region 玩家数据相关

    public Transform playerTrans;
    public int playerLevel = 1;
    public int playerCurrentExp;
    public Vector3 playerInitPos;
    public Vector3 playerInitRot;
    public int currentMainStoryIndex;//当前主线剧情索引(0,...)
    private const string FirstTimeKey = "IsFirstTime";
    private const string LevelKey = "PlayerLevel";
    private const string CurrentExp = "PlayerCurrentExp";
    private const string PosXKey = "PlayerPosX";
    private const string PosYKey = "PlayerPosY";
    private const string PosZKey = "PlayerPosZ";
    private const string CurrentMainStoryIndex = "CurrentMainStoryIndex";
    private string[] playerSkillsState = { "SS1", "SS2", "SS3", "SS4" };
    private string[] bossSaveStates = { "BS1", "BS2", "BS3", "BS4", "BS5" };
    private string[] buddhaStatueStates = { "BSS1", "BSS2", "BSS3", "BSS4", "BSS5" };
    private const string PlayerPlus = "PlayerIsPlus";
    //玩家所拥有装备数量
    private const string PlayerHasEquipmentCount = "PlayerHasEquipmentCount";//玩家所有装备数量

    /// <summary>
    /// 玩家所有的装备ID，保存的时候使用新的字符串（自身加上玩家背包中的装备索引）
    /// </summary>
    private const string PlayerHasEquipmentID = "EquipmentGot";
    /// <summary>
    /// 玩家所有装备的装备状态,保存的时候使用新的字符串（自身加上玩家背包中的装备索引）
    /// </summary>
    private const string PlayersEquipmentState = "EquipmentState";
    /// <summary>
    /// 玩家所拥有的装备数量，保存时使用新的字符串（自身加上对应数量）
    /// </summary>
    private const string EquipmentGotCount = "EquipmentCount";

    private const string MainStoryState = "MainStoryState";


    /// <summary>
    /// 玩家获得经验值
    /// </summary>
    /// <param name="exp">经验值</param>
    public void PlayerGetEXP(int exp)
    {
        if (playerLevel>=5)
        {
            return;
        }
        playerCurrentExp += exp;
        if (playerCurrentExp>=playerLevel*50)
        {
            PlayerLevelUp();
        }
    }
    /// <summary>
    /// 玩家角色升级
    /// </summary>
    public void PlayerLevelUp()
    {
        playerLevel += 1;
        if (playerLevel!=4)
        {
            PlayerUnlockSkills(playerLevel-1);
        }
        else if (bossSaveState[2]==0)
        {
            PlayerUnlockSkills(3);
        }
        playerCurrentExp = 0;
    }
    /// <summary>
    /// 玩家角色解锁技能
    /// </summary>
    /// <param name="index">技能ID(1,...)</param>
    public void PlayerUnlockSkills(int index)
    {
        if (index>4)
        {
            return;
        }
        SkillInfo s = skillsDict[index];
        s.unLocked = true;
        skillsDict[index] = s;
        UIManager.Instance.UpdateSkillImageState(index);
        if (index==3)
        {
            UIManager.Instance.UpdateTipPanel(new int[] { (index + 4), 9 });
        }
        else
        {
            UIManager.Instance.UpdateTipPanel(index+4);
        }
    }

    /// <summary>
    /// 保存游戏数据
    /// </summary>
    public void SaveGame()
    {
        PlayerPrefs.SetInt(LevelKey, playerLevel);
        PlayerPrefs.SetInt(CurrentExp, playerCurrentExp);
        PlayerPrefs.SetFloat(PosXKey, playerTrans.position.x);
        PlayerPrefs.SetFloat(PosYKey, playerTrans.position.y);
        PlayerPrefs.SetFloat(PosZKey, playerTrans.position.z);
        PlayerPrefs.SetInt(CurrentMainStoryIndex, currentMainStoryIndex);
        for (int i = 0; i < 4; i++)
        {
            PlayerPrefs.SetInt(playerSkillsState[i], skillsDict[i + 1].unLocked ? 1 : 0);
        }
        for (int i = 0; i < bossSaveState.Length; i++)
        {
            PlayerPrefs.SetInt(bossSaveStates[i], bossSaveState[i]);
        }
        //保存存档点状态
        for (int i = 0; i < buddhaStatueStates.Length; i++)
        {
            PlayerPrefs.SetInt(buddhaStatueStates[i], buddhaStatueState[i]);
        }
        PlayerPrefs.SetInt(FirstTimeKey, 0);
        PlayerPrefs.SetInt(PlayerPlus, playerIsPlus ? 1 : 0);
        //保存玩家拥有装备数量
        PlayerPrefs.SetInt(PlayerHasEquipmentCount, playerHasEquipmentIDs.Count);
        //保存玩家所拥有装备ID、装备状态以及拥有数量
        for (int i = 0; i < playerHasEquipmentIDs.Count; i++)
        {
            PlayerPrefs.SetInt(PlayerHasEquipmentID + (i + 1).ToString(), playerHasEquipmentIDs[i]);
            int equipState = allEquipmentList.Find(item => item.info.equipmentID == playerHasEquipmentIDs[i])
                .isEquip ? 1 : 0;
            PlayerPrefs.SetInt(PlayersEquipmentState + (i + 1).ToString(), equipState);
            PlayerPrefs.SetInt(EquipmentGotCount + (i + 1).ToString(), GetPlayerHasEquipmentCount(playerHasEquipmentIDs[i]));
        }

        for (int i = 0; i < mainStoryStates.Length; i++)
        {
            PlayerPrefs.SetInt(MainStoryState + i.ToString(), mainStoryStates[i]);
        }

        PlayerPrefs.Save();
    }

    public void SaveDataInGame()
    {
        PlayerPrefs.SetInt(LevelKey, playerLevel);
        PlayerPrefs.SetInt(CurrentExp, playerCurrentExp);
        PlayerPrefs.SetInt(CurrentMainStoryIndex, currentMainStoryIndex);
        for (int i = 0; i < 4; i++)
        {
            PlayerPrefs.SetInt(playerSkillsState[i], skillsDict[i + 1].unLocked ? 1 : 0);
        }
        for (int i = 0; i < bossSaveState.Length; i++)
        {
            PlayerPrefs.SetInt(bossSaveStates[i], bossSaveState[i]);
        }
        for (int i = 0; i < buddhaStatueStates.Length; i++)
        {
            PlayerPrefs.SetInt(buddhaStatueStates[i], buddhaStatueState[i]);
        }
        PlayerPrefs.SetInt(PlayerPlus, playerIsPlus ? 1 : 0);
        //保存玩家拥有装备数量
        PlayerPrefs.SetInt(PlayerHasEquipmentCount, playerHasEquipmentIDs.Count);
        //保存玩家所拥有装备ID、装备状态以及拥有数量
        for (int i = 0; i < playerHasEquipmentIDs.Count; i++)
        {
            PlayerPrefs.SetInt(PlayerHasEquipmentID + (i + 1).ToString(), playerHasEquipmentIDs[i]);
            int equipState = allEquipmentList.Find(item => item.info.equipmentID == playerHasEquipmentIDs[i])
                .isEquip ? 1 : 0;
            PlayerPrefs.SetInt(PlayersEquipmentState + (i + 1).ToString(), equipState);
            PlayerPrefs.SetInt(EquipmentGotCount + (i + 1).ToString(), GetPlayerHasEquipmentCount(playerHasEquipmentIDs[i]));
        }

        for (int i = 0; i < mainStoryStates.Length; i++)
        {
            PlayerPrefs.SetInt(MainStoryState + i.ToString(), mainStoryStates[i]);
        }

        PlayerPrefs.Save();
    }
    /// <summary>
    /// 加载游戏数据
    /// </summary>
    public void LoadGame()
    {
        if (!PlayerPrefs.HasKey(FirstTimeKey))
        {
            //print("FirstTime");
            playerLevel = 1;
            playerInitPos = new Vector3(-741.174f, 1.026f, -365.61f);
            playerInitRot = new Vector3(0, -46.2f, 0);
            PlayerGetEquipment(allEquipmentList[0], allEquipmentList[0].info.maxCount);
            PlayerGetEquipment(allEquipmentList[1], allEquipmentList[1].info.maxCount);
            currentMainStoryIndex = 0;
            //PlayerGetEquipment(GetEquipmentWithID(1), GetEquipmentWithID(1).info.maxCount);
            //PlayerGetEquipment(GetEquipmentWithID(2), GetEquipmentWithID(2).info.maxCount);
            HandleMainStory();
            return;
        }
        float posX = PlayerPrefs.GetFloat(PosXKey, -741.174f);
        float posY = PlayerPrefs.GetFloat(PosYKey, 1.026f);
        float posZ = PlayerPrefs.GetFloat(PosZKey, -365.61f);
        playerLevel = PlayerPrefs.GetInt(LevelKey,1);
        playerCurrentExp = PlayerPrefs.GetInt(CurrentExp, 0);
        playerInitPos = new Vector3(posX, posY, posZ);
        currentMainStoryIndex = PlayerPrefs.GetInt(CurrentMainStoryIndex, 0);
        for (int i = 0; i < 4; i++)
        {
            SkillInfo si = skillsDict[i + 1];
            si.unLocked = PlayerPrefs.GetInt(playerSkillsState[i]) == 1;
            skillsDict[i+1] = si;
            //print("第" + (i + 1) + "个技能：" + skillsDict[i + 1].unLocked);
        }
        for (int i = 0; i < bossSaveState.Length; i++)
        {
            bossSaveState[i] = PlayerPrefs.GetInt(bossSaveStates[i]);
        }
        for (int i = 0; i < buddhaStatueState.Length; i++)
        {
            buddhaStatueState[i] = PlayerPrefs.GetInt(buddhaStatueStates[i]);
        }

        int count = PlayerPrefs.GetInt(PlayerHasEquipmentCount);

        if (count>0)//如果存在拥有装备
        {
            for (int i = 0; i < count; i++)
            {
                //获取已有装备ID
                int equipmentID= PlayerPrefs.GetInt(PlayerHasEquipmentID + (i + 1).ToString());
                //已有装备数量
                int equipmentCount = PlayerPrefs.GetInt(PlayerHasEquipmentCount + (i + 1).ToString());
                //向玩家背包中添加装备物品
                PlayerGetEquipment(allEquipmentList.Find(item => item.info.equipmentID == equipmentID),equipmentCount);
                bool equip = PlayerPrefs.GetInt(PlayersEquipmentState + (i + 1).ToString()) == 1;
                if (equip)
                {
                    playerTrans.GetComponent<PlayerController>().Equip(equipmentID);
                }
            }
        }

        for (int i = 0; i < mainStoryTimeLines.Length; i++)
        {
            mainStoryStates[i] = PlayerPrefs.GetInt(MainStoryState + i.ToString(), 0);
        }
        //print(mainStoryStates[currentMainStoryIndex]);
        if (playerTrans)
        {
            playerTrans.GetComponent<PlayerController>().enabled = true;
        }

    }
    /// <summary>
    /// 初始化玩家数据
    /// </summary>
    public void ResetPlayerValue()
    {
        playerHP = 300;
        playerGP = 200;
        currentHP = targetHP = 300;
        currentGP = targetGP = 200;
        playerMP = playerEP = playerCP = 100;
        currentMP = currentEP = targetMP = targetEP = 100;
        currentCP = targetCP = 0;
        ChangePlayerValue(-currentHP, VALUETYPE.HP);
        ChangePlayerValue(-currentMP, VALUETYPE.MP);
        ChangePlayerValue(-currentEP, VALUETYPE.EP);
        ChangePlayerValue(-currentCP, VALUETYPE.CP);
        ChangePlayerValue(-currentGP, VALUETYPE.GP);
    }

    public void LoadTestData(int playerLevel,int mainStoryIndex,int initPosID)
    {
        //if (!PlayerPrefs.HasKey(FirstTimeKey))
        //{
        //    //print("FirstTime");
        //    //playerLevel = 1;
        //    playerInitPos = new Vector3(-741.174f, 1.026f, -365.61f);
        //    playerInitRot = new Vector3(0, -46.2f, 0);
        //    PlayerGetEquipment(allEquipmentList[0], allEquipmentList[0].info.maxCount);
        //    PlayerGetEquipment(allEquipmentList[1], allEquipmentList[1].info.maxCount);
        //    //currentMainStoryIndex = 0;
        //    //PlayerGetEquipment(GetEquipmentWithID(1), GetEquipmentWithID(1).info.maxCount);
        //    //PlayerGetEquipment(GetEquipmentWithID(2), GetEquipmentWithID(2).info.maxCount);
        //    //HandleMainStory();
        //    return;
        //}
        PlayerPrefs.SetInt(FirstTimeKey, 0);
        PlayerGetEquipment(allEquipmentList[0], allEquipmentList[0].info.maxCount);
        PlayerGetEquipment(allEquipmentList[1], allEquipmentList[1].info.maxCount);
        float posX = PlayerPrefs.GetFloat(PosXKey, -741.174f);
        float posY = PlayerPrefs.GetFloat(PosYKey, 1.026f);
        float posZ = PlayerPrefs.GetFloat(PosZKey, -365.61f);
        this.playerLevel = playerLevel;
        currentMainStoryIndex = mainStoryIndex;
        playerCurrentExp = PlayerPrefs.GetInt(CurrentExp, 0);
        playerInitPos = new Vector3(posX, posY, posZ);
        playerInitRot = new Vector3(0, -46.2f, 0);
        //currentMainStoryIndex = PlayerPrefs.GetInt(CurrentMainStoryIndex, 0);
        for (int i = 0; i < 4; i++)
        {
            SkillInfo si = skillsDict[i + 1];
            //si.unLocked = PlayerPrefs.GetInt(playerSkillsState[i]) == 1;
            si.unLocked = true;
            skillsDict[i + 1] = si;
            //print("第" + (i + 1) + "个技能：" + skillsDict[i + 1].unLocked);
        }
        for (int i = 0; i < bossSaveState.Length; i++)
        {
            //bossSaveState[i] = PlayerPrefs.GetInt(bossSaveStates[i]);
            bossSaveState[i] = 1;
            //if (i<mainStoryIndex)
            //{
            //    bossSaveState[i] = 0;
            //}
            //else
            //{
            //    bossSaveState[i] = 1;
            //}

        }
        int count = PlayerPrefs.GetInt(PlayerHasEquipmentCount);

        if (count > 0)//如果存在拥有装备
        {
            for (int i = 0; i < count; i++)
            {
                //获取已有装备ID
                int equipmentID = PlayerPrefs.GetInt(PlayerHasEquipmentID + (i + 1).ToString());
                //已有装备数量
                int equipmentCount = PlayerPrefs.GetInt(PlayerHasEquipmentCount + (i + 1).ToString());
                //向玩家背包中添加装备物品
                PlayerGetEquipment(allEquipmentList.Find(item => item.info.equipmentID == equipmentID), equipmentCount);
                bool equip = PlayerPrefs.GetInt(PlayersEquipmentState + (i + 1).ToString()) == 1;
                if (equip)
                {
                    playerTrans.GetComponent<PlayerController>().Equip(equipmentID);
                }
            }
        }

        for (int i = 0; i < mainStoryTimeLines.Length; i++)
        {
            if (i<mainStoryIndex)
            {
                mainStoryStates[i] = 1;
            }
            else
            {
                mainStoryStates[i] = 0;
            }
            
        }

    }

    public void ClearData()
    {
        PlayerPrefs.DeleteAll();
        print("数据清除完成");
    }
    #endregion
    /// <summary>
    /// 玩家角色变身时摄像机的显示
    /// </summary>
    /// <param name="viewCameraActive"></param>
    public void PlayerPlusViewpointMove(bool viewCameraActive)
    {
        if (viewCameraActive)
        {
            playerPlusViewGo.GetComponent<PlayableDirector>().Play();
        }
        //playerPlusViewGo.SetActive(viewCameraActive);
    }
    /// <summary>
    /// 玩家角色完成变身
    /// </summary>
    public void PlayerCompleteHenshin()
    {
        SetPlayerPlus(true);
        RecoverGameState();
        //playerPlusViewGo.SetActive(false);
        
    }
    /// <summary>
    /// 退出游戏
    /// </summary>
    public void ExitGame()
    {
        Application.Quit();
    }

    public void ReturnGameState()
    {
        RecoverGameState();

    }

}

/// <summary>
/// 玩家数据的值类型
/// </summary>
public enum VALUETYPE
{
    HP,
    MP,
    EP,
    CP,
    GP,
    BOSSHP
}

public enum GAMESTATE
{
    NORMAL=1,
    PAUSE,
    BATTLE
}
