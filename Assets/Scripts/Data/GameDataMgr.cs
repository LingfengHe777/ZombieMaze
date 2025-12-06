using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏数据管理类
/// </summary>
public class GameDataMgr
{
    private static GameDataMgr instance = new();
    public static GameDataMgr Instance => instance;

    //音乐数据 存档 统一管理所有音乐相关的数据
    public MusicData musicData;

    //玩家数据 存档
    public PlayerData playerData;

    //角色信息列表 存档
    public List<RoleInfo> roleInfoList;

    //开始游戏时 玩家选择的角色
    public RoleInfo gameRole;

    //场景信息列表 存档
    public List<SceneInfo> sceneInfoList;

    //僵尸怪兽信息列表 存档
    public List<ZombieInfo> zombieInfos;

    //机器人信息列表 存档
    public List<BotInfo> botInfos;

    //构造函数
    private GameDataMgr()
    {
        //Json读取音乐数据 存档
        //若不存在或初始读取 则默认为MusicData初始值
        musicData = JsonMgr.Instance.LoadData<MusicData>("MusicData");

        playerData = JsonMgr.Instance.LoadData<PlayerData>("PlayerData");

        roleInfoList = JsonMgr.Instance.LoadData<List<RoleInfo>>("RoleInfo");

        sceneInfoList = JsonMgr.Instance.LoadData<List<SceneInfo>>("SceneInfo");

        zombieInfos = JsonMgr.Instance.LoadData<List<ZombieInfo>>("ZombieInfo");

        botInfos = JsonMgr.Instance.LoadData<List<BotInfo>>("BotInfo");
    }

    /// <summary>
    /// 存储 音乐数据 方法
    /// </summary>
    public void SaveMusicData()
    {
        JsonMgr.Instance.SaveData(musicData, "MusicData");
    }

    /// <summary>
    /// 存储 玩家数据 方法
    /// </summary>
    public void SavePlayerData()
    {
        JsonMgr.Instance.SaveData(playerData, "PlayerData");
    }

    /// <summary>
    /// 调用播放音效
    /// </summary>
    /// <param name="res">动态加载地址</param>
    public void PlayAudio(string res)
    {
        GameObject audioObj = new();
        AudioSource audioSource = audioObj.AddComponent<AudioSource>();
        audioSource.clip = Resources.Load<AudioClip>("Music/" + res);
        audioSource.volume = musicData.audioValue;
        audioSource.mute = !musicData.audio;

        audioSource.Play();

        GameObject.Destroy(audioObj, 1);
    }
}
