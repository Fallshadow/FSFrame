using System.Collections.Generic;

public class ObjectPoolData
{
    public readonly Queue<object> PoolQueue = new();

    public void PushObj(object obj)
    {
        PoolQueue.Enqueue(obj);
    }

    public object GetObj()
    {
        return PoolQueue.Dequeue();
    }
}