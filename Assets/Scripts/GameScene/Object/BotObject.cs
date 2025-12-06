using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotObject : MonoBehaviour
{
    //机器人头部
    public Transform botHead;
    //机器人开枪点
    public List<Transform> botGunPos;
    //机器人旋转速度
    public float rotateSpeed = 50;
    //存储信息
    private BotInfo info;
    //目标僵尸
    private ZombieObjcet targetZombie;
    //目标僵尸位置
    private Vector3 targetZombiePos;
    //计时器
    private float timer;
    //距离变量
    private float distance;

    //初始化
    public void Init(BotInfo botInfo)
    {
        info = botInfo;
        distance = float.MaxValue;
    }

    void Update()
    {
        //攻击类型：1，单体攻击（加农炮、激光炮）
        if (info.atkType == 1)
        {
            if (targetZombie == null || targetZombie.isDead || Vector3.Distance(this.transform.position, targetZombie.transform.position) > info.atkRange)
            {
                distance = float.MaxValue;
                //寻找新的僵尸目标
                Collider[] colliders = Physics.OverlapSphere(this.transform.position, info.atkRange, 1 << LayerMask.NameToLayer("Monster"));
                //范围内没有僵尸
                if (colliders.Length == 0)
                    return;
                else
                {
                    for (int i = 0; i < colliders.Length; i++)
                    {
                        float dis = Vector3.Distance(colliders[i].transform.position, this.transform.position);
                        if (dis <= distance )
                        {
                            targetZombie = colliders[i].GetComponent<ZombieObjcet>();
                            distance = dis;
                        }
                    }
                }                
            }
            //确定目标僵尸位置
            targetZombiePos = targetZombie.transform.position;
            targetZombiePos.y = botHead.position.y;
            //炮台旋转指向目标僵尸
            botHead.rotation = Quaternion.RotateTowards(botHead.rotation, Quaternion.LookRotation(targetZombiePos - botHead.position), rotateSpeed * Time.deltaTime);
            
            //条件：炮台与目标僵尸的角度 间隔时间足够
            if (Vector3.Angle(botHead.forward, targetZombiePos - botHead.position) < 5 && (Time.time - timer) >= info.offsetTime)
            {
                timer = Time.time;
                //目标僵尸扣血
                targetZombie.Wound(info.atk);
                //音效生成
                GameDataMgr.Instance.PlayAudio("Cannon");
                //特效生成
                for (int i = 0; i < botGunPos.Count; i++)
                {
                    Quaternion rot = Quaternion.LookRotation(targetZombiePos - botGunPos[i].position);
                    GameObject eff = Instantiate(Resources.Load<GameObject>(info.eff));
                    eff.transform.SetPositionAndRotation(botGunPos[i].position, rot);
                    Destroy(eff, 1);
                }                
            }
        }
        //攻击类型：2，群体攻击（方尖碑）
        else
        {
            //攻击CD判断
            if (Time.time - timer >= info.offsetTime)
            {
                timer = Time.time;

                //获取范围内所有僵尸
                Collider[] colliders = Physics.OverlapSphere(transform.position, info.atkRange, 1 << LayerMask.NameToLayer("Monster"));

                if (colliders.Length == 0)
                    return;

                for (int i = 0; i < colliders.Length; i++)
                {
                    ZombieObjcet zombie = colliders[i].GetComponent<ZombieObjcet>();
                    if (zombie != null && !zombie.isDead)
                    {
                        //扣血
                        zombie.Wound(info.atk);
                        //特效
                        for (int j = 0; j < botGunPos.Count; j++)
                        {
                            Transform gun = botGunPos[j];
                            GameObject eff = Instantiate(Resources.Load<GameObject>(info.eff));
                            eff.transform.SetPositionAndRotation(gun.position, Quaternion.LookRotation(zombie.transform.position - gun.position));
                            Destroy(eff, 1);
                        }
                    }
                }
                //音效
                GameDataMgr.Instance.PlayAudio("Lazer");
            }
        }
    }
}
