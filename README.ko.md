# <img src="./About/ModIcon.png" style="height: 1em;" /> Designated Surgeon

![Preview](./About/Preview.png)  
[English](./README.md) | [한국어](./README.ko.md)

개별 수술 계획서마다 집도의를 직접 지정할 수 있게 해 주는 림월드 QoL 모드입니다.

전역 자동 배정 모드와 달리, 지정하지 않은 수술과 일반 치료는 바닐라 동작을 그대로 둡니다. 집도의를 지정한 수술만 해당 의사가 수행합니다.

## 기능

- 수술 계획서마다 집도의 지정 (`집도의: 아무나` / `집도의: 이름 (의료 N)`).
- 후보 메뉴에는 의료 작업이 활성화된 정착민과 의료 기술이 표시됩니다.
- 계획서가 만들어진 이후에도 집도의를 변경하거나 해제할 수 있습니다.
- [Nice Health Tab](https://steamcommunity.com/sharedfiles/filedetails/?id=3328729902) 호환
- 모드 설정:
  - 집도의 후보를 의료 기술 높은 순으로 정렬. (기본 ON)
  - 집도의 사망 시 지정된 수술 취소. (기본 ON, 비활성화 시 집도의 지정만 해제)

## 지원 RimWorld 버전

- `1.4`, `1.5`, `1.6`, `1.7`

## 선행 모드

- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)

## 호환 모드 (선택적)

- [Nice Health Tab](https://steamcommunity.com/sharedfiles/filedetails/?id=3328729902)

## 호환성

대부분의 모드와 호환되어야 합니다.
단, 이 모드는 수술 계획서 카드 높이를 위해 `Bill.DoInterface`에 Harmony Transpiler를 사용하므로, 같은 메서드(수술 계획서 UI)를 패치하는 모드와는 충돌할 수 있습니다.

## 세이브 호환성

이 모드는 세이브 파일을 수정하지 않으므로 언제든 추가/삭제가 가능합니다.

모드를 제거해도 이미 지정해 둔 집도의 제한은 그대로 남습니다. 지정 UI가 사라지기 때문에 그 제한을 풀 방법이 없으므로, 이 경우 해당 수술을 취소한 뒤 다시 등록해 주세요.

## 라이선스

- MIT

## AI 사용 고지

이 모드의 기획, 설계 및 핵심 기능 구현은 모두 개발자가 직접 수행했습니다.
AI는 게임 내부 로직 분석 및 일부 반복 작업을 보조하는 용도로 사용되었으며, 모든 작업 결과와 코드는 개발자가 직접 검토하고 검증하였습니다.

창작마당 미리보기 이미지 및 아이콘은 AI를 이용하여 생성되었습니다.
