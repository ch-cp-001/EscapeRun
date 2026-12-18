using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// 关卡管理器
public class LevelMgr:MonoBehaviour
{
    private static LevelMgr instance;
    public static LevelMgr Instance => instance;

    // 记录当前关卡
    private int nowLevel=1;
    // 记录当前关卡通关所需分数 1000+关卡数*100
    private int nowLevelNeedScore;
    // 记录当前关卡没通关的最好成绩
    private int nowLevelMaxScore;


    // 记录当前关卡的史莱姆生成情况
    private List<int> nums;

    // 玩家
    private RoleController role;

    // 两个史莱姆生成空间
    private Transform slimeRoom1;
    private Transform slimeRoom2;
    // 记录空间中的史莱姆对象
    private List<GameObject> enemys1 = new List<GameObject>();
    private List<GameObject> enemys2 = new List<GameObject>();
    // 记录上次移动的SlimeRoom是哪个，true1，false2
    private bool flag = true;

    // 世界坐标屏幕的长宽
    float worldWidth=0;
    float worldHeight=0;

    // 当前关卡总得分（距离分数（当前距离-上次升级时的距离）*10*当前等级 + 上次升级前距离总得分
    //                 +接触分数（当前接触史莱姆次数【needSlimeNum-nowNeedSlimeNum】*30*等级 + 升级前接触史莱姆得分））
    private int nowLevelScore;
    // 当前距离= role.position.y  不需要额外变量记录
    // 上几次升级时的距离
    private float preLevelUpDis;
    // 当前等级
    private int nowRank = 1;
    // 上次升级距离得分
    private int preLevelUpDisScore;
    // 升级需要接触史莱姆的次数基数，此后每次升级次数需求*2
    public int needSlimeNum;
    // 当前升级需要的接触次数，归零后升级每次可获得更多积分（接触史莱姆30*等级+距离*10*等级）
    private int nowNeedSlimeNum;
    // 上次升级接触得分
    private int preSlimeScore;

    // fever 接触限时
    public float feverTime;
    // 上次接触时间，用于计时判断fever音效播放（限定时间内触碰3个播放fever音效，然后重新计数）
    private float preSlimeTime;
    // 累计接触次数，用于计算fever
    private int feverSlimeNum;

    // 关卡起跑栏处的数字
    public TextMeshPro texNowLevel;

    // 标识游戏开始
    private bool isStart = false;
    // 是否可以复活
    private bool canResurrection;

    // 记录得分板对象，切换关卡需要重置
    private List<GameObject> texScores = new List<GameObject>();

    // 终点
    private GameObject victory;

    // 激励语
    public List<string> jiliTexs = new List<string>();
    // 激励语计数
    private int jiliIndex = 0;

    // 激励文本持续时间
    public float jiLiTime;
    // 激励文本持续时间计时器
    private float jiLiTimer;

    // 是否已经创建石头（这里直接在进度超过50的时候创建一次滚石）
    private bool isStone;

    // 关卡主题颜色（根据关卡号循环使用）
    public List<Color> levelColors = new List<Color>();
    // 当前关颜色
    private Color nowColor;
    // 下一关颜色
    private Color nextColor;

    // 是否初始化
    private bool isInit;
    // 当前关卡是否胜利
    private bool isVictory;

    private void Awake()
    {
        instance = this;
        // 初始化角色
        if (role == null)
        {
            GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/Role"));
            role = obj.GetComponent<RoleController>();
        }

        if (worldWidth == 0 || worldHeight == 0)
        {
            Vector3 left = Camera.main.ViewportToWorldPoint(new Vector3(0f, 0f, 10));
            Vector3 right = Camera.main.ViewportToWorldPoint(new Vector3(1f, 1f, 10));
            worldWidth = right.x - left.x;
            worldHeight = right.y - left.y;
        }
    }

    private void Start()
    {
        InitLevel();        
    }

