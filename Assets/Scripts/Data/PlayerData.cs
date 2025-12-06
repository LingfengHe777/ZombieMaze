using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家游戏内部数据
/// </summary>
public class PlayerData
{
    //玩家金币数量
    public int haveMoney = 300;
    //玩家已经拥有的角色 列表存储
    public List<int> buyHero = new();
}
