using System.Collections.Generic;
using UnityEngine;

public class BagManager 
{
    /// <summary>
    /// 玩家背包（装备）
    /// </summary>
    private List<Equipment> equipmentList = new List<Equipment>();

    /// <summary>
    /// 获得并添加装备物品
    /// </summary>
    /// <param name="e">装备物品名称</param>
    /// <param name="count">获得数量</param>
    public void AddEquipment(Equipment e,int count)
    {
        Equipment judgeEquipment = equipmentList.Find(item => item.info.name == e.info.name);
        if (judgeEquipment != null)
        {
            judgeEquipment.info.currentCount += count;
            judgeEquipment.info.currentCount = Mathf.Min(judgeEquipment.info.currentCount, judgeEquipment.info.maxCount);
        }
        else
        {
            e.info.currentCount += count;
            e.info.currentCount = Mathf.Min(e.info.currentCount, e.info.maxCount);
            equipmentList.Add(e);
        }
    }
    /// <summary>
    /// 使用并减少装备物品
    /// </summary>
    /// <param name="name">装备名称</param>
    /// <param name="count">使用数量</param>
    public void RemoveEquipment(string name,int count)
    {
        Equipment judgeEquipment = equipmentList.Find(item => item.info.name == name);
        if (judgeEquipment != null&&judgeEquipment.info.currentCount>=count)
        {
            judgeEquipment.info.currentCount -= count;
            if (judgeEquipment.info.currentCount <= 0)
            {
                equipmentList.Remove(judgeEquipment);
            }
        }
        else if (judgeEquipment.info.currentCount<count)
        {
            Debug.Log(name + "数量不足");
        }
        else
        {
            Debug.Log("没有" + name + "物品");
        }

    }
    /// <summary>
    /// 设置指定装备的装备状态
    /// </summary>
    /// <param name="equipmentID">指定ID</param>
    /// <param name="equip">是否已经装备</param>
    public void SetEquipmentState(int equipmentID,bool equip)
    {
        Equipment e = equipmentList.Find(item => item.info.equipmentID == equipmentID);
        if (e==null)
        {
            Debug.Log("未拥有指定装备:"+equipmentID.ToString());
            return;
        }
        e.isEquip = equip;
    }
    /// <summary>
    /// 获取当前装备总数
    /// </summary>
    /// <returns></returns>
    public int GetCount()
    {
        return equipmentList.Count;
    }
    /// <summary>
    /// 根据指定ID获取背包中的装备物品
    /// </summary>
    /// <param name="id">指定ID</param>
    /// <returns></returns>
    public Equipment GetEquipmentWithID(int id)
    {
        if (equipmentList.Find(item=>item.info.equipmentID==id)!=null)
        {
            return equipmentList.Find(item => item.info.equipmentID == id);
        }
        else
        {
            Debug.Log("未拥有指定装备:"+id.ToString());
            return null;
        }
    }
    /// <summary>
    /// 获取制定装备数量
    /// </summary>
    /// <param name="id">装备ID</param>
    /// <returns></returns>
    public int GetEquipmentCount(int id)
    {
        Equipment e = equipmentList.Find(item => item.info.equipmentID == id);
        if (e==null)
        {
            Debug.Log(id + "号ID装备未持有");
            return 0;
        }
        return e.info.currentCount;
    }
    /// <summary>
    /// 根据稀有度排列获取背包中的所有装备ID
    /// </summary>
    /// <returns></returns>
    public int[] GetItemIDsUnderRareLevel()
    {
        int[] results = new int[equipmentList.Count];
        for (int i = 0; i < equipmentList.Count; i++)
        {
            int rarestID = equipmentList[i].info.equipmentID;
            for (int j = i; j < equipmentList.Count; j++)
            {
                if (equipmentList[j].info.rareLevel>=equipmentList[i].info.rareLevel)
                {
                    rarestID = equipmentList[j].info.equipmentID;
                }
            }
            results[i] = rarestID;
        }
        return results;
    }
    /// <summary>
    /// 判断当前是否有指定装备
    /// </summary>
    /// <param name="id">指定ID</param>
    /// <returns></returns>
    public bool HasItem(int id)
    {
        return equipmentList.Find(item => item.info.equipmentID == id) != null;
    }

}
