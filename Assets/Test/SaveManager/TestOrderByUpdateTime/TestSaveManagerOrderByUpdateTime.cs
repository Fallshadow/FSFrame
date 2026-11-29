using FSFrame;
using System;
using UnityEngine;

public class TestSaveManagerOrderByUpdateTime : MonoBehaviour
{
    private void Start()
    {
        // for (int i = 0; i < 10; i++)
        // {
        //         SaveManager.CreateSaveItem();
        // }
        for (var i = 0; i < 10; i++) SaveManager.SaveObjectToSaveItem(new TestSaveData { StrName = "张三" }, i);
        SaveManager.SaveObjectToSaveItem(new TestSaveData { StrName = "张三" }, 5);
        var saveItems = SaveManager.GetSaveItemListByUpdateTime();
        foreach (var saveItem in saveItems) Debug.Log(saveItem.SaveID);
    }

    private void TestSave()
    {
        var SaveItems = SaveManager.GetAllSaveItemList(saveItem =>
        {
            var saveData = SaveManager.LoadObjectBySaveItem<TestSaveData>(saveItem);
            if (saveData == null) return "";
            return saveData.StrName;
        });

        foreach (var saveItem in SaveItems) Debug.Log(saveItem.SaveID);
    }

    [Serializable]
    private class TestSaveData
    {
        public string StrName = "lisi";
    }
}