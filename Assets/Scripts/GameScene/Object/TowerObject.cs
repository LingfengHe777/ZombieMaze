using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 守护塔控制脚本
/// 1.血量更新与受伤
/// 2.位置信息
/// </summary>
public class TowerObject : MonoBehaviour
{
    private float hp;
    private float hpMax;

    private bool isDead = false;

    private static TowerObject instance;
    public static TowerObject Instance => instance;

    void Awake()
    {
        instance = this;    
    }

    //血量更新
    public void UpdateTowerHP(float hp, float hpMax)
    {
        this.hp = hp;
        this.hpMax = hpMax;

        //更新面板血量UI
        UIManager.Instance.GetPanel<GamePanel>().UpdateHP(hp, hpMax);
    }

    //受伤
    public void TowerWound(float dmg)
    {
        if (isDead)
            return;

        hp -= dmg;
        if (hp <= 0)
        {
            hp = 0;
            isDead = true;
            //游戏结束
            GameLevelMgr.Instance.GameOver(false);
        }
        UpdateTowerHP(hp, hpMax);
    }

    private void OnDestroy()
    {
        instance = null;
    }
}
