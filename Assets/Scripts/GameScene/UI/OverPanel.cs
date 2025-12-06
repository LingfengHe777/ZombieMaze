using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OverPanel : BasePanel
{
    public Text textGrade;
    public Text textGold;
    public Button btnOK;

    public override void ShowMe()
    {
        base.ShowMe();
        //解锁鼠标
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public override void Init()
    {
        btnOK.onClick.AddListener(() =>
        {
            //关闭游戏结束面板
            UIManager.Instance.HidePanel<OverPanel>();
            //切换回主页面
            SceneManager.LoadSceneAsync("BeginScene");
            //打开开始面板
            UIManager.Instance.ShowPanel<BeginPanel>();
        });
    }

    //更改结束页面结果的方法
    public void Init(bool grade, int gold)
    {
        if (grade == true)
            textGrade.text = "Victory";
        else
            textGrade.text = "Lose";

        textGold.text = "获取金币： $" + gold;
        //将游戏中获得的金币添加到数据类中
        GameDataMgr.Instance.playerData.haveMoney += gold;
        GameDataMgr.Instance.SavePlayerData();
    }
}
