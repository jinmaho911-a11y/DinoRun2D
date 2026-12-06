
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManeger : MonoBehaviour
{
    public static GameManeger instance; // 싱글톤 패턴을 위한 인스턴스 변수

    public Transform[] spawnPoints; // 장애물 생성 위치 배열
    public GameObject[] obstacles;  // 장애물 오브젝트 배열

  

    public GameObject gameOver_Panel; // 게임 오버 시 활성화할 패널
    public TextMeshProUGUI bestScore_text;
    public TextMeshProUGUI endScore_text;

    public bool isSpawning;
    private float spawnTimer;
    public float spawnDelay; // 최초 장애물 생성 대기 시간
    private int spawnTracker;
    public float spawnInterval; // 장애물 생성 간격

    public int mainScore; // 점수 변수
    public TextMeshProUGUI mainScore_text; // 점수 UI 텍스트

    //소리변수
    public AudioSource jump;
    public AudioSource point;
    public AudioSource SE;


    private void Awake()
    {
        // 싱글톤 패턴 구현
        if (instance != null && instance != this)
        {
            Destroy(gameObject); // 이미 인스턴스가 존재하면 현재 객체를 파괴
            return;
        }
        else
        {
            instance = this; // 인스턴스가 없으면 현재 오브젝트를 인스턴스로 설정
            DontDestroyOnLoad(gameObject); // 씬이 전환되어도 오브젝트 유지
        }
    }

    void Start()
    {
        spawnTimer = 0; // 스폰 타이머 초기화

        mainScore_text.text = "스코어 : " + mainScore.ToString();
        // 시작할 때 점수 UI 표시
    }

    // Update is called once per frame
    void Update()
    {
        if (isSpawning == true) // true일 때만 장애물 생성
        {
            spawnTimer += Time.deltaTime; // 딜레이 시간 증가

            if (spawnTimer >= spawnInterval) // 타이머가 설정한 시간에 도달하면
            {
                spawnTimer = 0; // 타이머 초기화

                spawnTracker = Random.Range(0, obstacles.Length);
                // 장애물 중 랜덤으로 선택

                if (spawnTracker == 4) // 4번 익룡이 선택되었다면
                {
                    int randPoint = Random.Range(2, 5);
                    // spawnPoints 배열 중 2, 3, 4번 위치 랜덤 선택

                    Instantiate(
                        obstacles[spawnTracker],
                        spawnPoints[randPoint].position,
                        spawnPoints[randPoint].rotation
                    );
                }
                else if (spawnTracker == 0) // 선인장 1이 선택되었다면
                {
                    Instantiate(
                        obstacles[spawnTracker],
                        spawnPoints[0].position,
                        spawnPoints[0].rotation
                    );
                }
                else // 그 외의 장애물이 선택되었다면
                {
                    Instantiate(
                        obstacles[spawnTracker],
                        spawnPoints[1].position,
                        spawnPoints[1].rotation
                    );
                }
            }
        }
    }

    public void Score_UI_Update()
    {
        SE.clip = point.clip;
        SE.Play(); 
        mainScore++; // 점수 1 증가

        mainScore_text.text = "스코어 : " + mainScore.ToString();
        // 증가한 점수를 UI 텍스트에 출력
    }
    public void GameOver()
    {
        SE.clip = point.clip;
        SE.Play();
        Time.timeScale = 0; // 게임 시간 정지

        if(mainScore > PlayerPrefs.GetInt("BestScore", 0)) // 현재 점수가 저장된 최고 점수보다 높으면
        {
            PlayerPrefs.SetInt("BestScore", mainScore); // 최고 점수 갱신
        }

        bestScore_text.text = "Best Score : " + PlayerPrefs.GetInt("BestScore", 0).ToString();
        endScore_text.text = "Score : " + mainScore.ToString();

        gameOver_Panel.SetActive(true); // 게임 오버 패널 활성화
    }

    public void RestartGame()
    {
        Time.timeScale = 1; // 게임 시간 재개
        SceneManager.LoadScene("GameScene"); // 현재 씬 재로드
    }
}


