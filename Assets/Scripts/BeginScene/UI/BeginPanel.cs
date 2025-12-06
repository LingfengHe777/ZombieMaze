using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class BeginPanel : BasePanel
{
    public Button btnBegin;
    public Button btnSettings;
    public Button btnAbout;
    public Button btnExit;
    public override void Init()
    {

        //开始按钮事件监听
        btnBegin.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<BeginPanel>();
            //旋转摄像机
            Camera.main.GetComponent<CameraAnimator>().TurnLeft(() =>
            {
                UIManager.Instance.ShowPanel<ChoosePanel>();
            });          
        });
        //设置按钮事件监听
        btnSettings.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPanel<SettingsPanel>();
        });
        //关于按钮事件监听
        btnAbout.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPanel<TipsPanel>().ChangeTips("这是一款丧尸类塔防游戏，拿起武器，站至终章(◑‿◐)");
        });
        //退出按钮事件监听
        btnExit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
