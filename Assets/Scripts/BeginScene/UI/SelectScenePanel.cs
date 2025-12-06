using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectScenePanel : BasePanel
{
    public Image imgScene;
    public Text textSceneName;
    public Text textSceneSummary;
    public Button btnReturn;
    public Button btnBegin;
    public Button btnLeft;
    public Button btnRight;

    private SceneInfo nowSceneInfo;
    private int index = 0;

    public override void Init()
    {
        ChangeSceneInfo();
        //返回按钮
        btnReturn.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<SelectScenePanel>();
            UIManager.Instance.ShowPanel<ChoosePanel>();
        });

        //开始按钮
        btnBegin.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<SelectScenePanel>();
            //异步加载
            AsyncOperation ao = SceneManager.LoadSceneAsync(nowSceneInfo.sceneName);
            ao.completed += (v) =>
            {
                GameLevelMgr.Instance.InitInfo(nowSceneInfo);
            };
        });

        //左滑按钮
        btnLeft.onClick.AddListener(() =>
        {
            --index;
            if (index < 0)
                index = GameDataMgr.Instance.sceneInfoList.Count - 1;
            ChangeSceneInfo();
        });

        //右滑按钮
        btnRight.onClick.AddListener(() =>
        {
            ++index;
            if (index > GameDataMgr.Instance.sceneInfoList.Count - 1)
                index = 0;
            ChangeSceneInfo();
        });
    }

    /// <summary>
    /// 更新面板信息 方法
    /// </summary>
    public void ChangeSceneInfo()
    {
        nowSceneInfo = GameDataMgr.Instance.sceneInfoList[index];
        imgScene.sprite = Resources.Load<Sprite>(nowSceneInfo.imgRes);
        textSceneName.text = nowSceneInfo.name;
        textSceneSummary.text = nowSceneInfo.summary;
    }
}
