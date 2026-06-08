using UnityEngine;

public class RandomPingPongMovement : MonoBehaviour
{
    [Header("移動設定")]
    [Tooltip("最小速度")]
    public float minSpeed = 1f;
    
    [Tooltip("最大速度")]
    public float maxSpeed = 5f;

    [Tooltip("移動的距離（半徑）")]
    public float distance = 3f;

    [Tooltip("移動的方向")]
    public Vector3 moveDirection = Vector3.right;

    private Vector3 startPosition;
    private float currentSpeed;
    private float timeAccumulator = 0f;
    private bool wasMovingPositive = true;

    void Start()
    {
        startPosition = transform.position;
        // 遊戲一開始先決定一個隨機速度
        GetRandomSpeed();
    }

    void Update()
    {
        // 因為速度會變，我們用手動累加時間，避免直接乘 Time.time 導致物體瞬間傳送（瞬移）
        timeAccumulator += Time.deltaTime * currentSpeed;

        // 計算 Sine 值 (-1 ~ 1)
        float sinValue = Mathf.Sin(timeAccumulator);
        float movement = sinValue * distance;

        // 檢查物體目前是在「前進」還是「後退」
        // 透過 Cosine 可以知道 Sin 的運動方向（正值代表往正向走，負值代表往回走）
        bool isMovingPositive = Mathf.Cos(timeAccumulator) >= 0;

        // 當物體到達端點並「準備調頭」時（方向改變時）
        if (isMovingPositive != wasMovingPositive)
        {
            GetRandomSpeed(); // 變換速度！
            wasMovingPositive = isMovingPositive;
        }

        // 更新位置
        transform.position = startPosition + (moveDirection.normalized * movement);
    }

    // 隨機取得速度的市場
    void GetRandomSpeed()
    {
        currentSpeed = Random.Range(minSpeed, maxSpeed);
    }
}