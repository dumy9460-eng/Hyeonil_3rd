# Hyeonil\_3rd



Unity 2022.3.62f 버전으로 제작한 3인칭 플랫폼 게임입니다.



주요 기능

1\. 기본 이동 및 점프



Input System 기반 WASD 이동, Space 점프

Rigidbody + ForceMode를 활용한 물리 기반 이동



ForceMode.Force: 지속적인 이동

ForceMode.Impulse: 순간적인 점프





카메라 기준 이동: 3인칭 백뷰 방식의 자연스러운 조작



2\. 체력바 UI



Slider 기반 체력바 시각화

텍스트로 현재/최대 체력 표시 (예: 100/100)

실시간 체력 변화 시 UI 자동 갱신



3\. 동적 환경 조사 (Raycast)



Raycast를 통해 플레이어가 바라보는 오브젝트 감지

화면 중앙에서 카메라 방향으로 Ray 발사

감지된 오브젝트의 이름과 설명을 UI에 표시

감지 범위: 10m



4.점프대



OnCollisionEnter로 충돌 감지

ForceMode.Impulse로 순간적인 상승력 적용

쿨다운 시스템으로 연속 점프 방지

시각적 피드백 (색상 깜빡임)



5\. 아이템 데이터 (ScriptableObject)



ScriptableObject로 아이템 데이터 관리

아이템 종류:



체력 물약: 즉시 30 체력 회복

속도 부스트: 5초간 이동 속도 2배

점프 부스트: 5초간 점프력 2배







6\. 아이템 사용 (Coroutine)



1번키를 눌러서 획득한 아이템을 사용할 수 있습니다.

Coroutine을 활용한 시간 지속 효과

효과 중복 방지 시스템

UI로 남은 시간 실시간 표시

효과 종료 시 원래 능력치로 복구



7\. 3인칭 카메라 시스템 (추가 구현)



마우스로 플레이어 주변 회전

부드러운 카메라 이동 (Lerp)

상하 각도 제한

플레이어 중심 추적





## 트러블슈팅



문제: Raycast가 오브젝트를 감지하지 못함



#### 시도1: 레이캐스트 길이만 늘림 (실패)

문제: interactionRange를 3 → 5로 증가

결과: 여전히 감지되지 않음

원인 분석: 거리 문제가 아님



#### 시도2: 스크립트 수정 (근본 원인 미해결)

문제: AI에게 코드를 물어보며 여러 버전 교체

시도한 방법들:

&nbsp;	Camera.main.ScreenPointToRay 사용

&nbsp;	Ray 시작점 조정 (cameraTransform.position + forward \* 	0.5f)

&nbsp;	결과: Ray가 반대 방향으로 발사되거나 엉뚱한 곳을 향함

&nbsp;	원인 분석: 카메라 위치 자체가 문제



#### 시도3: 거리 기반 메서드로 임시 변경 (우회)



문제: Raycast 대신 Physics.OverlapSphere 사용

결과: 작동은 하지만 요구사항 불충족 (시선 방향 무관하게 감지)

원인 분석: Raycast 구현을 포기하고 우회



#### 시도4: 카메라 시점 조정 



문제: 카메라가 플레이어에서 너무 멀리 떨어짐 (Distance: 10, Height: 5)

시도: 카메라 거리 단축 (Distance: 5, Height: 2.5)

결과: Ray 방향이 개선되었지만 여전히 도달 거리 부족



#### &nbsp;해결: 시점 조정 + Ray 길이 증가



최종 설정:



CameraController: Distance: 5, Height: 2.5

PlayerController: interactionRange: 10

