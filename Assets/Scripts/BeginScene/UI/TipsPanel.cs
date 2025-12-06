using UnityEngine.UI;

public class TipsPanel : BasePanel
{
    public Text textTips;
    public Button btnOK;
    public override void Init()
    {
        btnOK.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<TipsPanel>();
        });
    }

    public void ChangeTips(string tips)
    {
        textTips.text = tips;
    }
}
