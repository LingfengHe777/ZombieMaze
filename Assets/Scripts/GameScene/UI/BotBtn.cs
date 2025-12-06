using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BotBtn : MonoBehaviour
{
    public Text textBot;
    public Text textMoney;
    public Image imgBot;

    public void Init(int id, string input)
    {
        BotInfo botInfo = GameDataMgr.Instance.botInfos[id - 1];
        imgBot.sprite = Resources.Load<Sprite>(botInfo.imgRes);
        textMoney.text = "$" + botInfo.money;
        textBot.text = input;
    }

    void Start()
    {

    }


    void Update()
    {
        
    }
}
