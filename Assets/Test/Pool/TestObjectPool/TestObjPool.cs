using FSFrame;
using UnityEngine;

[Pool]
public class TestObjPoolAttr
{
}

public class TestObjPool : MonoBehaviour
{
    // 只能一个一个来
    private TestObjPoolPrefab testPrefab;

    // Start is called before the first frame update
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) testPrefab = PoolManager.Instance.GetObject<TestObjPoolPrefab>();

        if (Input.GetKeyDown(KeyCode.D)) testPrefab.Dead();
    }
}