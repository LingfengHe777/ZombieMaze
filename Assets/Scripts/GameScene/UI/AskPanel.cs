using UnityEngine.Events;
using UnityEngine.UI;

public class AskPanel : BasePanel
{
    public Text textAsk;
    public Button btnCancel;
    public Button btnOK;

    private UnityAction onOKAction;
    private UnityAction onCancelAction;

    public override void Init()
    {
        btnCancel.onClick.AddListener(() =>
        {
            onCancelAction?.Invoke();
            UIManager.Instance.HidePanel<AskPanel>();
        });
        btnOK.onClick.AddListener(() =>
        {
            onOKAction?.Invoke();
            UIManager.Instance.HidePanel<AskPanel>();
        });
    }

    public void ChangeAsk(string ask, UnityAction ok = null, UnityAction cancel = null)
    {
        this.onOKAction = ok;
        this.onCancelAction = cancel;
        textAsk.text = ask;
    }
}
