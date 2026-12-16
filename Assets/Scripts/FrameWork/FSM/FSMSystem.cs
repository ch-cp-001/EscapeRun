using System.Collections.Generic;

public class FSMSystem<T>
{
    public FSMSystem(T param)
    {
        this.P = param;
    }

    // 字典记录当前fsm系统中的所有状态
    private Dictionary<string,State<T>> stateDic = new Dictionary<string,State<T>>();
    // 当前状态名称Id
    public string currentStateId { get; private set; }
    // 当前状态
    public State<T> currentState { get; private set; }
    // 共享参数，一般是使用fsm的对象自身
    public T P;

    // 添加状态
    public void AddState(string stateId,State<T> state)
    {
        // 该状态已存在，不需要重复添加
        if (stateDic.ContainsKey(stateId)) return;
        stateDic.Add(stateId,state);
        stateDic[stateId].fsm = this;
        //当前没有状态则设置状态为新添加状态
        if(currentStateId is null)
        {
            currentStateId = stateId;
            currentState = state;
            currentState.OnEnter();
        }
    }

    // 移除状态
    public void RemoveState(string stateId)
    {
        // 如果当前状态就是要移除的状态，则需要先退出当前状态
        if (currentStateId == stateId)
        {
            currentState.OnLeave();
            currentState = null;
            currentStateId = null;
        }
        if (stateDic.ContainsKey(stateId))
        {
            stateDic[stateId].fsm = null;
            stateDic.Remove(stateId);
        }
        
    }

    // 改变状态
    public void ChangeState(string stateId)
    {
        // 要改变的状态不存在或者当前状态就是要改变的状态，不需要做其他操作
        if (!stateDic.ContainsKey(stateId) || currentStateId == stateId) return;
        // 当前状态退出，执行其退出方法
        currentState?.OnLeave();
        // 改变状态
        currentStateId = stateId;
        currentState = stateDic[stateId];
        // 执行当前状态的进入方法
        currentState.OnEnter();
    }

    // 需要在使用fsm脚本的Update中调用Update方法
    public void Update()
    {
        currentState?.OnUpdate();
    }
}
