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
    private float nowLevelMaxScore;


    // 记录当前关卡的史莱姆生成情况
    private List<int> nums;

    // 玩家
    private RoleController role;

    // 两个史莱姆生成空间
    private Transform slimeRoom1;
    private Transform slimeRoom2;
    // 记录空间中的史莱姆对象
    private List<SlimeController> enemys1;
    private List<SlimeController> enemys2;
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

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        // 初始化当前关卡所需的分数，之后要删除，从记录中读取
        nowLevelNeedScore = 1000 + 100 * nowLevel;
        
        InitLevel();        
    }

    public void InitLevel()
    {
        if(role  == null)
        {
            GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/Role"));
            role = obj.GetComponent<RoleController>();
        }
        role.transform.position = Vector3.zero;

        if(worldWidth == 0 || worldHeight == 0)
        {
            Vector3 left = Camera.main.ViewportToWorldPoint(new Vector3(0f, 0f, 10));
            Vector3 right = Camera.main.ViewportToWorldPoint(new Vector3(1f, 1f, 10));
            worldWidth = right.x - left.x;
            worldHeight = right.y - left.y;
        }
        
        // 加载史莱姆
        if (slimeRoom1 == null)
        {
            GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/SlimeRoom"));
            slimeRoom1 = obj.transform;
        }
        slimeRoom1.transform.position = new Vector3(0,-2.5f,0);
        CreateSliMe(true);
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

    // 获取当前关卡进度
    public int GetNowLevelProgress()
    {
        if (nowLevelScore >= nowLevelNeedScore) return 100;
        int progress = (int)nowLevelScore / nowLevelNeedScore;
        return progress;
    }

    // 获取当前关卡未通关最好进度
    public int GetNowLevelMaxProgress()
    {
        int progress = (int) nowLevelMaxScore / nowLevelNeedScore;
        return progress;
    }

    // 生成史莱姆的方法 true1,false2
    private void CreateSliMe(bool flag)
    {
        nums = new List<int>();
        for(int i=0;i<worldHeight * 4;i++)
        {
            int ran = Random.Range(0,10);
            nums.Add(ran);
        }

        if (flag)
        {
            if(enemys1 == null)
            {
                enemys1 = new List<SlimeController>();
                float preX = 0;
                for(int i=0;i<nums.Count;i++)
                {
                    if (nums[i] == 0) continue;
                    GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/Slime"));
                    obj.transform.SetParent(slimeRoom1.transform, false);
                    int ran = Random.Range(0, nums[i]);
                    float newX = worldWidth / (nums[i] + 1) * ran - worldWidth / 2;
                    // 当连续两个史莱姆x位置接近时，将其镜像到另一侧，避免过于拥挤
                    if (Mathf.Abs(preX - newX) <= worldWidth / (nums[i] + 1))
                        newX = - newX;
                    preX = newX;
                    obj.transform.position = new Vector3(newX, -2.5f - 0.25f * (i + 1), 0);
                    SlimeController enemy = obj.GetComponent<SlimeController>();
                    enemys1.Add(enemy);
                    
                }
            }
            // 不是第一次创建的话直接平移其中史莱姆的位置即可，不必重新创建
            else
            {
                float preX = 0;
                for (int i = 0; i < enemys1.Count; i++)
                {
                    float ran = Random.Range(-worldWidth/4, worldWidth / 4);
                    float newX = enemys1[i].transform.position.x +  ran;
                    if (Mathf.Abs(preX - newX) <= worldWidth / (nums[i] + 1))
                        newX = -newX;
                    preX = newX;
                    enemys1[i].transform.position = new Vector3(newX,enemys1[i].transform.position.y, enemys1[i].transform.position.z);
                }
            }
        }
        else
        {
            if (enemys2 == null)
            {
                enemys2 = new List<SlimeController>();
                float preX = 0;
                for (int i = 0; i < nums.Count; i++)
                {
                    if (nums[i] == 0) continue;
                    GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>("Pref/Slime"));
                    obj.transform.SetParent(slimeRoom2.transform, false);
                    int ran = Random.Range(0, nums[i]);
                    float newX = worldWidth / (nums[i] + 1) * ran - worldWidth / 2;
                    // 当连续两个史莱姆x位置接近时，将其镜像到另一侧，避免过于拥挤
                    if (Mathf.Abs(preX - newX) <= worldWidth / (nums[i] + 1))
                        newX = -newX;
                    if (newX > worldWidth / 2)
                    {
                        Debug.Log(111);
                    }
                    obj.transform.position = new Vector3(newX, -12.5f - 0.25f * (i + 1), 0);
                    SlimeController enemy = obj.GetComponent<SlimeController>();
                    enemys2.Add(enemy);
                }
            }
            else
            {
                float preX = 0;
                for (int i = 0; i < enemys2.Count; i++)
                {
                    float ran = Random.Range(-worldWidth / 4, worldWidth / 4);
                    float newX = enemys2[i].transform.position.x + ran;
                    if (Mathf.Abs(preX - newX) <= worldWidth / (nums[i] + 1))
                        newX = -newX;
                    preX = newX;
                    enemys2[i].transform.position = new Vector3(newX, enemys2[i].transform.position.y, enemys2[i].transform.position.z);
                }
            }
        }
    }

    private void Update()
    {
        // 人物移动不能超过边界，否则死亡
        if(role.transform.position.x > worldWidth/2 || role.transform.position.x < -worldWidth / 2)
        {
            // 调用死亡方法
            Debug.Log("死亡");
        }

        // 每一帧去判断摄像机视角位置y是否超过当前SlimeRoom的位置y，是就将另一个room转移到当前room下方
        Transform nowRoom = flag ? slimeRoom1 : slimeRoom2;
        
        if(role.transform.position.y <= nowRoom.position.y)
        {
            flag = !flag;
            MoveSlimeRoom(nowRoom,flag);
        }

        // fever计时，超时后累计计数归零
        if(Time.time - preSlimeTime > 0.5)
        {
            feverSlimeNum = 0;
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
        // 短时间内连续接触可触发fever音效
        preSlimeTime = Time.time;
        feverSlimeNum++;
        if(feverSlimeNum == 3)
        {
            // 播放fever音效
            AudioMgr.Instance.PlayAudio(E_AudioType.Fever);
            feverSlimeNum = 0;
            // 切换人物表情为高兴
            role.GetComponent<RoleBodyController>().ChangeFace(2);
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
    }

    // 供外部调用，返回总得分进度
    public int GetProgress()
    {
        return nowLevelScore / nowLevelNeedScore;
    }
    // 供外部调用，返回总得分
    public int GetAllScore()
    {
        nowLevelScore = ((int)(-role.transform.position.y - preLevelUpDis)) * 10 * nowRank + preLevelUpDisScore +
            (needSlimeNum * nowRank - nowNeedSlimeNum) * 30 * nowRank + preSlimeScore;

        return nowLevelScore;
    }
}