    public void InitLevel()
    {
        if (isInit)
        {
            // 复活的时候要保留最大分数
            // 由于此处需要对最好分数做判断，因此读取本地当前关最好分数放到后面执行
            if (nowLevelScore > 0)
            {
                if (nowLevelScore > nowLevelMaxScore)
                    nowLevelMaxScore = nowLevelScore;
            }
            else
            {
                nowLevelMaxScore = 0;
            }
            nowLevelScore = 0;
        }
        else
        {
            isInit = true;
            // 第一次初始化要使用从本地文件读取数据
        }

        canResurrection = true;
        isStart = false;
        isVictory = false;
        // 初始化角色
        if(role  == null)
        {
            GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/Role"));
            role = obj.GetComponent<RoleController>();
        }
        role.Init();


        InitColor();

        SlimeClean();
        // 加载史莱姆
        if (slimeRoom1 == null)
        {
            GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/SlimeRoom"));
            slimeRoom1 = obj.transform;
        }
        slimeRoom1.transform.position = new Vector3(0,-2.5f,0);
        CreateSliMe(true);
        if (slimeRoom2 == null)
        {
            GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/SlimeRoom"));
            slimeRoom2 = obj.transform;
        }
        slimeRoom2.transform.position = new Vector3(0,-2.5f - worldHeight,0);
        CreateSliMe(false);

        ChangeNowLevel();

        // 重置等级
        nowRank = 1;
        // 初始化当前关卡所需的分数，之后要删除，从记录中读取
        nowLevelNeedScore = 1000 + 100 * nowLevel;
        // 重置升级所需数量
        nowNeedSlimeNum = needSlimeNum * nowRank;
        // 清空分数
        preLevelUpDisScore = 0;
        preSlimeScore = 0;
        preLevelUpDis = 0;

        
        // 清空场景中加载的得分板
        CleanTexScore();
        // 终点线禁用，等下一关开始时
        if(victory != null)
            Destroy(victory);

        // 激励时间清清除
        jiLiTimer = 0;
        jiliIndex = 0;

        // 重置石头
        isStone = false;

        // 启用摄像机跟随
        CameraController(true);

        // 调用UI方面重置方法
        GameController.Instance.Init();
    }

    public void ReadLocalDate(int nowLevel,int nowLevelMaxScore)
    {
        if (this.nowLevel != nowLevel)
        {
            this.nowLevel = nowLevel;
            InitColor();
        }
        this.nowLevelMaxScore = nowLevelMaxScore;
    }

    private void InitColor()
    {
        nowColor = levelColors[nowLevel % levelColors.Count];
        nextColor = levelColors[(nowLevel+1) % levelColors.Count];
        // 修改人物颜色
        role.ChangeColor(nowColor, nextColor);
        // 修改史莱姆颜色,彩带颜色，得分板颜色,（创建时修改）

        // 修改UI颜色
        GameController.Instance.InitUIColor(nowColor);
    }

    // 获取宽度
    public float GetWidth()
    {
        return worldWidth;
    }

    // 修改当前关卡起跑处数字
    private void ChangeNowLevel()
    {
        texNowLevel.text = nowLevel.ToString();
    }

    // 外部获取Role
    public RoleController GetRole()
    {
        return role;
    }

    // 获取当前关卡数
    public int GetNowLevel()
    {
        return nowLevel;
    }
    
    // 获取当前关卡未通关最好进度
    public int GetNowLevelMaxProgress()
    {
        int progress = (int) nowLevelMaxScore * 100 / nowLevelNeedScore;
        if(progress >= 100) progress = 100;
        if (nowLevelMaxScore > 0 && progress == 0) progress = 1;
        return progress;
    }

    public int GetNowLevelMaxScore()
    {
        return nowLevelMaxScore;
    }

    // 供外部调用，返回总得分进度
    public int GetProgress()
    {
        int res = nowLevelScore * 100 / nowLevelNeedScore;
        if (res == 0 && nowLevelScore > 0) res = 1;
        if (res >= 100) res = 100;
        return res;
    }
    // 供外部调用，返回总得分
    public int GetAllScore()
    {
        nowLevelScore = ((int)(-role.transform.position.y - preLevelUpDis)) * 10 * nowRank + preLevelUpDisScore +
            (needSlimeNum * nowRank - nowNeedSlimeNum) * 30 * nowRank + preSlimeScore;

        return nowLevelScore;
    }

    // 清理史莱姆方法
    private void SlimeClean()
    {
        if(enemys1.Count > 0)
        {
            for(int i = 0; i < enemys1.Count; i++)
            {
                PoolMgr.Instance.PushObj(enemys1[i]);
            }
            enemys1.Clear();
        }
        if(enemys2.Count > 0)
        {
            for (int i = 0; i < enemys2.Count; i++)
            {
                PoolMgr.Instance.PushObj(enemys2[i]);
            }
            enemys2.Clear();
        }
    }

