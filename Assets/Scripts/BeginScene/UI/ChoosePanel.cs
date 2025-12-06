using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 玩家选择角色面板
/// </summary>
public class ChoosePanel : BasePanel
{
    public Text textGold;
    public Text textName;
    public Text textMoney;
    public Button btnLeft;
    public Button btnRight;
    public Button btnReturn;
    public Button btnBegin;
    public Button btnMoney;

    //角色摆放位置
    private Transform rolePos;

    //当前展示的角色
    private GameObject nowRole;
    //当前展示的角色信息
    private RoleInfo nowRoleInfo;
    //当前展示的角色 在列表中的索引
    private int index = 0;
    public override void Init()
    {        
        //得到角色展示的摆放位置
        rolePos = GameObject.Find("RolePos").transform;
        //更新玩家金币数量
        textGold.text = GameDataMgr.Instance.playerData.haveMoney.ToString();
        //调用角色更新展示 方法
        ChangeRole();

        //返回按钮
        btnReturn.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<ChoosePanel>();
            Camera.main.GetComponent<CameraAnimator>().TurnRight(() =>
            {
                UIManager.Instance.ShowPanel<BeginPanel>();
            });
            GameDataMgr.Instance.SavePlayerData();
        });

        //开始按钮
        btnBegin.onClick.AddListener(() =>
        {
            if (textMoney.text == "free" || textMoney.text == "unlocked")
            {
                GameDataMgr.Instance.gameRole = nowRoleInfo;
                //面板切换
                UIManager.Instance.HidePanel<ChoosePanel>();
                UIManager.Instance.ShowPanel<SelectScenePanel>();                         
            }
            else
            {
                UIManager.Instance.ShowPanel<TipsPanel>().ChangeTips("未拥有该角色");
            }           
        });

        //左滑按钮
        btnLeft.onClick.AddListener(() =>
        {
            --index;
            if (index < 0)
                index = GameDataMgr.Instance.roleInfoList.Count - 1;
            ChangeRole();
        });

        //右滑按钮
        btnRight.onClick.AddListener(() =>
        {
            ++index;
            if (index > GameDataMgr.Instance.roleInfoList.Count - 1)
                index = 0;
            ChangeRole();
        });

        //解锁按钮（同时用来展示角色状态）
        btnMoney.onClick.AddListener(() =>
        {
            PlayerData data = GameDataMgr.Instance.playerData;
            if (data.haveMoney >= nowRoleInfo.lockMoney)
            {
                //提示面板 显示解锁
                UIManager.Instance.ShowPanel<TipsPanel>().ChangeTips("购买成功！");

                //更新按钮 提示已解锁
                data.haveMoney -= nowRoleInfo.lockMoney;
                textGold.text = data.haveMoney.ToString();

                data.buyHero.Add(nowRoleInfo.id);
                UpdateLockButton();              

                //存储玩家游戏数据
                GameDataMgr.Instance.SavePlayerData();
            }
            else
            {
                //提示面板 金币不足无法解锁
                UIManager.Instance.ShowPanel<TipsPanel>().ChangeTips("金币不足");
            }
        });
    }

    /// <summary>
    /// 更新面板角色展示 方法
    /// </summary>
    private void ChangeRole()
    {
        if (nowRole != null)
        {
            Destroy(nowRole);
            nowRole = null;
        }
        nowRoleInfo = GameDataMgr.Instance.roleInfoList[index];
        nowRole = GameObject.Instantiate(Resources.Load<GameObject>(nowRoleInfo.res), rolePos.position, rolePos.rotation);
        Destroy(nowRole.GetComponent<PlayerObject>());
        textName.text = nowRoleInfo.tips;
        UpdateLockButton();
    }
    /// <summary>
    /// 更新解锁按钮 方法
    /// </summary>
    private void UpdateLockButton()
    {
        //用于选择角色面板一开始就调用了ChangeRole方法，因此nowRoleInfo已经有值存在
        //若为0 则表示免费，封闭按钮
        //若PlayerData的buyHero列表中已存在 则表示已解锁，封闭按钮
        //否则 展示角色的价格
        if (nowRoleInfo.lockMoney == 0)
        {
            textMoney.text = "free";
            btnMoney.GetComponent<Button>().enabled = false;
        }
        else if (GameDataMgr.Instance.playerData.buyHero.Contains(nowRoleInfo.id))
        {
            textMoney.text = "unlocked";
            btnMoney.GetComponent<Button>().enabled = false;
        }
        else
        {
            textMoney.text = "$" + nowRoleInfo.lockMoney;
            btnMoney.GetComponent<Button>().enabled = true;
        }
    }

    /// <summary>
    /// 因此面板时 把面板上的展示角色完全删除
    /// </summary>
    /// <param name="callBack"></param>
    public override void HideMe(UnityAction callBack)
    {
        base.HideMe(callBack);
        if (nowRole != null)
        {
            DestroyImmediate(nowRole);
            nowRole = null;
        }
    }
}
