using FSFrame;
using UnityEngine;

public class TestGameObjPoolPrefab : MonoBehaviour
{
    // Start is called before the first frame update
    private void OnEnable()
    {
        Debug.Log("TestPoolPrefab.Start");
        Invoke("Dead", 3);
    }

    private void Dead()
    {
        PoolManager.Instance.PushGameObject(gameObject);
    }
}