    // 生成史莱姆的方法 true1,false2
    private void CreateSliMe(bool flag)
    {
        if (flag)
        {
            if(enemys1.Count == 0)
            {
                nums = new List<int>();
                for (int i = 0; i < worldHeight * 4; i++)
                {
                    int ran = UnityEngine.Random.Range(0, 10);
                    nums.Add(ran);
                }

                float preX = 0;
                for(int i=0;i<nums.Count;i++)
                {
                    if (nums[i] == 0) continue;

                    //GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/Slime"));
                    GameObject obj = PoolMgr.Instance.GetObj("Pref/Slime");
                    // 修改史莱姆颜色
                    obj.GetComponent<SlimeController>().ChangeColor(nowColor);
                    obj.transform.SetParent(slimeRoom1.transform, false);
                    int ran = UnityEngine.Random.Range(0, nums[i]);
                    float newX = worldWidth / (nums[i] + 1) * ran - worldWidth / 2;
                    if (newX <= 0.05 && newX >= 0)
                        newX = newX + worldWidth / 8;
                    else if (newX >= -0.05 && newX <= 0)
                        newX = newX - worldWidth / 8;
                    
                    // 当连续两个史莱姆x位置接近时，将其镜像到另一侧，避免过于拥挤
                    if (Mathf.Abs(preX - newX) <= worldWidth / 6)
                        newX = - newX;
                    preX = newX;
                    obj.transform.position = new Vector3(newX, -2.5f - 0.25f * (i + 1), 0);
                    enemys1.Add(obj);                    
                }
                nums.Clear();
            }
            // 不是第一次创建的话直接平移其中史莱姆的位置即可，不必重新创建
            else
            {
                // 用协程分步处理
                StartCoroutine(DoMoveSlime(flag));
            }
        }
        else
        {
            if (enemys2.Count == 0)
            {
                nums = new List<int>();
                for (int i = 0; i < worldHeight * 4; i++)
                {
                    int ran = UnityEngine.Random.Range(0, 10);
                    nums.Add(ran);
                }

                float preX = 0;
                for (int i = 0; i < nums.Count; i++)
                {
                    if (nums[i] == 0) continue;
                    //GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/Slime"));
                    GameObject obj = PoolMgr.Instance.GetObj("Pref/Slime");
                    // 修改史莱姆颜色
                    obj.GetComponent<SlimeController>().ChangeColor(nowColor);
                    obj.transform.SetParent(slimeRoom2.transform, false);
                    int ran = UnityEngine.Random.Range(0, nums[i]);
                    float newX = worldWidth / (nums[i] + 1) * ran - worldWidth / 2;
                    if (newX <= 0.05 && newX >= 0)
                        newX = newX + worldWidth / 8;
                    else if(newX >= -0.05 && newX <= 0)
                        newX = newX - worldWidth / 8;
                    // 当连续两个史莱姆x位置接近时，将其镜像到另一侧，避免过于拥挤
                    if (Mathf.Abs(preX - newX) <= worldWidth / 6)
                        newX = -newX;
                    preX = newX;
                    obj.transform.position = new Vector3(newX, -2.5f - worldHeight - 0.25f * (i + 1), 0);
                    enemys2.Add(obj);
                }
                nums.Clear();
            }
            else
            {

                StartCoroutine(DoMoveSlime(flag));
            }
        }
    }

    // 移动史莱姆，当将上面的史莱姆空间下移后需要微调史莱姆位置，但一次性调整可能会让用户在看到，
    // 分两次处理    
    IEnumerator DoMoveSlime(bool flag)
    {
        if (flag)
        {
            float preX = 0;
            for (int i = 0; i < enemys1.Count / 2; i++)
            {
                float ran = UnityEngine.Random.Range(-worldWidth / 4, worldWidth / 4);
                float newX = enemys1[i].transform.position.x + ran;
                if (Mathf.Abs(preX - newX) <= worldWidth / 6)
                    newX = -newX;
                preX = newX;
                enemys1[i].transform.position = new Vector3(newX, enemys1[i].transform.position.y, enemys1[i].transform.position.z);
            }
            yield return null;
            for (int i = enemys1.Count / 2; i < enemys1.Count ; i++)
            {
                float ran = UnityEngine.Random.Range(-worldWidth / 4, worldWidth / 4);
                float newX = enemys1[i].transform.position.x + ran;
                if (Mathf.Abs(preX - newX) <= worldWidth / 6)
                    newX = -newX;
                preX = newX;
                enemys1[i].transform.position = new Vector3(newX, enemys1[i].transform.position.y, enemys1[i].transform.position.z);
            }
        }
        else
        {
            float preX = 0;
            for (int i = 0; i < enemys2.Count / 2; i++)
            {
                float ran = UnityEngine.Random.Range(-worldWidth / 4, worldWidth / 4);
                float newX = enemys2[i].transform.position.x + ran;
                if (Mathf.Abs(preX - newX) <= worldWidth / 6)
                    newX = -newX;
                preX = newX;
                enemys2[i].transform.position = new Vector3(newX, enemys2[i].transform.position.y, enemys2[i].transform.position.z);
            }
            yield return null;
            for (int i = enemys2.Count / 2; i < enemys2.Count; i++)
            {
                float ran = UnityEngine.Random.Range(-worldWidth / 4, worldWidth / 4);
                float newX = enemys2[i].transform.position.x + ran;
                if (Mathf.Abs(preX - newX) <= worldWidth / 6)
                    newX = -newX;
                preX = newX;
                enemys2[i].transform.position = new Vector3(newX, enemys2[i].transform.position.y, enemys2[i].transform.position.z);
            }
        }

    }

