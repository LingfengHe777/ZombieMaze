using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerObject : MonoBehaviour
{
    public Animator animator;
    private int atk;
    public int money;
    private bool isCrouch = false;
    private float rotateSpeed = 100;
    public string effType;

    public float moveSpeed;
    public float walkSpeed = 5f;
    public float crouchSpeed = 2.5f;
    private CharacterController controller; // 角色控制器

    //开枪点，用于射线检测
    public Transform gunPoint;

    private bool isFlame = false;
    public GameObject flame;
    void Start()
    {
        animator = this.GetComponent<Animator>();
        controller = this.GetComponent<CharacterController>();
        if (controller == null)
        {
            controller = this.gameObject.AddComponent<CharacterController>();
        }
    }

    public void InitPlayerIfo(int atk, int money, string effType)
    {
        this.atk = atk;
        this.money = money;
        this.effType = effType;
        UpdateMoney();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 inputDir = new Vector3(h, 0, v).normalized;
        moveSpeed = isCrouch ? crouchSpeed : walkSpeed;
        if (inputDir.magnitude > 0.1f)
        {    
            // 移动角色
            Vector3 moveDir = transform.TransformDirection(inputDir);
            controller.Move(moveDir * moveSpeed * Time.deltaTime);
        }

        float mouseX = Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
        this.transform.Rotate(Vector3.up, mouseX);

        animator.SetFloat("XSpeed", h);

        animator.SetFloat("YSpeed", v);       

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            animator.SetTrigger("Roll");
        }
            
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            animator.SetLayerWeight(1, (animator.GetLayerWeight(1) - 1) * -1);
            isCrouch = !isCrouch;
        }
            
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetBool("Attack", true);
            isFlame = true;
        }
         
        if (Input.GetMouseButtonUp(0))
        {
            animator.SetBool("Attack", false);
            isFlame = false;
        }
        if (flame != null)
        {
            if (isFlame)
            {
                flame.SetActive(true);               
            }
            else
            {
                flame.SetActive(false);              
            }
        }        
    }

    public void KnifeAudio()
    {
        GameDataMgr.Instance.PlayAudio("Knife1");
    }

    //范围伤害检测事件
    public void KnifeEvent()
    {   
        Collider[] colliders = Physics.OverlapSphere(this.transform.position + this.transform.forward + this.transform.up, 1, 1 << LayerMask.NameToLayer("Monster"));
        for (int i = 0; i < colliders.Length; i++)
        {
            ZombieObjcet zombie = colliders[i].GetComponent<ZombieObjcet>();
            if (zombie != null)
            {
                zombie.Wound(atk);
                break;
            }
        }
    }
    //火焰范围伤害检测事件
    public void FlameEvent()
    {
        Collider[] colliders = Physics.OverlapBox(this.transform.position + this.transform.forward * 4f + this.transform.up, new Vector3(2f, 2f, 4f), transform.rotation, 1 << LayerMask.NameToLayer("Monster"));
        for (int i = 0; i < colliders.Length; i++)
        {
            ZombieObjcet zombie = colliders[i].GetComponent<ZombieObjcet>();
            
            if (zombie != null)
            {
                zombie.Wound(atk);
                break;
            }
        }
    }

    //射线伤害检测事件
    public void ShootEvent()
    {
        GameDataMgr.Instance.PlayAudio("Gun");

        //从屏幕中心射线检测
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f, ~(1 << LayerMask.NameToLayer("Tower"))))
        {
            //生成特效
            Vector3 dir = (gunPoint.position - hit.point).normalized;
            Quaternion rot = Quaternion.LookRotation(dir);

            GameObject eff = Instantiate(Resources.Load<GameObject>(GameDataMgr.Instance.gameRole.hitEff));
            eff.transform.SetPositionAndRotation(hit.point, rot);
            Destroy(eff, 1f);

            //只有碰到僵尸才执行伤害逻辑
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Monster"))
            {
                ZombieObjcet zombie = hit.collider.GetComponent<ZombieObjcet>();
                if (zombie != null)
                {
                    zombie.Wound(atk);
                }
            }
        }
    }


    public void UpdateMoney()
    {
        UIManager.Instance.GetPanel<GamePanel>().ChangeGold(money);
    }

    public void AddMoney(int money)
    {
        this.money += money;
        UpdateMoney();
    }

    void OnAnimatorIK(int layerIndex)
    {
        //设置权重
        animator.SetLookAtWeight(1.0f, 1.0f, 1.0f, 0.5f, 0.8f);

        //设置屏幕中心点方向
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        Vector3 lookPoint = ray.origin + ray.direction * 8f;
        animator.SetLookAtPosition(lookPoint);
    }

}
