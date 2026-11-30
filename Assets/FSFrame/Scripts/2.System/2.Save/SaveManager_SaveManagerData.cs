using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FSFrame
{
    public static partial class SaveManager
    {
        private static SaveManagerData saveManagerData = new();

        private static void InitSaveManagerData()
        {
            saveManagerData = LoadObjectByFile<SaveManagerData>(saveDirpath + "/SaveManagerData");
            if (saveManagerData == null)
            {
                saveManagerData = new SaveManagerData();
                SaveSaveMangerData();
            }
        }

        public static void SaveSaveMangerData()
        {
            SaveObjectToFile(saveManagerData, saveDirpath + "/SaveManagerData");
        }

        public static SaveItem GetSaveItem(int saveID)
        {
            for (var i = 0; i < saveManagerData.saveItemList.Count; i++)
                if (saveManagerData.saveItemList[i].SaveID == saveID)
                    return saveManagerData.saveItemList[i];

            return null;
        }

        public static SaveItem CreateSaveItem() => CreateSaveItem(null);

        public static SaveItem CreateSaveItem(string displayName)
        {
            var saveItem = new SaveItem(saveManagerData.currID, DateTime.Now) { DisplayName = displayName };
            saveManagerData.saveItemList.Add(saveItem);
            saveManagerData.currID++;
            SaveSaveMangerData();
            return saveItem;
        }

        public static void DeleteSaveItem(int saveID)
        {
            var saveDir = GetSaveItemSavePath(saveID);
            // 如果路径存在 递归删除文件
            if (saveDir != null) Directory.Delete(saveDir, true);
            saveManagerData.saveItemList.Remove(GetSaveItem(saveID));
            RemoveCache(saveID);
            SaveSaveMangerData();
        }

        public static void DeleteSaveItem(SaveItem saveItem)
        {
            var saveDir = GetSaveItemSavePath(saveItem.SaveID);
            // 如果路径存在 递归删除文件
            if (saveDir != null) Directory.Delete(saveDir, true);
            saveManagerData.saveItemList.Remove(saveItem);
            RemoveCache(saveItem.SaveID);
            SaveSaveMangerData();
        }

        // 最新在最后
        public static List<SaveItem> GetSaveItemList()
        {
            return saveManagerData.saveItemList;
        }

        // 最新在最前面
        public static List<SaveItem> GetSaveItemListByCreateTime()
        {
            var count = saveManagerData.saveItemList.Count;
            var saveItems = new List<SaveItem>(count);
            for (var i = 0; i < count; i++) saveItems[i] = saveManagerData.saveItemList[count - i - 1];

            return saveItems;
        }

        // 最新更新的在最前面
        public static List<SaveItem> GetSaveItemListByUpdateTime()
        {
            var count = saveManagerData.saveItemList.Count;
            var saveItems = new List<SaveItem>(count);
            for (var i = 0; i < count; i++) saveItems.Add(saveManagerData.saveItemList[i]);

            var orderBy = new OrderByUpdateTimeComparer();
            saveItems.Sort(orderBy);
            return saveItems;
        }

        public static List<SaveItem> GetAllSaveItemList<T>(Func<SaveItem, T> orderFunc, bool isDescending = false)
        {
            if (isDescending) return saveManagerData.saveItemList.OrderByDescending(orderFunc).ToList();

            return saveManagerData.saveItemList.OrderBy(orderFunc).ToList();
        }

        [Serializable]
        private class SaveManagerData
        {
            public int currID;

            // 存档没有很多所以无所谓了
            public List<SaveItem> saveItemList = new();
        }

        // 大的在前面，意味着新的在前面
        private class OrderByUpdateTimeComparer : IComparer<SaveItem>
        {
            public int Compare(SaveItem x, SaveItem y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (y is null) return -1;
                if (x is null) return 1;
                return -x.LastSaveTime.CompareTo(y.LastSaveTime);
            }
        }
    }
}
