using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 出怪点脚本
/// </summary>
public class ZombiePos : MonoBehaviour
{
    //普通僵尸列表
    public List<int> normalIDs;

    //进阶僵尸列表
    public List<int> advancedIDs;

    //精英僵尸列表
    public List<int> eliteIDs;

    //波次控制
    private int maxWave;
    public float firstWaveDelay;
    public float spawnInterval;
    public float waveInterval;

    //怪物数量曲线控制
    public int baseCount;
    public float growthRate;

    private int currentWave;


    void Start()
    {
        currentWave = 0;
        growthRate = 1.25f;
        //获取该场景最大波数
        maxWave = GameLevelMgr.Instance.sceneInfo.maxRound;
        //开启出怪
        StartCoroutine(WaveProcess());
    }

    /// <summary>
    /// 启动出怪流程
    /// </summary>
    public void StartZombieWaves()
    {
        StartCoroutine(WaveProcess());
    }

    /// <summary>
    /// 控制轮次出怪协程
    /// </summary>
    private IEnumerator WaveProcess()
    {
        yield return new WaitForSeconds(firstWaveDelay);

        while (currentWave < maxWave)
        {
            currentWave++;
            UIManager.Instance.GetPanel<GamePanel>().UpdateRounds(currentWave, maxWave);

            //计算总怪物数量
            int totalCount = Mathf.RoundToInt(baseCount * Mathf.Pow(growthRate, currentWave - 1));

            //计算各类型僵尸的比例
            //精英僵尸比例
            float eliteRate = Mathf.Clamp((currentWave - 3) * 0.05f, 0f, 0.25f);
            //进阶僵尸比例
            float advancedRate = Mathf.Clamp((currentWave - 1) * 0.1f, 0.2f, 0.6f);
            //普通僵尸比例（代码中无作用，仅展示在此方便查看）
            float normalRate = 1f - eliteRate - advancedRate;

            //根据比例计算僵尸数量
            int eliteCount = Mathf.RoundToInt(totalCount * eliteRate);
            int advancedCount = Mathf.RoundToInt(totalCount * advancedRate);
            int normalCount = totalCount - eliteCount - advancedCount;

            //累计场景中僵尸的数量
            GameLevelMgr.Instance.currentWave = currentWave;
            GameLevelMgr.Instance.maxWave = maxWave;
            GameLevelMgr.Instance.ChangeZombieNum(normalCount + advancedCount + eliteCount);

            //出怪
            yield return StartCoroutine(SpawnGroup(normalIDs, normalCount));
            yield return StartCoroutine(SpawnGroup(advancedIDs, advancedCount));
            yield return StartCoroutine(SpawnGroup(eliteIDs, eliteCount));

            //波次间等待 最后一波结束后没有等待时间
            if ((maxWave - currentWave) > 1)
            {
                yield return new WaitForSeconds(waveInterval);
            }           
        }
        //所有波次生成完毕 用于胜利检测的条件
        GameLevelMgr.Instance.allWavesFinished = true;
        GameLevelMgr.Instance.CheckWin();
    }

    /// <summary>
    /// 生成指定怪物组
    /// </summary>
    private IEnumerator SpawnGroup(List<int> idList, int count)
    {
        for (int i = 0; i < count; i++)
        {
            //在List里随机选择一个怪物ID
            int id = idList[Random.Range(0, idList.Count)];

            //查找ZombieInfo
            ZombieInfo info = GameDataMgr.Instance.zombieInfos.Find(z => z.id == id);

            //动态加载
            GameObject obj = Instantiate(Resources.Load<GameObject>(info.res), this.transform.position, Quaternion.identity);
            ZombieObjcet zombieObjcet = obj.AddComponent<ZombieObjcet>();
            zombieObjcet.InitInfo(info);

            //生成间隔时间
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
