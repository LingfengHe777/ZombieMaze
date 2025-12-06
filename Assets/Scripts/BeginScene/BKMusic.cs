using UnityEngine;

public class BKMusic : MonoBehaviour
{
    //外部可通过单例控制背景音乐的开关与大小
    private static BKMusic instance;
    public static BKMusic Instance => instance;

    private AudioSource bkMusic;
    void Awake()
    {
        //由于该类继承了MonoBehaviour，因此无法new一个BKMusic
        //所以在此处Awake生命周期函数中确认唯一的单例对象
        instance = this;
        bkMusic = this.GetComponent<AudioSource>();

        //获取硬盘中的背景音乐数据 并根据数据初始化游戏
        MusicData data = GameDataMgr.Instance.musicData;
        SetIsOpen(data.music);
        ChangeValue(data.musicValue);
    }

    //背景音乐开关 方法
    public void SetIsOpen(bool isOpen)
    {
        bkMusic.mute = !isOpen;
    }

    //背景音乐大小 方法
    public void ChangeValue(float v)
    {
        bkMusic.volume = v;
    }
}
