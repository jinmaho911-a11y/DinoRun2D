using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    public float moveSpeedX = 2.0f; // x축의 움직이는 속도
    private Rigidbody2D rb;

    public bool isJack; //구름인지 아닌지 판단하기 위한 bool 타입의 데이터, 구림이면 true, 아니면 false
    public float jackScrollSpeedX = 3.5f; // 구름이 움직이는 속도

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(moveSpeedX, 0f);
    }
}