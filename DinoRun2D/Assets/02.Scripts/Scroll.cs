using UnityEngine;

public class Scroll : MonoBehaviour
{
    public float scrollSpeedX = 2.0f;   // x축으로 움직이는 속도
    private Renderer quadRenderer;    // Renderer 타입의 변수 

    public bool isCloud;   // 구름인지 아닌지 판단하기 위한 bool 타입의 데이터, 구름이면 true, 아니면(땅) false;
    public float cloudScrollSpeedX = 0.5f;   // 구름이 움직이는 속도
    void Start()
    {
        quadRenderer = GetComponent<Renderer>();
    }
    
    void Update()
    {
        if(isCloud.Equals(true))  
        {
            // 구름 움직이는 코드
            // 이 스크립트가 붙어있는 게임 오브젝트를 현재 좌표에서 지정한 cloudScollSpeedX값만큼 계속 빼서 왼쪽으로 계속 움직여준다.
            gameObject.transform.position = new Vector3(gameObject.transform.position.x - cloudScrollSpeedX * Time.deltaTime,
                                                         gameObject.transform.position.y,
                                                         gameObject.transform.position.z);

            if (gameObject.transform.position.x <= -11f) // 이 게임 오브젝트의 x 좌표가 -11보다 작거나 같으면, 
            {
                gameObject.transform.position = new Vector3(11f, Random.Range(0f, 4f), 0f);  // 이 게임 오브젝트는 x =11, 랜덤값 y가 1에서 4 사이, z = 0의 좌표로 이동됨
            }
        }
        else
        {
            // 시간에 따라서 Offset  값을 증가시키도록 계산
            float offsetX = Time.time * scrollSpeedX;

            // Material의 메인 텍스처의 offset을 조정
            quadRenderer.material.mainTextureOffset = new Vector2(offsetX, 0f);
        }            
    }
}
