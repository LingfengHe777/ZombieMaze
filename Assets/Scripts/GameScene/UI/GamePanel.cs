using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamePanel : BasePanel
{
    public Image imgHP;
    public Text textHP;

    public Text textRounds;
    public Text textGold;

    public Transform botTrans;

    public List<BotBtn> botList = new();

    private BotPos nowBotPos;

    public bool checkInput = false;

    public override void Init()
    {       
        botTrans.gameObject.SetActive(false);

        //锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>
    /// 更新血量数值和血量条API
    /// </summary>
    /// <param name="hp">当前血量</param>
    /// <param name="hpMax">最大血量</param>
    public void UpdateHP(float hp, float hpMax)
    {
        //血量数值显示
        textHP.text = hp + "/" + hpMax;
        //血量条显示（图片filled模式）
        imgHP.fillAmount = hp / hpMax;
    }

    /// <summary>
    /// 更新轮次API
    /// </summary>
    /// <param name="nowRound">当前轮次</param>
    /// <param name="maxRound">最大轮次</param>
    public void UpdateRounds(int nowRound, int maxRound)
    {
        textRounds.text = nowRound + "/" + maxRound;
    }

    /// <summary>
    /// 更新金币数量API
    /// </summary>
    /// <param name="money">当局游戏获得的金币</param>
    public void ChangeGold(int money)
    {
        textGold.text = money.ToString();
    }

    protected override void Update()
    {
        base.Update();
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;

            UIManager.Instance.ShowPanel<AskPanel>().ChangeAsk("请确认是否退出？", () =>
            {
                AsyncOperation ao = SceneManager.LoadSceneAsync("BeginScene");
                ao.completed += (v) =>
                {
                    UIManager.Instance.HidePanel<GamePanel>();
                    Time.timeScale = 1;
                };
            },
            () =>
            {
                Time.timeScale = 1;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            });
            //开启协程
            StartCoroutine(DelayPause());
        }

        if (!checkInput)
            return;

        //机器人出生点没有机器人
        if (nowBotPos.nowBotInfo == null)
        {
            //按下数字键1
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                nowBotPos.BuildBot(nowBotPos.botIDs[0]);
            }
            //按下数字键2
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                nowBotPos.BuildBot(nowBotPos.botIDs[1]);
            }
            //按下数字键3
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                nowBotPos.BuildBot(nowBotPos.botIDs[2]);
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                nowBotPos.BuildBot(nowBotPos.nowBotInfo.nextLev);
            }
        }
    }

    //暂停协程
    IEnumerator DelayPause()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        Time.timeScale = 0;
    }

    /// <summary>
    /// 更新UI界面的机器人控件
    /// </summary>
    /// <param name="info">传入的机器人信息</param>
    public void ChangeBot(BotPos botPos)
    {
        //得到机器人出生点信息
        nowBotPos = botPos;

        botTrans.gameObject.SetActive(true);
        //若面板中的机器人信息为空 则更新面板信息
        if (nowBotPos.nowBotInfo == null)
        {
            for (int i = 0; i < botList.Count; i++)
            {
                botList[i].gameObject.SetActive(true);
                botList[i].Init(nowBotPos.botIDs[i], "数字键" + (i + 1));
            }
        }
        //若已经存在机器人 则进入升级机器人面板 逻辑
        else
        {
            for (int i = 0; i < botList.Count; i++)
            {
                botList[i].gameObject.SetActive(false);
            }
            botList[1].gameObject.SetActive(true);
            botList[1].Init(nowBotPos.nowBotInfo.nextLev, "空格键");
        }
    }
}