
public class State<T>
{
    public FSMSystem<T> fsm;
    public T P => fsm is null? default(T):fsm.P;

    public virtual void OnEnter() { }
    public virtual void OnUpdate() { }
    public virtual void OnLeave() { }
}