//ConstantForce Pixel Size (픽셀 고정 크기)
//    UI 요소의 크기가 화면 크기와 관계 없이 고정된 픽셀 단위로 유지
//    2.Scale With Screen Size (화면 크기에 맞춰서 크기 조정)
//    UI 요소의 크기를 화면 크기에 따라 자동으로 조정합니다.
//    (이 옵션을 샌새는 가장 많이 쓰심)

//    3.Consatnt Physical Size (물리적 크기 고정)
//    UI 크기를 디바이스의 물리적 크기(DPI)에 따라 조정합니다.


//Panel 유니티의 UI 시스템에서 사용하는 기본적인 UI 요소중 하나로 UI 요소들을 그룹화하고 정리하는 데 유용하게 사용됩니다
//Panel은 다양한 UI 컴포넌트를 담을 수 있는 컨테이너 역할을 하며, 사용자가 인터페이스를 구성하고 레이아웃을 정리할때 중요한 역할을 합니다
//싱글톤 패턴은 클래스의 인스턴스가 하나만 생성되도록 보장하고 어디서든지 그 인스턴스에 접근할수 있도록 하는 디자인 패턴입니다
//유니티에서는 게임 메니저, 오디오 매니저, 설정 매니저 등 여러 시스템 전반에 걸쳐 하나의 인스턴스만 있어야 하는 경우에 자주 사용됩니다.
// 유니티에서 싱글톤 패턴ㅇ르 사용하는 주요 이유는 다음과 같습니다
//1. 전략적 접근성 제공
//설명: 싱글톤에서 사용하면 특정 클래스의 인스턴스에 전역적으로 접근할수 있어 게임의 다양한 부분에서 동인한 객체 참조 가능
//2. 인스턴스의 유일성 보장
//게임 메니저나 데이터베이스 연결과 같이 하나만 존재해야 하는 객체의 중복 생성 방지
//3. 데이터 일관성 유지
//하나의 인스턴스를 공유함으로써 데이터의 일관성을 유지하고 여러곳에서 동일한 데이터를 신뢰성 있게 사용 가능
//4. 코드의 간결성과 유지보수성 향상
//전역 변수을 사용하는 것보다 구조화된 접근 방식을 제공하여 코드의 가독성과 유지보수성을 높임
//씬 전환기 객체 유지
//.싱글톤 객체에 DontDestoryOnLoad()를 적용하면 씬 전환에도 객체가 파괴되지 않아서 지속적인 데이터 관리 가능


//Time.timeScale = 0 은 유니티에서 게임의 시간 흐름을 멈추게 하는 방법입니다.
//    timeScale은 게임에서 시간의 흐름 속도를 조절하는 값으로 기본값은 1.0입니다
//    이를 0으로 설정하면 게임 내에서 시간과 관련된 모든 계산이 멈추며 정지 상태가 됩니다.

//    게임 오브젝트의 움직임 정지
//    설명:timeScaale이 0으로 설정되면 물리 엔진이 더 이상 업데이트 되지 않으므로 게임 내에서 물리적으로 움직이는 오브젝트는 멈춥니다.
//영향:Rigbody의 움직임

//if(mainScore > PlaterPrefs.GetInt("BestScore", 0)) // 현재 메인 점수가 저장돼 있던 베스트 점수(없다면 기본값 0 ) 보다 높다면
//{
    //PlayerPrefs.SetInt("BestScore", mainScore); // 최고 점수 갱신 후 저장
//}

//PlayerPrefs는 유니티에서 간단한 데이터 저장을 위해 제공하는 클래스입니다.
    //주로 게임 설정, 사용자 정보, 게임의 진행 상태 등을 저장하는 데 사용됩니다.
    //PlayerPrefs는 영구 저장소에 데이터를 키-값 쌍의 형태로 저장하며 게임을 종료하거나 재시작해도 저장된 데이터 유지 가능 임마 근데 저장 용량 제한 되어 있음 그래서 주의 필요 암호화 안됨 

//플랫폼 의존성 단점:예는 플랫폼에 따라 데이터가 저장 되는 방식이 다르므로 플랫폼에 따른 차이를 염두해 두어야 한다
//    예를 들어 윈도우에서는 레지스트리에 저장되어 있지만 안드로이드에서는 파일 시스템을 쓴다




//장애물 1초마다 1개 말고 랜덤하게 ㄱㄱ