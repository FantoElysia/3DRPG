using UnityEngine;

public class Equipment
{
    public EquipmentInfo info;
    public bool isEquip;
    public int attackBuffValue;
    public Sprite icon;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="ei">装备信息</param>
    /// <param name="equip">是否装备</param>
    /// <param name="attackBuff">攻击Buff</param>
    /// <param name="iconImage">图片</param>
    public Equipment(EquipmentInfo ei,bool equip,int attackBuff,Sprite iconImage)
    {
        info = ei;
        isEquip = equip;
        attackBuffValue = attackBuff;
        icon = iconImage;
    }

    
}

public struct EquipmentInfo
{
    public int equipmentID;
    public string name;
    public int rareLevel;
    public int currentCount;
    public int maxCount;
}