    // 移动史莱姆空间  true1,false2
    private void MoveSlimeRoom(Transform nowRoom,bool flag)
    {
        if (flag)
        {
            if (slimeRoom1 == null)
            {
                GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/SlimeRoom"));
                slimeRoom1 = obj.transform;
            }
            slimeRoom1.transform.position = new Vector3(0, nowRoom.position.y - worldHeight, 0);

        }
        else
        {
            if (slimeRoom2 == null)
            {
                GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/SlimeRoom"));
                slimeRoom2 = obj.transform;
            }
            slimeRoom2.transform.position = new Vector3(0, nowRoom.position.y - worldHeight,0);
        }
        CreateSliMe(flag);
    }

    private void Update()
    {
        if (!isStart) return;
        // 存在终点线并且玩家离开当前摄像机范围（胜利的时候摄像机位置差不多就在终点线位置处）
        if (isVictory)
        {
            if (role.gameObject.activeSelf == true &&
            victory.transform.position.y - role.transform.position.y >= worldHeight / 2)
            {
                role.gameObject.SetActive(false);
                return;
            }
        }

        Transform nowRoom = flag ? slimeRoom1 : slimeRoom2;
        // 胜利判断
        if (nowLevelScore >= nowLevelNeedScore)
        {
            isVictory = true;
            // 回收视野范围外的史莱姆
            if (flag)
            {
                for(int i = 0; i < enemys1.Count; i++)
                {
                    // 判断史莱姆位置
                    if (enemys1[i].transform.position.y < role.transform.position.y - worldHeight/2)
                    {
                        PoolMgr.Instance.PushObj(enemys1[i]);
                    }
                }

            }
            else
            {
                for (int i = 0; i < enemys2.Count; i++)
                {
                    // 判断史莱姆位置
                    if (enemys2[i].transform.position.y < role.transform.position.y - worldHeight / 2)
                    {
                        PoolMgr.Instance.PushObj(enemys2[i]);
                    }
                }
            }

            if (victory == null)
            {
                victory = Instantiate(Resources.Load<GameObject>("Pref/Victory"));
                victory.transform.position = new Vector3(0, role.transform.position.y - worldHeight/2, 0);
            }
        }
        else
        {
            // 每一帧去判断摄像机视角位置y是否超过当前SlimeRoom的位置y，是就将另一个room转移到当前room下方
            if (role.transform.position.y + worldHeight / 2 <= nowRoom.position.y)
            {
                flag = !flag;
                MoveSlimeRoom(nowRoom, flag);
            }

            // 人物移动不能超过边界，否则死亡
            if (role.transform.position.x > worldWidth / 2 || role.transform.position.x < -worldWidth / 2)
            {
                // 调用死亡方法
                RoleDead();
            }

            // fever计时，超时后累计计数归零
            if (Time.time - preSlimeTime > feverTime)
            {
                feverSlimeNum = 0;
            }

            if (jiLiTimer > 0)
            {
                jiLiTimer -= Time.deltaTime;
                if (jiLiTimer <= 0)
                {
                    // 需要隐藏激励语并且计数归零
                    GameController.Instance.HideJiLi();
                    jiliIndex = 0;
                }
            }

            // 判断石头
            if (!isStone && nowLevelScore >= nowLevelNeedScore /2)
            {
                isStone = true;
                GameObject stoneObj = PoolMgr.Instance.GetObj("Pref/Stone");
                StoneController sc = stoneObj.GetComponent<StoneController>();
                sc.ChangeColor(nextColor);
                // 位置在与role同高度同侧
                if(role.transform.position.x >= 0)
                {
                    stoneObj.transform.position = new Vector3(worldWidth/2,role.transform.position.y,0);
                    sc.SetVelocity(-1);
                }
                else
                {
                    stoneObj.transform.position = new Vector3(-worldWidth / 2, role.transform.position.y, 0);
                    sc.SetVelocity(1);
                }
            }
        }
            
                   
    }

    public bool GetGameState()
    {
        return isStart;
    }

