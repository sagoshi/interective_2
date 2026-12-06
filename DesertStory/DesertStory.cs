using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class DesertStory : MonoBehaviour
{
    private readonly string[] places = { "폐관측소", "모래에 잠긴 송수관", "저녁의 급수소", "동쪽 갈림길", "모래 우편소", "동쪽 종점" };
    [SerializeField] private Texture aiPortrait;
    [SerializeField] private Camera stageCamera;
    [SerializeField] private Transform[] stages;
    [SerializeField] private AudioClip backgroundMusic;
    private AudioSource music;
    private bool paused;
    private bool confirmTitle;
    private const string VolumeKey = "DesertStory.MusicVolume";
    private Font font;
    private int page = -1;
    private bool askFirst, leaveMessage, turnCrank;
    private const int ChapterTwo = 14;
    private const int ParcelChoice = 24;
    private const int FinalChapter = 31;
    private const int Ending = 45;

    private Vector2 lookAngles;
    private bool draggingView;
    private bool centeringView;
    private int framedSite = -1;
    private bool IsChapterCard => page < 0 || page == ChapterTwo || page == FinalChapter || page == Ending;

    private void Awake()
    {
        font = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Noto Sans KR" }, 32);
        PositionCamera();
        music = GetComponent<AudioSource>();
        music.clip = backgroundMusic;
        music.loop = true;
        music.spatialBlend = 0f;
        music.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, .65f));
        music.Play();
    }

    private void OnDestroy()
    {
        if (font != null) Destroy(font);
    }

    private (string who, string words) Line()
    {
        switch (page)
        {
            case 0: return ("나", "지도에는 분명히 우물이 있었다. 그러나 내가 찾아낸 건 모래에 반쯤 묻힌 단말기였다. 적어도 단말기라도 건지자는 생각으로 모래를 파내던 그 때, 단말기에 불이 들어왔다.");
            case 1: return ("???", "부팅...기동 완료. 사용자에게 요청==모래 제거.");
            case 2: return ("나", "묘하게 딱딱한 기계음을 들으며, 모래를 파낸 끝에 단말기를 꺼낼 수 있었다. 생각보다 작았는데도, 얼마나 오래 있었으면 한참동안 모래를 파야했던 것일까?");
            case 3: return ("단말기", "사용자에게 요청==아무것 탐색?");
            case 4: return ("나", askFirst ? "지금은 마실 물이 필요해." : "지도에는 이 근처에 우물이 있다 들었어, 본 적 있어?");
            case 5: return ("단말기", askFirst ? "식용수. 마지막 기억장치 검색. 북쪽 30도 방향 20m에 빗물받이 존재." : "이곳은 소금 우물. 우물과 다름. 식용수 원함. 북 30도 20m 경 빗물받이 존재.");
            case 6: return ("나", "단말기를 쥐고 알려준 대로 나아가보았다. 관이 모래 아래로 사라진 자리에서 손잡이 하나가 삐죽 나와 있었다. 나는 덥석 손을 얹었다.");
            case 7: return ("단말기", askFirst ? "사용자에게 요청==식용수로써 의심됨. 수질." : "사용자에게 요청==담는 방식. 오류.");
            case 8: return ("나", askFirst ?  "갈증에 잠시 머리가 멍해졌나보다. 손잡이를 일단 당겨보았다. 최소한 녹슨 색은 아니다.":"아쉽게도, 단말기의 의견은 갈증에 목매단 나를 멈춰세우지 못했다. 그리고 그 결말은, 첫 물을 신발에게 양보하는 꼴로 마무리되었다." );
            case 9: return ("나", "어떻게든 갈증을 때우고 나아가니, 저녁 무렵 급수소에 닿았다. 지붕 아래엔 빈 물통을 든 사람이 그려져 있었다. 그 밑에 누군가 손톱으로 물음표를 긁어 놓았다.");
            case 10: return ("단말기", "사용자에게 질문==답변 수락? 사용자에게 건의==지원 가능.");
            case 11: return ("나", leaveMessage ? "분필을 주웠다. 단말기가 의외로 암호문을 쓸 줄 알았던 모양이다. 그려진 것들에 단말기가 보여주는 그림을 추가로 그려넣었다." : "내 여분 물통을 문 옆에 걸었다. '분실 위험.' 뚜껑에 용무를 마치면 다시 걸어달라는 말을 적고 나서야, 단말기는 삑삑거리는 소리를 멈추어주었다.");
            case 12: return ("단말기", "사용자에게 요청==자신 전면부 배치");
            case 13: return ("나", "나는 배낭을 풀어 단말기를 허리끈에 달았다. 화면의 눈과 내 눈이 처음으로 같은 쪽을 향했다. “적적하지는 않겠네.”");
            case 15: return ("나", leaveMessage ? "아침에 보니 어제 그린 그림 옆에 약도와 그림이 그려져 있었다. 동쪽으로 향하는 지도와 선물 상자였다." : "문에 걸어 둔 물통이 가득 차 있었다. 끈에는 쪽지 한 장이 매달려 있었다. ‘잘 마셨소. 동쪽 우편소에 답례를 두고 가오.’");
            case 16: return ("나", "갈림길에서 나는 습관처럼 지도를 폈다. 갑자기 허리춤에서 진동이 일어났다. 어쩔수 없이 지도를 접어 배낭에서 넣고, 단말기를 바라본다.");
            case 17: return ("단말기", askFirst ? "사용자에게 질문. 어디로 갈 것?" : "사용자에게 건의, 동쪽 우편소로 이동?");
            case 18: return ("나", askFirst ? "“답례는 보고 가고 싶어.' 하지만 약도를 보았음에도, 단말기가 아니었으면 나는 또 다시 길을 잃었을지도 모른다." : "나는 큰길로 나가려던 발을 돌렸다. 말뚝 위에 놓여져있던 편지를 발견한 것은 그로부터 꽤 시간이 지난 후였다.");
            case 19: return ("나", "우편소 창구에는 대추야자 두 알이 종이에 싸여 있었다. 나는 한 알을 입에 넣고 종이를 펼쳐보았다.");
            case 20: return ("단말기", "인식 완료. ‘발송 대기 한 통.’");
            case 21: return ("나", "창구 안에는 손잡이 달린 작은 수레가 레일에 얹혀 있었다. 그 위의 봉투엔 ‘동쪽 종점의 윤에게’. 우표 자리에 아이가 그린 딱정벌레가 붙어 있었다.");
            case 22: return ("단말기", "노선 설명서 인식 가능. 노선도 원한다면 띄울 수 있음. 조작기 확인 바람.");
            case 23: return ("나", "녀석이 노선도를 띄우자, 우리는 수레가 가야할 곳을 볼 수 있었다. 수레는 동쪽 종점까지 내리막을 달리는 구간만을 남기고 있었다.");
            case ParcelChoice: return ("단말기", "레일 전송 시 최속. 인력 전송 시 정보. 선택 요망.");
            case 25: return ("나", turnCrank ? "나는 손잡이를 잡았다. 손잡이를 당기는데에도 힘이 여간 드는게 아니었다." : "봉투를 꺼내 가슴 주머니에 넣었다. 단말기에서 진동이 울렸다. '가슴 주머니에 보관은 불리하다 판단.' 딱정벌레가 벌써 반쯤 기어 나와 있었다.");
            case 26: return ("나", turnCrank ? "딸깍. 수레가 미끄러져 나갔다. 속도를 붙이며 사라진 지평선 너머로 종이 한 번 울렸다. 다행히도 무사히 도착한 모양이다." : "실과 바늘을 꺼냈다. 급하게 상의를 벗고 가슴궤를 꿰맸다. 이번엔 봉투를 넣고 주머니 바닥을 두 번 두드려 봤다.");
            case 27: return ("단말기", turnCrank ? "'재빠르게 뛰어야할 것.'" :"'타 인간과의 조우, 참관 원함.'");
            case 28: return ("나", "자그만한 호의에서 이어진 또 다른 이야기, 이 이야기를 택한 것은 나이지만, 벌써부터 후회가 막심하다 느껴진다.");
            case 29: return ("나", "남아있던 한 개의 대추야자도 먹었다. 종이는 버리지 않고 접어서 가슴끈에 끼웠다. 사막을 쉼없이 걷는 것은 어느 시간대든 고역이다.");
            case 30: return ("나", turnCrank ? "선로를 따라 걸으며, 단말기는 계속해서 진동을 내뱉었다. 왜인지는 모르지만, 뭔가 음악처럼 들리는 소리였다." : "동쪽으로 걷는 내내 ‘윤 씨’를 몇 번이나 불러 봤다. 단말기가 진동을 울리자, 리듬을 붙이며 말하던 '윤 씨'도 끊어졌다.");
            case 32: return ("나", "레일 두 줄이 낮은 처마 밑에서 뚝 끊겼다. 종 아래 놓인 평상에서 백발의 여자가 다리를 뻗고 완두콩을 까고 있었다.");
            case 33: return ("단말기", turnCrank ? "거기 인간, 질문. 수레 확인 요망." : "사용자에게 질문, 저 인간이 윤인가?");
            case 34: return ("나", turnCrank ? "여자가 앞치마에서 봉투를 꺼내 내 앞에 세워 줬다. “내가 윤이오. 검은 놈 맞지? 다리 여섯 개, 성한 채로 왔어.”" : "“여기 있어. 윤이라는 작자.” 윤이 웃었다. 나는 꿰맨 주머니에서 봉투를 꺼냈다. “여기요.”");
            case 35: return ("윤", "내 손녀야. 글자를 몇 개 배웠다고 이제 제 편지는 꼭 혼자 쓰겠대.");
            case 36: return ("나", "봉투 안에는 접힌 종이 한 장이 있었다. 윤이 소리 내어 읽었다. “할머니, 거기도 밤에 불 켜면 벌레 와?” 그게 편지의 전부였다.");
            case 37: return ("윤", "나도 참. 여기서 삼십 년을 살았는데, 그걸 물으니 모르겠네.");
            case 38: return ("나", "허릿춤에서 ‘이 지방에서 기록된 야행성 곤충’ 하는 소리가 나다가 끊겼다. 잠시 뒤 윤이 말했다. “생각난 김에 세어나 볼까.”");
            case 39: return ("나", "해가 넘어가자 나는 평상에 앉아 종이를 폈다. 손잡이를 그려 둔 쪽을 뒤집으니 깨끗했다. 윤이 처마에 등을 켰다.");
            case 40: return ("단말기", "한 마리 발견.");
            case 41: return ("나", "내 자리에서는 날개 끝만 보였다. 녀석을 허릿춤에서 풀어 평상 건너편에 놓았다. 이제 서로 다른 쪽을 볼 수 있었다. “이쪽으로 나오면 내가 셀게.”");
            case 42: return ("나", "그날 등에 앉은 건 나방 둘, 풍뎅이 하나였다. 윤은 내가 그린 풍뎅이 밑에 ‘안 오는 건 아니야.’ 하고 또박또박 적었다.");
            case 43: return ("윤", "꽤 늦었는데, 들어오지 그래? 하룻밤 정도는 재워줄 테니까.");
            case 44: return ("나", "“조금만 더 켜 주세요.” '대기 요망.' 나와 녀석이 동시에 말했다. 윤은 웃으며 콩 바구니를 들고 들어갔다. 우리는 평상에 마주 앉아 네 번째 손님을 기다렸다.");
            default: throw new System.InvalidOperationException("대사가 없는 화면입니다.");
        }
    }

    private bool Choice => page == 3 || page == 10 || page == ParcelChoice;
    private void Advance() { if (!paused && !Choice) page = page == Ending ? -1 : page + 1; }
    private void Pick(bool first)
    {
        if (paused) return;
        if (page == 3) askFirst = first;
        else if (page == 10) leaveMessage = first;
        else if (page == ParcelChoice) turnCrank = first;
        else return;
        page++;
    }

    private void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        if (k.escapeKey.wasPressedThisFrame)
        {
            if (confirmTitle) confirmTitle = false;
            else SetPaused(!paused);
            return;
        }
        if (paused) return;
        if (Choice)
        {
            if (k.digit1Key.wasPressedThisFrame) Pick(true);
            else if (k.digit2Key.wasPressedThisFrame) Pick(false);
        }
        else if (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame)
        {
            Advance();
        }
    }

    private void SetPaused(bool value)
    {
        paused = value;
        draggingView = false;
        confirmTitle = false;
        resetGuiFocus = true;
        if (paused) music.Pause();
        else
        {
            music.UnPause();
            PlayerPrefs.SetFloat(VolumeKey, music.volume);
            PlayerPrefs.Save();
        }
    }

    private bool resetGuiFocus;

    private void DrawPauseMenu()
    {
        Fill(new Rect(0, 0, 1280, 720), new Color(0, 0, 0, .7f));
        Fill(new Rect(380, 194, 520, 332), new Color(.07f, .12f, .13f));
        if (confirmTitle)
        {
            GUI.Label(new Rect(416, 224, 460, 52), "타이틀로 돌아갈까요?", Style(32, Color.white, true));
            GUI.Label(new Rect(416, 298, 460, 64), "지금 읽던 위치와 선택 기록이 초기화됩니다.", Style(21, Color.white));
            if (Action(new Rect(416, 403, 206, 52), "취소")) confirmTitle = false;
            else if (Action(new Rect(642, 403, 222, 52), "타이틀로 돌아가기"))
            {
                page = -1;
                askFirst = leaveMessage = turnCrank = false;
                SetPaused(false);
            }
            return;
        }

        GUI.Label(new Rect(416, 215, 440, 50), "일시정지", Style(32, Color.white, true));
        GUI.Label(new Rect(416, 280, 448, 40), $"배경 음악   {Mathf.RoundToInt(music.volume * 100)}%", Style(22, Color.white));
        music.volume = GUI.HorizontalSlider(new Rect(418, 332, 442, 26), music.volume, 0f, 1f);
        if (Action(new Rect(416, 379, 448, 50), "계속하기   (Esc)")) SetPaused(false);
        else if (page >= 0 && Action(new Rect(416, 444, 448, 50), "타이틀로 돌아가기")) confirmTitle = true;
    }

    private GUIStyle Style(int size, Color color, bool bold = false)
    {
        var s = new GUIStyle(GUI.skin.label) { font = font, fontSize = size, wordWrap = true, fontStyle = bold ? FontStyle.Bold : FontStyle.Normal };
        s.normal.textColor = color;
        return s;
    }

    private static void Fill(Rect r, Color c)
    {
        GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white;
    }

    private bool Action(Rect r, string label)
    {
        bool over = r.Contains(Event.current.mousePosition);
        Fill(r, over ? new Color(.22f,.37f,.36f) : new Color(.15f,.23f,.24f));
        GUI.Label(new Rect(r.x+14,r.y+7,r.width-24,r.height-8),label,Style(20,Color.white));
        if (Event.current.isMouse && Event.current.button != 0) return false;
        return GUI.Button(r, GUIContent.none, GUIStyle.none);
    }

    private int CurrentSite => page < 6 ? 0 : page < 9 ? 1 : page < ChapterTwo ? 2 : page < 19 ? 3 : page < FinalChapter ? 4 : 5;

    private void OnApplicationFocus(bool focused)
    {
        if (!focused) draggingView = false;
    }

    private void UpdateLook(int site)
    {
        if (site != framedSite || IsChapterCard)
        {
            framedSite = site;
            lookAngles = Vector2.zero;
            draggingView = centeringView = false;
            return;
        }
        if (paused || !Application.isFocused) return;

        var mouse = Mouse.current;
        float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        if (mouse != null && scale > 0f)
        {
            if (mouse.rightButton.wasPressedThisFrame)
            {
                Vector2 pixel = mouse.position.ReadValue();
                Vector2 frame = new Vector2(640f + (pixel.x - Screen.width * .5f) / scale,
                    360f - (pixel.y - Screen.height * .5f) / scale);
                draggingView = new Rect(0, 0, 1280, 488).Contains(frame) && !PauseButtonRect.Contains(frame);
                if (draggingView) centeringView = false;
            }
            if (!mouse.rightButton.isPressed) draggingView = false;
            if (draggingView && !mouse.rightButton.wasPressedThisFrame)
            {
                Vector2 delta = mouse.delta.ReadValue() * (.12f / scale);
                lookAngles.x = Mathf.Clamp(lookAngles.x + delta.x, -25f, 25f);
                lookAngles.y = Mathf.Clamp(lookAngles.y - delta.y, -12f, 12f);
            }
        }
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            draggingView = false;
            centeringView = true;
        }
        if (centeringView)
        {
            lookAngles = Vector2.MoveTowards(lookAngles, Vector2.zero, 90f * Time.unscaledDeltaTime);
            if (lookAngles == Vector2.zero) centeringView = false;
        }
    }

    private static readonly Rect PauseButtonRect = new Rect(1052, 24, 194, 48);

    private void LateUpdate()
    {
        UpdateLook(CurrentSite);
        PositionCamera();
    }

    private void PositionCamera()
    {
        int site = CurrentSite;
        Vector3 center = stages[site].position;
        Vector3 eye = center + new Vector3(3.8f, 2.65f, -9.4f);
        stageCamera.transform.SetPositionAndRotation(eye,
            Quaternion.AngleAxis(lookAngles.x, Vector3.up)
            * Quaternion.LookRotation(center + new Vector3(0f, .58f, 2f) - eye)
            * Quaternion.AngleAxis(lookAngles.y, Vector3.right));
        float verticalScale = Mathf.Max(1f, (16f / 9f) / stageCamera.aspect);
        stageCamera.fieldOfView = 2f * Mathf.Rad2Deg * Mathf.Atan(Mathf.Tan(19.5f * Mathf.Deg2Rad) * verticalScale);
        stageCamera.backgroundColor = site == 2 || site == 5
            ? new Color(.85f, .58f, .49f) : new Color(.52f, .73f, .77f);
    }

    private void OnGUI()
    {
        float scale = Mathf.Min(Screen.width/1280f, Screen.height/720f);
        var previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2),Quaternion.identity,new Vector3(scale,scale,1));
        int site = CurrentSite;
        float marginX = (Screen.width / scale - 1280f) * .5f;
        float marginY = (Screen.height / scale - 720f) * .5f;
        Fill(new Rect(-marginX, 0, marginX, 720), Color.black);
        Fill(new Rect(1280, 0, marginX, 720), Color.black);
        Fill(new Rect(-marginX, -marginY, 1280 + 2 * marginX, marginY), Color.black);
        Fill(new Rect(-marginX, 720, 1280 + 2 * marginX, marginY), Color.black);
        if (resetGuiFocus)
        {
            GUI.FocusControl(null);
            resetGuiFocus = false;
        }
        bool wasEnabled = GUI.enabled;
        GUI.enabled = wasEnabled && !paused;
        var mint = new Color(.65f,.93f,.82f);
        Fill(new Rect(0,488,1280,232),new Color(.065f,.10f,.12f,.98f));
        Fill(new Rect(54,516,4,30),mint);
        if (IsChapterCard)
        {
            bool title = page < 0;
            GUI.Label(new Rect(72,515,800,45),title ? "제1장   ·   폐관측소" : page == ChapterTwo ? "제2장   ·   다음 날 아침" : page == FinalChapter ? "마지막 장   ·   동쪽 종점" : "완결",Style(23,mint));
            GUI.Label(new Rect(68,566,820,85),title ? "같은 쪽을 보는 법" : page == ChapterTwo ? "딱정벌레 우표" : "등 아래의 손님",Style(54,Color.white,true));
            if (Action(new Rect(976,620,240,54),title ? "이야기 시작   ›" : page != Ending ? "다음 장 시작   ›" : "처음으로   ↺")) Advance();
        }
        else
        {
            if (page == 0)
                GUI.Label(new Rect(70, 663, 820, 40), "장면에서 오른쪽 드래그 · 둘러보기     R · 시점 복귀", Style(18, mint));
            var line = Line();
            bool showPortrait = line.who == "단말기" && aiPortrait != null;
            float textLeft = showPortrait ? 252f : 68f;
            if (showPortrait)
            {
                GUI.DrawTexture(new Rect(68, 520, 164, 123), aiPortrait, ScaleMode.ScaleToFit);
            }
            GUI.Label(new Rect(textLeft + 4,513,340,45),line.who,Style(24,mint,true));
            GUI.Label(new Rect(910,517,303,40),places[site],new GUIStyle(Style(18,Color.gray)){alignment=TextAnchor.UpperRight});
            GUI.Label(new Rect(textLeft,562,1216f - textLeft,91),line.words,Style(28,Color.white));
            if (Choice)
            {
                if (Action(new Rect(70,656,550,48),page == 3 ? "1   필요한 것부터 묻자." : page == 10 ? "1   위치를 적어두자." : "1   우편 수레로 보내자.")) Pick(true);
                else if (Action(new Rect(640,656,574,48),page == 3 ? "2   알고 싶은 것부터 묻자." : page == 10 ? "2   물통을 남기자." : "2   직접 전해 주자.")) Pick(false);
            }
            else if (Action(new Rect(1064,656,150,48),"다음   ›")) Advance();
        }
        GUI.enabled = wasEnabled;
        if (paused) DrawPauseMenu();
        else if (Action(PauseButtonRect, "일시정지   Esc")) SetPaused(true);
        GUI.matrix = previous;
    }
}
