using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 机器人出生点脚本
/// </summary>
public class BotPos : MonoBehaviour
{
    //关联的机器人对象
    private GameObject nowBotObj = null;
    //关联的机器人信息
    public BotInfo nowBotInfo = null;
    //一开始可以建造的三个基础机器人
    public List<int> botIDs;

    /// <summary>
    /// 建造机器人逻辑
    /// </summary>
    /// <param name="id"></param>
    public void BuildBot(int id)
    {
        //从存储文件中获取机器人对应id的信息
        BotInfo info = GameDataMgr.Instance.botInfos[id - 1];
        //金钱不足
        if (info.money > GameLevelMgr.Instance.playerObject.money)
        {
            //可以写一个提示信息面板
            return;
        }
        //扣钱
        GameLevelMgr.Instance.playerObject.AddMoney(-info.money);
        //建造机器人
        if (nowBotObj != null)
        {
            //当前出生点已经存在机器人
            //先删除机器人
            Destroy(nowBotObj);
            nowBotObj = null;
        }
        //建造机器人
        nowBotObj = Instantiate(Resources.Load<GameObject>(info.res), this.transform.position, Quaternion.identity);
        //初始化机器人
        nowBotObj.GetComponent<BotObject>().Init(info);
        //更新当前关联出生点的机器人信息
        nowBotInfo = info;
        //建造完毕后 再次更新对应面板
        if (nowBotInfo.nextLev != 0)
        {
            //还存在下一级机器人 更新面板
            UIManager.Instance.GetPanel<GamePanel>().ChangeBot(this);
        }
        else
        {
            //已经达到顶级 面板隐藏
            UIManager.Instance.GetPanel<GamePanel>().botTrans.gameObject.SetActive(false);
        }
    }

    //碰撞玩家
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            //已经是最顶级的机器人 无需更新面板
            if (nowBotInfo != null && nowBotInfo.nextLev == 0)
                return;
            //更新面板
            UIManager.Instance.GetPanel<GamePanel>().ChangeBot(this);
            //允许进行数字键检测来建造机器人
            UIManager.Instance.GetPanel<GamePanel>().checkInput = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            //隐藏面板
            UIManager.Instance.GetPanel<GamePanel>().botTrans.gameObject.SetActive(false);
            //关闭数字键检测
            UIManager.Instance.GetPanel<GamePanel>().checkInput = false;
        }
    }
}
