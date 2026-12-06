using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    public float moveSpeedX;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.linearVelocity = new Vector2(moveSpeedX, 0f);

        if (transform.position.x < -12f)
        {
            Destroy(gameObject);
        }
    }
}



// 5개의 장애물 중 1개를 선택
// 선택한 장애물에 맞게 생성 포인트 연결
