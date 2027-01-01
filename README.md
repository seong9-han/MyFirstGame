# MyFirstGame

<img width="1602" height="932" alt="preview" src="https://github.com/user-attachments/assets/29299a25-0850-463d-8825-fb56dc5f7be1" />


Unity 6(2D)와 C#으로 제작한 첫 번째 2D 생존 & 코인 수집 아케이드 게임입니다.  
적의 추적을 피해 코인을 모으며 최대한 오래 생존해 보세요!

---

## 🎮 다운로드 및 실행 방법

1. 오른쪽 **[Releases](https://github.com/seong9-han/MyFirstGame/releases)** 페이지로 이동합니다.
2. 최신 버전(`v1.0`)의 **`MyFirstGame_v1.0.zip`** 파일을 다운로드합니다.
3. 압축을 **모두 푼 뒤**, 폴더 안의 **`MyFirstGame.exe`**를 실행합니다.
   *(※ `MyFirstGame_Data` 등 함께 있는 파일이 있어야 정상 실행됩니다.)*

---

## 🕹️ 조작법

* **이동:** 방향키 (`↑` `↓` `←` `→`) 또는 `W` `A` `S` `D`
* **게임 종료:** `QUIT` 버튼 클릭 또는 창 닫기 (`X`)

---

## ✨ 주요 기능

* **플레이어 이동 및 충돌 처리:** 물리 기반 이동 및 벽 충돌, 카메라 추적
* **적 추적 AI & 자동 스폰:** 플레이어를 추격하는 적 프리팹 및 스포너 구현
* **코인 수집 & 생존 타이머:** 랜덤 위치 코인 스폰, 실시간 점수 및 생존 시간 UI
* **최고 기록 저장:** `PlayerPrefs`를 활용한 Best Score / Best Time 영구 저장
* **UI & 효과음(SFX):** 시작 화면(`StartPanel`), 게임오버 화면(`GameOverPanel`), 코인 획득 및 게임오버 사운드
* **도트 에셋 & 최적화:** 2D 픽셀 아트 적용, PPU 및 Collider2D 히트박스 정밀 조정
* **빌드 편의성:** 창모드 실행 설정 및 게임 내 종료(`QUIT`) 버튼 추가

---

## 🛠️ 개발 환경

* **Engine:** Unity 6 (6000.7.1f1)
* **Language:** C#
* **Version Control:** Git, GitHub Desktop

---

## 📝 앞으로 추가해 보고 싶은 것

* 배경음악(BGM) 및 사운드 On/Off 토글
* 시간에 따른 난이도 상승 (적 이동 속도 증가 / 스폰 주기 단축)
* 새로운 패턴의 적 또는 아이템 추가
