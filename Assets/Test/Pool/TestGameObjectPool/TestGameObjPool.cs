using FSFrame;
using UnityEngine;

public class TestGameObjPool : MonoBehaviour
{
    public GameObject prefab;

    // Start is called before the first frame update
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) PoolManager.Instance.GetGameObject(prefab);
    }
}