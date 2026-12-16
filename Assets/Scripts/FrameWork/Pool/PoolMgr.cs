using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 缓存池的栈数据容器
/// </summary>
public class PoolStackData
{
    // 存储未使用的对象数据  
    private Stack<GameObject> poolStack;
    // 存储使用中的对象数据
    private List<GameObject> useList;
    // 优化编辑器布局使用
    private GameObject poolStackObj;

    public int Count => poolStack.Count;
    public int useCount => useList.Count;
    //最大容量
    public int maxNum { get; }

    public PoolStackData(GameObject parent,string name,int maxNum)
    {
        poolStack = new Stack<GameObject>();
        useList = new List<GameObject>();
        this.maxNum = maxNum;

        if (PoolMgr.isLayout)
        {
            poolStackObj = new GameObject();
            poolStackObj.name = name;
            poolStackObj.transform.SetParent(parent.transform);
        }
    }

    // 从数据栈中获取对象
    public GameObject Pop()
    {
        GameObject obj = poolStack.Pop();
        obj.SetActive(true);
        Add(obj);
        if (PoolMgr.isLayout) obj.transform.SetParent(null);
        return obj;
    }

    // 向未使用数据栈中存储对象
    public void Push(GameObject obj)
    {
        poolStack.Push(obj);
        obj.SetActive(false);
        if (PoolMgr.isLayout) obj.transform.SetParent(poolStackObj.transform);
    }

    // 从使用中容器移除对象
    public GameObject RemoveOldest()
    {
        GameObject obj = useList[0];
        useList.RemoveAt(0);
        return obj;
    }

    public void Remove(GameObject obj)
    {
        useList.Remove(obj);
    }

    // 向使用中的容器存储对象
    public void Add(GameObject obj)
    {
        useList.Add(obj);
    }
}

/// <summary>
/// 所有使用缓存池来实例化的类要继承这个接口，用于请管控对象数据，比那与后续放进缓存池中
/// </summary>
public interface IUsePoolObj
{
    void Reset();
}

public class PoolStackObjBase{ }

public class PoolStackObjData<T> : PoolStackObjBase where T : class
{
    // 存储未使用的对象数据  
    public Stack<T> poolStack;

    public PoolStackObjData()
    {
        poolStack = new Stack<T>();
    }

}

/// <summary>
/// 缓存池
/// </summary>
public class PoolMgr
{
    private static PoolMgr instance = new PoolMgr();
    public static PoolMgr Instance => instance;

    private PoolMgr() { }

    private Dictionary<string, PoolStackData> poolDic = new Dictionary<string, PoolStackData>();

    // 优化编辑器布局使用
    private GameObject poolObj;
    // 控制是否开始优化编辑器布局，发布时设置为false
    public static bool isLayout = false;

    //获取对象方法 没有就创建，有就直接用
    public GameObject GetObj(string name)
    {
        if (poolObj == null && isLayout)
        {
            poolObj = new GameObject();
            poolObj.name = "Pool";
        }

        #region 设置数量上限时的逻辑
        if (!poolDic.ContainsKey(name))
        {
            GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>(name));
            // 防止名字不一致导致异常
            obj.name = name;
            UsePoolObj usePoolObj = obj.GetComponent<UsePoolObj>();
            if (usePoolObj == null)
            {
                Debug.LogError("请在要使用缓存池的预设体对象上挂UsePoolObj脚本并设置最大容量");
                return null;
            }
            poolDic.Add(name,new PoolStackData(poolObj,name, usePoolObj.maxNum));
            poolDic[name].Add(obj);
            return obj;
        }
        else if (poolDic[name].Count > 0)
        {
            GameObject obj = poolDic[name].Pop();
            return obj;
        }
        else if (poolDic[name].useCount < poolDic[name].maxNum)
        {
            GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>(name));
            // 防止名字不一致导致异常
            obj.name = name;
            poolDic[name].Add(obj);
            return obj;
        }
        else
        {
            GameObject obj = poolDic[name].RemoveOldest();
            poolDic[name].Add(obj);
            return obj;
        }
        #endregion
    }

    // 抛弃对象的方法 有对应的栈空间就直接放，否则先创建再放
    public void PushObj(GameObject obj)
    {
        if (!poolDic.ContainsKey(obj.name)) return;
        poolDic[obj.name].Push(obj);
        poolDic[obj.name].Remove(obj);

    }

    //清空缓存池  过场景时调用，防止内存泄露
    public void ClearPool()
    {
        poolDic.Clear();
        poolObj = null;

        objPoolDic.Clear();
    }


    // 存储实例化对象的容器
    // <对象类型，对象信息（使用中，未使用）>
    private Dictionary<string, PoolStackObjBase> objPoolDic = new Dictionary<string, PoolStackObjBase>();

    //获取对象方法 没有就创建，有就直接用
    public T GetObj<T>(string nameSpace = "") where T : class, IUsePoolObj, new()
    {
        string name = nameSpace+"_"+typeof(T).Name;
       
        if (!objPoolDic.ContainsKey(name))
        {
            T obj = new T();
            return obj;
        }
        else 
        {
            PoolStackObjData<T> pool = (objPoolDic[name] as PoolStackObjData<T>);
            if(pool.poolStack.Count > 0)
            {
                T obj = pool.poolStack.Pop();
                return obj;
            }
            else
            {
                T obj = new T();
                return obj;
            }
           
        }

    }
    // 抛弃对象的方法 有对应的栈空间就直接放，否则先创建再放
    public void PushObj<T>(T obj, string nameSpace = "") where T : class,IUsePoolObj
    {
        if (obj == null) return;
        obj.Reset();
        string poolName = nameSpace + "_" + typeof(T).Name;
        PoolStackObjData<T> pool = null;
        if (!objPoolDic.ContainsKey(poolName))
        {
            pool = new PoolStackObjData<T>();
            objPoolDic.Add(poolName, pool);
        }
        else
        {
            pool = (objPoolDic[poolName] as PoolStackObjData<T>);
        }
        pool.poolStack.Push(obj);
    }
}
