using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// PUBG 风格 TPS 摄像机控制脚本
/// - 水平旋转由角色控制
/// - 垂直旋转由摄像机控制
/// - 肩膀偏移 + 俯视前移和上移修正
/// </summary>
public class CameraMove : MonoBehaviour
{
    [Header("角色与偏移")]
    public Transform playerPos;                // 玩家 Transform
    public Vector3 offSet = new Vector3(0.5f, 1.6f, -2.5f); // 摄像机偏移（右/高/后）

    [Header("旋转控制")]
    public float moveSpeed = 10f;              // 摄像机平滑移动速度
    public float rotateSpeed = 120f;           // 鼠标控制旋转速度
    public float minPitch = -35f;              // 下视角最小俯角
    public float maxPitch = 60f;               // 上视角最大仰角

    [Header("动态修正")]
    public float pitchForwardOffset = 1.0f;    // 下视时前移幅度
    public float pitchUpwardOffset = 0.5f;     // 下视时上移幅度

    // 内部变量
    private Vector3 targetPos;
    private Quaternion targetRot;
    private float pitch = 0f;                  // 摄像机俯仰角

    void Update()
    {
        if (playerPos == null) return;

        HandlePitchInput();
        UpdateCamera();
    }

    /// <summary>
    /// 鼠标 Y 控制俯仰角
    /// </summary>
    void HandlePitchInput()
    {
        float mouseY = Input.GetAxis("Mouse Y") * rotateSpeed * Time.deltaTime;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    /// <summary>
    /// 更新摄像机位置和旋转
    /// </summary>
    void UpdateCamera()
    {
        // 肩膀偏移
        Vector3 shoulderOffset = playerPos.right * offSet.x + playerPos.up * offSet.y;

        // pitch 系数 0~1，0=下视最远，1=上视最远
        float pitchFactor = Mathf.Clamp01((pitch - minPitch) / (maxPitch - minPitch));

        // 前移偏移（俯视时摄像机靠近肩膀）
        Vector3 forwardOffset = playerPos.forward * (offSet.z + pitchForwardOffset * pitchFactor);

        // 上移偏移（俯视时摄像机略微抬高）
        Vector3 upwardOffset = playerPos.up * (pitchUpwardOffset * pitchFactor);

        // 目标位置
        targetPos = playerPos.position + shoulderOffset + forwardOffset + upwardOffset;

        // 平滑位置
        transform.position = Vector3.Lerp(transform.position, targetPos, moveSpeed * Time.deltaTime);

        // 旋转：角色水平 + 摄像机 pitch
        targetRot = Quaternion.Euler(pitch, playerPos.eulerAngles.y, 0);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
    }

    /// <summary>
    /// 设置摄像机观察的玩家
    /// </summary>
    public void SetPlayer(Transform player)
    {
        playerPos = player;
    }
}
