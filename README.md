# wpf-busan-place-guide
WPF 기반 부산 명소 정보 제공 앱

## Busan Place Guide

WPF와 MahApps.Metro, 공공데이터포털 OpenAPI를 활용한 부산 명소 정보 제공 앱입니다.

부산광역시 부산명소정보 서비스를 통해 명소 목록을 조회하고, 선택한 명소의 상세정보와 위치를 지도에서 확인할 수 있습니다.

<br>

## 프로젝트 소개

**Busan Place Guide**는 부산의 주요 명소 정보를 제공하는 WPF 데스크톱 애플리케이션입니다.

공공데이터포털 OpenAPI에서 부산 명소 데이터를 가져와 목록 형태로 보여주고, 사용자가 특정 명소를 선택하면 상세 정보, 주소, 연락처, 교통정보, 이용정보, 소개글, 위치 지도를 확인할 수 있습니다.

<br>

## 실행 화면

### 메인 화면

명소 목록을 조회하고, 페이지 번호와 결과 수를 조절할 수 있습니다.

![alt text](image.png)

<br>

### 상세 화면

선택한 명소의 상세정보와 OpenStreetMap 기반 위치 지도를 확인할 수 있습니다.

![alt text](image-1.png)

<br>

## 사용 기술

| 구분              | 기술                      |
| --------------- | ----------------------- |
| Language        | C#                      |
| Framework       | WPF (.NET 10)           |
| UI Framework    | MahApps.Metro           |
| Icon            | MahApps.Metro.IconPacks |
| API             | 공공데이터포털 OpenAPI         |
| Map             | OpenStreetMap + Leaflet |
| Browser Control | CefSharp.Wpf.NETCore    |
| Data Format     | JSON                    |

<br>

## 주요 기능

### 1. 부산 명소 목록 조회

공공데이터포털의 부산광역시 부산명소정보 OpenAPI를 사용하여 명소 데이터를 조회합니다.

- 명소 순번
- 대표 이미지
- 명소명
- 구군
- 주소
- 상세보기 버튼

<br>

### 2. 페이지 및 결과 수 조절

사용자가 원하는 페이지와 결과 수를 선택하여 데이터를 조회할 수 있습니다.

- 페이지 번호 설정
- 결과 수 설정
- 결과 수는 10단위로 조절

<br>

### 3. 명소 상세정보 확인

목록에서 명소를 더블클릭하거나 상세보기 버튼을 클릭하면 상세창이 열립니다.

상세창에서는 다음 정보를 확인할 수 있습니다.

- 대표 이미지
- 명소명
- 주소
- 연락처
- 휴무일
- 교통정보
- 이용정보
- 이용요금
- 장애인 편의시설
- 소개글
- 홈페이지 링크

<br>

### 4. OpenStreetMap 지도 표시

상세창에서 명소의 위도와 경도 정보를 이용해 지도를 표시합니다.

- OpenStreetMap 사용
- Leaflet.js 기반 지도 표시
- 명소 위치 마커 표시
- CefSharp 브라우저 컨트롤을 이용한 지도 렌더링

<br>

### 5. 외부 지도 연결

상세창에서 외부 지도 서비스를 바로 열 수 있습니다.

- 카카오맵
- 네이버지도

<br>

### 6. 명소명 표시 정리

API에서 제공되는 명소명에 포함된 언어 표기 문자열을 제거하여 화면에 깔끔하게 표시합니다.

예시:

```text
국립해양박물관(한,영,중간,중번,일)
```

화면 표시:

```text
국립해양박물관
```

<br>

## 프로젝트 구조

```text
BusanPlaceGuide
├─ Models
│  └─ AttractionItem.cs
│
├─ Services
│  └─ AttractionApiService.cs
│
├─ App.xaml
├─ MainWindow.xaml
├─ MainWindow.xaml.cs
├─ DetailWindow.xaml
├─ DetailWindow.xaml.cs
└─ BusanPlaceGuide.csproj
```

<br>

## OpenAPI 설정

이 프로젝트는 공공데이터포털 OpenAPI 인증키가 필요합니다.

사용 API:

```text
부산광역시_부산명소정보 서비스
```

API 요청 주소:

```text
https://apis.data.go.kr/6260000/AttractionService/getAttractionKr
```

요청 형식:

```text
resultType=json
```

<br>

## API Key 주의사항

공공데이터포털 API Key는 개인 인증키이므로 GitHub에 그대로 공개하지 않는 것이 좋습니다.

권장 방식:

- 환경변수 사용
- user-secrets 사용
- 별도 설정 파일 사용 후 `.gitignore` 처리

<br>

## 실행 방법

### 1. 저장소 클론

```bash
git clone https://github.com/사용자명/wpf-busan-place-guide.git
```

<br>

### 2. Visual Studio에서 열기

```text
BusanPlaceGuide.slnx
```

또는 프로젝트 파일을 Visual Studio에서 엽니다.

<br>

### 3. NuGet 패키지 복원

필요한 패키지를 복원합니다.

```text
MahApps.Metro
MahApps.Metro.IconPacks
CefSharp.Wpf.NETCore
```

<br>

### 4. 플랫폼 설정

CefSharp 사용을 위해 플랫폼을 `x64`로 설정하는 것을 권장합니다.

```text
Debug | x64
```

<br>

### 5. 실행

Visual Studio에서 실행 버튼을 눌러 앱을 실행합니다.

<br>

## 주요 화면 구성

### 메인 화면

- 상단 타이틀 영역
- 페이지 번호 입력
- 결과 수 입력
- 검색 버튼
- 명소 목록 DataGrid
- API 연결 상태 표시
- 전체 데이터 수 표시

<br>

### 상세 화면

- 명소 대표 이미지
- 기본 정보
- 이용 정보
- 소개글
- OpenStreetMap 지도
- 카카오맵 버튼
- 네이버지도 버튼
- 닫기 버튼

<br>

## 구현 포인트

- WPF 기반 데스크톱 정보 제공 앱 구현
- MahApps.Metro를 활용한 UI 구성
- 공공데이터포털 OpenAPI 연동
- JSON 응답 데이터 역직렬화
- DataGrid를 활용한 목록 출력
- 상세창 분리 구현
- CefSharp를 활용한 Leaflet 지도 표시
- 위도/경도 기반 위치 마커 표시
- 외부 지도 서비스 연동
- API 데이터 표시용 속성 가공

<br>

## 개발 목적

이 프로젝트는 WPF와 OpenAPI 연동 학습을 목적으로 제작되었습니다.

단순히 데이터를 출력하는 것에서 끝나지 않고, 실제 사용자가 명소 정보를 탐색할 수 있도록 목록, 상세정보, 지도, 외부 지도 연결 기능을 함께 구성했습니다.
