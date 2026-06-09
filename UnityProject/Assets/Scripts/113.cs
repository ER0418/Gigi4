using UnityEngine;

public class Bouncer : MonoBehaviour
{
    [Header("衝擊設定")]
    [Tooltip("飛出去的力量大小")]
    public float punchForce = 20f;

    [Tooltip("額外往上的力量（讓物體有拋物線飛出的效果）")]
    public float upwardModifier = 2f;

    // 當此物體碰撞到其他擁有 Collider 的物體時觸發
    private void OnCollisionEnter(Collision collision)
    {
        return;
        // 檢查被碰撞的物體是否有 Rigidbody (剛體)
        Rigidbody rb = collision.collider.GetComponent<Rigidbody>();

        if (rb != null)
        {
            // 計算飛出去的方向：從「自己」指向「被碰撞物體」
            Vector3 pushDirection = collision.transform.position - transform.position;
            pushDirection.y = 0; // 消除水平高度差的影響，讓方向更單純
            pushDirection.Normalize(); // 標準化向量（長度變為 1）

            // 加入往上的力量，讓飛出效果更明顯
            pushDirection.y += upwardModifier;

            // 施加瞬間衝擊力 (VelocityChange 會忽略物體質量，確保一定飛得動)
            rb.AddForce(pushDirection * punchForce, ForceMode.VelocityChange);
            
            Debug.Log($"{gameObject.name} 把 {collision.gameObject.name} 撞飛了！");
        }
    }
}