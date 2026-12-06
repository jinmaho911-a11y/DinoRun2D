
using UnityEngine;
using UnityEngine.UIElements;

public class GameManeger : MonoBehaviour
{
    public Transform[] spawnPoints; // 장애물 생성 위치 배열
    public GameObject[] obstacles;  // 장애물 오브젝트 배열

    private float spawnTimer;
    private int spawnDelay;
    private int spawnTracker;
    private float spawnInterval;

    public bool isSpawning;

    void Start()
    {
        spawnDelay = 1;
        spawnTimer = 0;
        spawnInterval = 1f; // 추가!

        spawnPoints = GetComponentsInChildren<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isSpawning.Equals(true)) // true일 때만 장애물 생성
        {
            spawnTimer += Time.deltaTime; // 딜레이 시간 증가

            if (spawnTimer >= spawnInterval) // 타이머의 값이 설정한 시간에 도달하면
            {
                spawnTimer = 0; // 다시 타이머의 시간을 스폰되는 시간으로 리셋

                spawnTracker = Random.Range(0, obstacles.Length); // 뭐가 나올지 선인장일지 익룡일지

                if (spawnTracker.Equals(4)) // 4가 나와 익룡이라면
                {
                    int randPoint = 2 + Random.Range(0, 3); // spawnPoints중에서 배열의 index번호가 2부터 익룡 포인트기 때문에 2를 더한다 (Random.Range(0,3) 하면 나올 수 있는 수는 0, 1, 2)

                    Instantiate(obstacles[spawnTracker], spawnPoints[randPoint].position, spawnPoints[randPoint].rotation); // 정해진 포인트에서 생성 (포인트는 spawnPoints 배열의 index번호를 랜덤으로 뽑아서 생성)
                }
                else if (spawnTracker.Equals(0)) // 선인장 1이 선택되었다면
                {
                    Instantiate(obstacles[spawnTracker], spawnPoints[spawnTracker].position, spawnPoints[spawnTracker].rotation); // spawnPoints 배열 중에 인덱스 번호 0번의 위치에서 생성
                }
                else // 그 외의 장애물(선인장 2, 3, 4)이 선택되었다면
                {
                    Instantiate(obstacles[spawnTracker], spawnPoints[1].position, spawnPoints[1].rotation); // spawnPoints 배열 중에 해당 인덱스 번호의 위치에서 생성
                }
            }
        }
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
    //Panel은 다양한 UI 컴포넌트를 담을 수 있는 컨테이너 역할을 하며, 사용자가 인터페이스를 구성하고 레이아웃을 정리할때 중요한 역할을 합니다.