    public void StartGame()
    {
        if (!isStart)
        {
            isStart = true;
            // 执行一些开始游戏后需要执行的方法，如隐藏设置按钮，教程等
            GameController.Instance.GameStartAnimator();
            
        }
    }

    // 玩家获得分数的方法，供外部调用
    public void GetSlime()
    {
        // 短时间内连续接触可触发Fever音效
        preSlimeTime = Time.time;
        feverSlimeNum++;
        if(feverSlimeNum == 3)
        {
            // 播放fever音效
            AudioMgr.Instance.PlayAudio(E_AudioType.Fever);
            feverSlimeNum = 0;
            // 切换人物表情为高兴
            role.rbc.ChangeFace(2); 
        }
        nowNeedSlimeNum--;
        if(nowNeedSlimeNum == 0)
        {
            // 达到升级标准
            // 先记录当前等级的距离分数
            preLevelUpDisScore += ((int)(-role.transform.position.y - preLevelUpDis)) * 10 * nowRank;
            preLevelUpDis = -role.transform.position.y;
            // 记录当前等级的接触分数
            preSlimeScore += needSlimeNum * nowRank * 30 * nowRank;

            // 升级
            nowRank++;
            // 更新重置接触次数
            nowNeedSlimeNum = needSlimeNum * nowRank;

            // 播放升级音效
            AudioMgr.Instance.PlayAudio(E_AudioType.LevelUp);
        }

        // 激励语
        if (GameController.Instance.GetJiLiState())
        {
            GameController.Instance.ShowJiLi(jiliTexs[jiliIndex]);
            jiliIndex++;
            if (jiliIndex > jiliTexs.Count - 1)
                jiliIndex = jiliTexs.Count - 1;
            jiLiTimer = jiLiTime;
        }
    }

    // 玩家死亡
    public void RoleDead()
    {
        if(role.isDead ) return;
        role.Dead();
        // 展示复活面板,UI控制(复活次数超过不再展示)
        if (canResurrection)
        {
            GameController.Instance.RoleDeadAnimator();
            canResurrection = false;
            // 看广告之后恢复。。。
        }
        else
        {
            GameController.Instance.GameOverAnimator();
        }
    }

    // 玩家复活
    public void RoleResurrection()
    {
        // 需要重置玩家位置，重置等级，重置史莱姆空间位置
        role.Resurrection();
        nowRank = 1;
        if(slimeRoom1 != null)
            slimeRoom1.transform.position = role.transform.position + Vector3.down * worldHeight / 4;
        if( slimeRoom2 != null)
            slimeRoom2.transform.position = role.transform.position + Vector3.down * worldHeight * 1.25f;
        // 有得分板也需要清除
        CleanTexScore();
    }

    // 创建得分板
    public void CreateScore(Vector3 pos)
    {
        if (texScores == null)
            texScores = new List<GameObject>();
        GameObject obj = PoolMgr.Instance.GetObj("Pref/TexScore");
        obj.transform.position = pos;
        TexScoreController texScore = obj.GetComponent<TexScoreController>();
        if(texScore != null)
        {
            texScore.SetTexScore(30 * nowRank);
            // 设置颜色
            texScore.ChangeColor(nextColor);
        }

        texScores.Add(obj);
    }

    // 移除单个得分板
    public void RemoveTexScore(GameObject obj)
    {
        if(texScores.Contains(obj))
            texScores.Remove(obj);
    }

    // 清空得分板
    private void CleanTexScore()
    {
        if(texScores.Count > 0)
        {
            for(int i = 0; i < texScores.Count; i++)
            {
                PoolMgr.Instance.PushObj(texScores[i]);
            }
            texScores.Clear();
        }
    }

    public void Victory()
    {
        // 展示通关文字
        GameController.Instance.ShowVictory(nowLevel);
        isStart = false;
        // 关卡进度
        nowLevel++;
        nowLevelScore = 0;
        CameraController(false);
        role.Victory();
        // 通关音效
        AudioMgr.Instance.PlayAudio(E_AudioType.LevelUp);
        
    }

    // 启用禁用摄像机控制脚本
    public void CameraController(bool flag)
    {
        if (flag)
        {
            CameraController cc1 = Camera.main.GetComponent<CameraController>();
            cc1.enabled = true;
            CameraController cc2 = CameraMgr.Instance.roleCamera.GetComponent<CameraController>();
            cc2.enabled = true;
        }
        else
        {
            CameraController cc1 = Camera.main.GetComponent<CameraController>();
            cc1.enabled = false;
            CameraController cc2 = CameraMgr.Instance.roleCamera.GetComponent<CameraController>();
            cc2.enabled = false;
        }
    }
}
