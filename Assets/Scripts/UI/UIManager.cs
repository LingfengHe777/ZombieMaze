using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    //单例模式
    private static UIManager instance = new();
    public static UIManager Instance => instance;

    //字典容器 存储面板信息
    //字典内只存储目前正在显示的面板
    //未显示的面板和已经被隐藏的面板会被移出字典
    private Dictionary<string, BasePanel> panelDic = new();

    //Canvas变量
    private Transform canvasTrans;

    //构造函数
    private UIManager()
    {
        //实例化Canvas预设体
        GameObject canvas = GameObject.Instantiate(Resources.Load<GameObject>("UI/Canvas"));
        //变量存储
        canvasTrans = canvas.transform;
        //过场景不移除Canvas预设体
        GameObject.DontDestroyOnLoad(canvas);
    }

    //显示面板
    public T ShowPanel<T>()where T : BasePanel
    {
        //根据调用类型 获取面板名
        string panelName = typeof(T).Name;

        //判断面板名是否已经存在于字典
        if (panelDic.ContainsKey(panelName))
        {
            //若已经存在 说明已显示在页面 则直接返回面板 无需后续操作
            return panelDic[panelName] as T;
        }

        //正常流程：实例化面板预设体
        GameObject panelObj = GameObject.Instantiate(Resources.Load<GameObject>("UI/" + panelName));
        //放置面板的位置
        //构造函数中 已经创建了可供放置面板的Canvas
        panelObj.transform.SetParent(canvasTrans, false);
        //获取预设体上挂载的脚本
        T panel = panelObj.GetComponent<T>();
        //正在显示的面板需要添加到字典中
        panelDic.Add(panelName, panel);
        //控制面板的淡入
        panel.ShowMe();
        return panel;
    }

    //隐藏面板
    //isFade:是否需要使用淡入淡出效果来隐藏面板
    public void HidePanel<T>(bool isFade = true)where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            if (isFade)
            {
                //淡出隐藏
                panelDic[panelName].HideMe(() =>
                {
                    //这段逻辑必须写成事件，以保证面板淡出完成后再删除
                    GameObject.Destroy(panelDic[panelName].gameObject);
                    panelDic.Remove(panelName);
                });
            }
            else
            {
                //直接删除以隐藏面板
                GameObject.Destroy(panelDic[panelName].gameObject);
                panelDic.Remove(panelName);
            }
            
        }
    }

    //获取面板
    public T GetPanel<T>()where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            return panelDic[panelName] as T;
        }
        else
        {
            return null;
        }
    }
}