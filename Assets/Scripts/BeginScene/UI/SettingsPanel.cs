using UnityEngine.UI;

public class SettingsPanel : BasePanel
{
    public Button btnExit;
    public Toggle togMusic;
    public Toggle togAudio;
    public Slider sliderMusic;
    public Slider sliderAudio;
    
    public override void Init()
    {
        //初始化控件状态
        MusicData musicData = GameDataMgr.Instance.musicData;
        togMusic.isOn = musicData.music;
        togAudio.isOn = musicData.audio;
        sliderMusic.value = musicData.musicValue;
        sliderAudio.value = musicData.audioValue;

        btnExit.onClick.AddListener(() =>
        {
            //隐藏自己
            UIManager.Instance.HidePanel<SettingsPanel>();

            //将管理器信息 通过Json存入硬盘
            GameDataMgr.Instance.SaveMusicData();
        });

        togMusic.onValueChanged.AddListener((v) =>
        {
            //设置音乐开关
            BKMusic.Instance.SetIsOpen(v);
            //将音乐开关信息 写入管理器
            GameDataMgr.Instance.musicData.music = v;
        });
        
        togAudio.onValueChanged.AddListener((v) =>
        {
            GameDataMgr.Instance.musicData.audio = v;
        });

        sliderMusic.onValueChanged.AddListener((v) =>
        {
            //设置音乐大小
            BKMusic.Instance.ChangeValue(v);
            //将音乐大小信息 写入管理器
            GameDataMgr.Instance.musicData.musicValue = v;
        });
        
        sliderAudio.onValueChanged.AddListener((v) =>
        {
            GameDataMgr.Instance.musicData.audioValue = v;
        });
    }
}
