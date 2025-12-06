using UnityEngine;
using UnityEngine.Events;

//面板基类
public abstract class BasePanel : MonoBehaviour
{
    //面板的淡入淡出
    private CanvasGroup canvasGroup;
    //淡入淡出的速度
    private float alphaSpeed = 10;
    //面板是否需要显示
    public bool isShow = false;
    //隐藏面板后的委托函数
    private UnityAction hideCallBack = null;
    protected virtual void Awake()
    {
        //获取挂载的CanvasGroup脚本
        canvasGroup = this.GetComponent<CanvasGroup>();
        //如果没有这个脚本 就创建它
        if (canvasGroup == null)
        {
            canvasGroup = this.gameObject.AddComponent<CanvasGroup>();
        }
        //初始全透明 避免闪烁
        canvasGroup.alpha = 0;
    }
    protected virtual void Start()
    {
        //Start()中调用初始化的面板控件事件
        Init();
    }

    //继承面板的子类必须在此处初始化面板控件事件
    public abstract void Init();

    //显示自己
    public virtual void ShowMe()
    {
        //先把面板设置为隐藏状态
        canvasGroup.alpha = 0;
        //面板需要显示
        isShow = true;
    }
    
    //隐藏自己
    public virtual void HideMe(UnityAction callBack)
    {
        //先把面板设置为显示状态
        canvasGroup.alpha = 1;
        //面板不需要显示
        isShow = false;
        //委托函数赋值
        hideCallBack = callBack;
    }

    protected virtual void Update()
    {
        //如果面板需要显示，且目前面板没有完全显示
        if (isShow && canvasGroup.alpha != 1)
        {
            canvasGroup.alpha += alphaSpeed * Time.unscaledDeltaTime;
            //如果面板的透明度已经完全显示，透明度置1
            if (canvasGroup.alpha >= 1)
            {
                canvasGroup.alpha = 1;
            }
        }
        //如果面板不需要显示，且目前面板没有完全隐藏
        if (!isShow && canvasGroup.alpha != 0)
        {
            canvasGroup.alpha -= alphaSpeed * Time.unscaledDeltaTime;
            //如果面板的透明度已经完全隐藏，透明度置0
            if (canvasGroup.alpha <= 0)
            {
                canvasGroup.alpha = 0;
                hideCallBack?.Invoke();
            }
        }
    }
}
