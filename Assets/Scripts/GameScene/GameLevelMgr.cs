using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLevelMgr
{
    private static GameLevelMgr instance = new();
    public static GameLevelMgr Instance => instance;


    public PlayerObject playerObject;
    public SceneInfo sceneInfo;

    //当前波次和最大波次 用于被ZombiePos调用赋值 并进行判断
    public int currentWave;
    public int maxWave;
    //是否所有波次出怪完成 用于判断游戏胜利
    public bool allWavesFinished = false;

    private int zombieNum;
    private GameLevelMgr()
    {

    }

    public void InitInfo(SceneInfo info)
    {
        sceneInfo = info;
        //GamePanel显示
        UIManager.Instance.ShowPanel<GamePanel>();
        
        //玩家创建
        RoleInfo roleInfo = GameDataMgr.Instance.gameRole;
        Transform playerPos = GameObject.Find("PlayerPos").transform;
        GameObject obj = GameObject.Instantiate(Resources.Load<GameObject>(roleInfo.res), playerPos.position, playerPos.rotation);

        //玩家初始化
        playerObject = obj.GetComponent<PlayerObject>();
        //玩家攻击值和场景初始金币
        playerObject.InitPlayerIfo(roleInfo.atk, info.sceneGold, roleInfo.hitEff);
        UIManager.Instance.GetPanel<GamePanel>().UpdateRounds(1, info.maxRound);

        //摄像机看向角色
        Camera.main.GetComponent<CameraMove>().SetPlayer(obj.transform);

        //初始化守护塔血量
        TowerObject.Instance.UpdateTowerHP(info.towerHP, info.towerHP);
    }

    /// <summary>
    /// 僵尸计数器 获取场景中僵尸的数量
    /// </summary>
    /// <param name="num">传入该参数加减计数器</param>
    public void ChangeZombieNum(int num)
    {
        zombieNum += num;

        // 调用统一检查
        CheckWin();
    }

    /// <summary>
    /// 游戏结束
    /// </summary>
    public void GameOver(bool isWin)
    {
        UIManager.Instance.HidePanel<GamePanel>();

        if (isWin)
        {
            Debug.Log("游戏成功");
            UIManager.Instance.ShowPanel<OverPanel>().Init(true, playerObject.money);
        }
        else
        {
            Debug.Log("游戏失败");
            UIManager.Instance.ShowPanel<OverPanel>().Init(false, playerObject.money / 2);
        }
        currentWave = 0;
        zombieNum = 0;
        playerObject.animator.enabled = false;
        playerObject.enabled = false;
        Camera.main.GetComponent<CameraMove>().enabled = false;
    }

    public void CheckWin()
    {
        if (allWavesFinished && zombieNum <= 0)
        {
            GameOver(true);
        }
    }
}
