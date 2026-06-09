using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    private Rigidbody rb;

    [Header("跳躍設定")]
    [Tooltip("跳躍的力量大小")]
    public float jumpForce = 5f;

    [Header("地面偵測設定")]
    [Tooltip("用來偵測地面的空物件（通常放在角色腳底）")]
    public Transform groundCheck;
    
    [Tooltip("偵測半徑")]
    public float groundDistance = 0.2f;
    
    [Tooltip("地面的 Layer（圖層），請在 Unity 中設定")]
    public LayerMask groundMask;

    // 記錄當前角色是否在地面上
    private bool isGrounded;

    void Start()
    {
        // 取得物件上的 Rigidbody 元件
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 1. 偵測是否站在地面上
        // 原理：在 groundCheck 的位置畫一個隱形小球，如果有碰觸到指定為 groundMask 的物體，就代表在地面上
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        // 2. 偵測玩家是否按下跳躍鍵（預設為空白鍵 Space）且必須在地面上
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // 3. 執行跳躍：直接給予向上的瞬間速度
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            
            // 備用做法：如果你希望使用物理推力，也可以用這行（二選一，通常 velocity 在控制跳躍高度時體感較好）
            // rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    // 在編輯器視窗中畫出偵測範圍（方便調整大小）
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }
}