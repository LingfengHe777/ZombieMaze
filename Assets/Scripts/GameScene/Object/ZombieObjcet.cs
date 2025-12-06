using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombieObjcet : MonoBehaviour
{
    //挂载的动画
    private Animator animator;

    //挂载的寻路代理
    private NavMeshAgent navMeshAgent;

    //必要的僵尸怪物信息
    private ZombieInfo zombieInfo;

    //当前血量，json中存储的是最大血量
    private int hp;

    //是否死亡
    public bool isDead;

    //上一次攻击的时长记录 用于处理攻击间隔
    private float frontAttackTime;

    void Awake()
    {
        animator = this.GetComponent<Animator>();
        navMeshAgent = this.GetComponent<NavMeshAgent>();
    }

    /// <summary>
    /// 僵尸信息初始化
    /// </summary>
    /// <param name="info">传入存档信息</param>
    public void InitInfo(ZombieInfo info)
    {
        //出怪点逻辑中会 得到 动态加载出的僵尸信息存档
        //根据传入的info 初始化 动态加载出来的僵尸
        zombieInfo = info;

        //以防万一 此处依旧使用传入的info来挂载动画组件
        animator.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(info.animator);

        //初始化血量
        hp = info.hp;

        //初始化速度、加速度、旋转速度
        navMeshAgent.speed = navMeshAgent.acceleration = info.moveSpeed;
        navMeshAgent.angularSpeed = info.rotateSpeed;
    }

    /// <summary>
    /// 僵尸受伤逻辑
    /// </summary>
    /// <param name="dmg">传入的伤害值</param>
    public void Wound(int dmg)
    {
        hp -= dmg;
        animator.SetTrigger("Wound");
        if (hp <= 0)
        {
            Dead();
        }
        else
        {
            //受伤音效
            GameDataMgr.Instance.PlayAudio("Wound");
        }
    }

    /// <summary>
    /// 僵尸死亡逻辑
    /// </summary>
    public void Dead()
    {
        isDead = true;
        Destroy(this.GetComponent<CapsuleCollider>());
        navMeshAgent.isStopped = true;
        animator.SetBool("Dead", true);
        //音效
        GameDataMgr.Instance.PlayAudio("dead");
        //加钱
        GameLevelMgr.Instance.playerObject.AddMoney(zombieInfo.reward);
    }

    /// <summary>
    /// 死亡动画事件
    /// </summary>
    public void DeadEvent()
    {       
        Destroy(this.gameObject);
        GameLevelMgr.Instance.ChangeZombieNum(-1);
    }

    /// <summary>
    /// 出生动画事件
    /// </summary>
    public void BornOver()
    {
        navMeshAgent.SetDestination(TowerObject.Instance.transform.position);  
        animator.SetBool("Run", true);
    }

    /// <summary>
    /// 攻击动画事件
    /// </summary>
    public void AtkEvent()
    {
        GameDataMgr.Instance.PlayAudio("Eat");

        Collider[] colliders = Physics.OverlapSphere(this.transform.position + this.transform.forward + this.transform.up, 1, 1 << LayerMask.NameToLayer("Tower"));
        for (int i = 0; i < colliders.Length; i++)
        {
            if (TowerObject.Instance.gameObject == colliders[i].gameObject)
            {
                TowerObject.Instance.TowerWound(zombieInfo.atk);
            }
        }
    }

    /// <summary>
    /// 僵尸行为逻辑
    /// </summary>
    void Update()
    {
        //检测僵尸碰撞到守护塔 停止跑步进行攻击
        if (isDead)
            return;
        //只要寻路速度不为0，就一直执行跑步动画
        animator.SetBool("Run", navMeshAgent.velocity != Vector3.zero);
        //如果僵尸到达守护塔 且 满足攻击间隔时间 则执行攻击动画
        if (Vector3.Distance(this.transform.position, TowerObject.Instance.transform.position) < 5 &&
            (Time.time - frontAttackTime) >= zombieInfo.atkOffset)
        {
            frontAttackTime = Time.time;
            animator.SetBool("Attack", true);
        }
    }
}