# One More:Idle RPG(Unity2D)

방치형 RPG 클라이언트 포트폴리오 프로젝트입니다.
Unity 기반으로 **전투 로직, 던전 인스턴스 분리, 상태 관리**에 중점을 두고 제작했습니다.

---

## 프로젝트 개요
- 장르: 픽셀 방치형 RPG
- 플랫폼: PC (Unity)
- 개발 기간: 1개월 (2026.01~2026.02)
- 개발 인원: 1인 개발

---

## 핵심 기능
- 자동 전투 로직
- 던전 인스턴스 분리(Renderer Texture 활용)
- 스테이지/라운드 진행 관리
- 스킬, 데미지 텍스트, 이펙트 처리
- 사운드 매니저 중앙 관리
- 환경설정 (볼륨, UI)

---

## 구조 설계 포인트
- GameManager 중심 상태 관리
- 매니저 클래스 책임 분리
- ScriptableObject 기반 데이터 관리

---

## 주요 코드
| 기능 | 설명 |
|----|----|
| GameManager | 전체 게임 상태 및 흐름 관리 |
| DungeonManager | 인스턴스 던전 로직 분리 |
| PlayerController | FSM 기반 캐릭터 제어 |
| SoundManager | 전역 사운드 제어 |
| UIManager | UI 갱신 및 이벤트 관리 |

---

## 사용 기술
- Unity
- C#
- DOTween