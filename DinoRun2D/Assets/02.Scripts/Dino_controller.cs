using UnityEngine;
using UnityEngine.Rendering;
public class DinoController : MonoBehaviour
{
    public float jumpForce;   // 얼마만큼의 힘으로 점프 할건가
    public bool isGrounded;  //  땅에 닿았나 안 닿았나
    public bool isDown;  // 아래키를 누른 상태인가 아닌가
    public bool isAirDown;  //  공중에서 아래 키를 눌렀는가?
    // offset과 size 값을 저장할 변수
    private Vector2 savedOffset;
    private Vector2 savedSize;
    // BoxCollider2D를 참조할 변수
    private BoxCollider2D boxCollider;

    private Animator anim;
    private Rigidbody2D rb;

    public Transform groundCheckPoint;  //  빨간 점의 위치
    public LayerMask whatIsGround;  // Ground인지 비교할 LayerMask  아까 추가한 Ground Layer를 세팅해줄거임
    void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        SaveColliderSettings();

        // 지난번에 했던 것을 떠올리면 처음에는 Run 상태로 세팅 해보세요
        anim.SetBool("isground", true);
    }
    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, 0.2f, whatIsGround);

        if (isGrounded)
        {
            rb.gravityScale = 5f;
        }

        // Space바 키를 누르면 Jump 실행
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded.Equals(true) && isDown.Equals(false))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);  // Dino의 가속도를 y방향으로 JumpForce만큼 준다
            isAirDown = false;  // 공중 아래 누르기 초기화
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) && isGrounded.Equals(true) && isDown.Equals(false))  //땅에 닿은 상태에서 아래 화살표 키를 누르면.
        {
            SetDownArrowDown();
            isDown = true;
        }

        // --- 공중에서 아래 키 누르거나 눌렀다가 떼거나 했을 때 작동하는 조건문
        if (Input.GetKeyDown(KeyCode.DownArrow) && isGrounded.Equals(false) && isAirDown.Equals(false))  //  공중에서 아래 화살표 키를 누르면.
        {
            rb.gravityScale = 10f;
            isDown = true;
            isAirDown = true;
        }
        else if (Input.GetKeyUp(KeyCode.DownArrow) && isAirDown.Equals(true) && isGrounded.Equals(false) && isDown.Equals(true))
        {
            // 공중 상태에서  Down키를 눌렀다가 뗐으면
            rb.gravityScale = 5f;
            isDown = false;
            SetDownArrowUp();
        }
        else if (isDown.Equals(true)&&isAirDown.Equals(true) && isGrounded.Equals(true))
        {
            // 공중에서 Down키를 눌렀다가 떼지 않은 상태로 땅에 닿으면
            isAirDown = false;
            SetDownArrowDown();
        }

        // 땅에 닿은 상태에서 Down키를 떼면
        if (Input.GetKeyUp(KeyCode.DownArrow) && isDown.Equals(true) && isGrounded.Equals(true) && isAirDown.Equals(false)) // 아래 화살표 키를 떼면
        {
            SetDownArrowUp();
            isDown = false;
        }

        anim.SetBool("isground", isGrounded); // isGrounded의 값에 따라 자동으로 애니메이션 세팅
    }
    void SaveColliderSettings()
    {
        // 현재 offset과 size 값을 저장
        savedOffset = boxCollider.offset;
        savedSize = boxCollider.size;
    }
    void LoadColliderSettings()
    {
        // 저장된 offset과 size 값을 BoxCollider2D에 다시 적용
        boxCollider.offset = savedOffset;
        boxCollider.size = savedSize;
    }
    void SetDownArrowDown()
    {
        anim.SetBool("isDown", true); // Dino에니메이터에서 조건 isDown을 true로
        boxCollider.offset = new Vector2(0, -0.25f);
        boxCollider.size = new Vector2(1.39f, 0.76f);
    }
    void SetDownArrowUp()
    {
        anim.SetBool("isDown", false);  // Dino에니메이터에서 조건 isDown을 false로
        LoadColliderSettings();
    }
    void OnDrawGizmos() // 범위 그리기
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheckPoint.position, 0.2f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            // 충돌한 오브젝트가 "Obstacle" 태그를 가지고 있는지 확인
            Debug.Log("뭔가 충돌했다!!");
        }
        else
        {
            // 충돌한 오브젝트가 "Obstacle" 태그를 가지고 있지 않은 경우
            Debug.Log("충돌했지만 장애물이 아님: " + collision.gameObject.name);
        }
        Debug.Log("점수 획득!");
    }

}

//Rigidbody: 예는 알지? 물리적 속성을 오브젝트에 부여하는거야 중력에 영향을 받게 하지

//collider: 예는 충돌 영역을 정의하는거야 물리적인 상호작용을 하기 위해 필요하지 Trigger 속성에 충돌하면 충돌 감지는 하지만 물리적 반응 없이 이벤트만 발생시켜

//physics Materials 예는 오브젝트 표면 특성 정의할때 마찰력이나 반발력을 설정 가능


//isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, 0.2f, whatIsGround);
//Physics2D 함수는 유니티에서 2D환경에서 사용되는 함수로 지정된 원의 중심과 반경 내에 이쓴ㄴ 2D 콜라이더를 감지하는데 사용됩니다
    //이 함수는 주로 충돌 감지나 주변 오브젝트를 감지하는데 사용됩니다.

    //기본 모습은
    //Collider2D physics2D.OverlapCircle(Vector2 Point, float radius, int layerMask = DefaultRaycastLayers);

//매개 변수는 다음과 같습니다
//point: 원의 중심을 나타내는 Vectot2 값입니다 이는 주로 월드 좌표로 설정됩니다
//radius : 원의 반경을 나타내는 float 값입니다 이 값은 감지할 원의 크기로 결정합니다.
//LayerMask: 선택사항으로 특정 레이어의 콜라이더만 감지하려면 이 값을 설정합니다.
//기본 값은 DefaultRaycastLaters 이먀, 이는 모든 레이어를 대상으로 설정됩니다.

//공중에서 변형될 일이 없으니 Down키를 눌렀을때 충돌 여영ㄱ을 DOwn상태의 이미지에 맞게 바꿔주자