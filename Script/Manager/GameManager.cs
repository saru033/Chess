using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    private Canvas canvas;

    //기물 - 검정
    public GameObject Pawn_Black;
    public GameObject Rook_Black;
    public GameObject Bishop_Black;
    public GameObject Knight_Black;
    public GameObject Queen_Black;
    public GameObject King_Black;

    //기물 - 흰
    public GameObject Pawn_White;
    public GameObject Rook_White;
    public GameObject Bishop_White;
    public GameObject Knight_White;
    public GameObject Queen_White;
    public GameObject King_White;

    private float scaleFactor = 0.85f;

    public RectTransform PieceGroup;
    public RectTransform PieceTempGroup;
    public RectTransform board;

    //먹힌 기물 표시
    public RectTransform Blackpanel;
    public RectTransform Whitepanel;
    private int capturedCountBlack = 0;
    private int capturedCountWhite = 0;

    //기물 아이콘 - 검정
    public GameObject BlackPawnIcon;
    public GameObject BlackRockIcon;
    public GameObject BlackKnightIcon;
    public GameObject BlackBishopIcon;
    public GameObject BlackQueenIcon;


    //기물 아이콘 - 흰
    public GameObject WhitePawnIcon;
    public GameObject WhiteRockIcon;
    public GameObject WhiteKnightIcon;
    public GameObject WhiteBishopIcon;
    public GameObject WhiteQueenIcon;


    // 기물 움직이기
    private GameObject HoldingPiece;
    private bool IsClick = false;
    private Vector2Int boardPos;
    private Vector2Int boardPos_Compare;


    // 프로모션
    public bool isPromotionPanel;
    public RectTransform WhitePromotiomPanel;
    public RectTransform BlackPromotiomPanel;
    public int PromotionPiece;

    //턴 관련
    public bool isWhiteTurn; // true = 백 , false = 흑


    //체크
    public int isCheck; // 0 -> 체크상태 아님, 1 -> 백 체크 당항, 2 -> 흑 체크당함
    public RectTransform EndingPnael;
    public TextMeshProUGUI EndingText;



    MarkManager markmanager;
    public Vector2[,] cellPositions = new Vector2[8, 8];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas = GetComponentInParent<Canvas>();
        markmanager = GameObject.Find("MarkingManager").GetComponent<MarkManager>();

        WhitePromotiomPanel.gameObject.SetActive(false);
        BlackPromotiomPanel.gameObject.SetActive(false);

        isWhiteTurn = true; // 백 먼저 시작
        isPromotionPanel = false;
        //우선 GameType을 확인
    }

    void Update()
    {
        // 기물 들고 움직이기
        if (Input.GetMouseButtonDown(0)) // 좌클릭
        {
            if (!IsClick && !isPromotionPanel)
            {
                boardPos = GetBoardXY();
                bool trigger = ClickedPieceCheck(boardPos.x, boardPos.y);

                if (trigger)
                {
                    markmanager.MarkGreen_Click(boardPos.x, boardPos.y);
                    markmanager.HighLight_gray(boardPos.x, boardPos.y);

                    PieceBasic piece = HoldingPiece.GetComponent<PieceBasic>();
                    List<Vector2Int> possibleMoves = GetLegalMoves(piece);


                    if (possibleMoves != null)
                    {

                        foreach (Vector2Int move in possibleMoves)
                        {

                            if (PiecePlace(isWhiteTurn, move.x, move.y) == 2)
                                markmanager.MarkCatchPreView(move.x, move.y);

                            else markmanager.MarkMovePreView(move.x, move.y);
                        }
                    }

                    IsClick = true;
                }
                else
                {
                    markmanager.RemoveGreen_Click();
                }
            }

        }

        if (Input.GetMouseButton(0)) {
            if (IsClick)
            {
                boardPos_Compare = GetBoardXY();

                if (boardPos_Compare.x != -1 && boardPos != boardPos_Compare) {
                    markmanager.HighLight_gray(boardPos_Compare.x, boardPos_Compare.y);

                    boardPos = boardPos_Compare;
                }
            }
        }

            //마우스 떼기
            if (Input.GetMouseButtonUp(0)) {
            if (IsClick) {
                markmanager.RemoveGray_Click();

                if (HoldingPiece != null)
                {
                    boardPos = GetBoardXY();

                    PieceBasic piece = HoldingPiece.GetComponent<PieceBasic>();
                    piece.isDragging = false;

                    // 갈 수 있는 영역인지 판단
                    List<Vector2Int> possibleMoves = GetLegalMoves(piece);

                    if (possibleMoves.Contains(boardPos))
                    {// 실제 이동
                        piece.PawnFirstMove = true;


                        //기물 잡는 경우
                        if (PiecePlace(isWhiteTurn, boardPos.x, boardPos.y) == 2)
                        {
                            foreach (Transform pieceinGroup in PieceGroup)
                            {
                                PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();
                                if (basic.x == boardPos.x && basic.y == boardPos.y)
                                {
                                    Destroy(pieceinGroup.gameObject);
                                    CaptureIcon(isWhiteTurn, basic.PieceType);

                                    break;
                                }
                            }
                        }

                        //폰 특수처리
                        if (piece.PieceType == 0)
                        {

                            if (isWhiteTurn)
                            { // 백 

                                //앙파상으로 잡는 경우
                                foreach (Transform pieceinGroup in PieceGroup)
                                {
                                    PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();
                                    if (basic.EnPassant)
                                    {
                                        if (boardPos.x == basic.x && boardPos.x != piece.x)
                                        {

                                            Destroy(pieceinGroup.gameObject);
                                            CaptureIcon(isWhiteTurn, basic.PieceType);
                                            break;
                                        }
                                    }
                                }


                                //폰 첫턴에 두칸 움직이면 앙파상 가능
                                if (piece.y - 2 == boardPos.y) piece.EnPassant = true;

                                // 이동 후 프로모션이 가능한 경우
                                if (boardPos.y == 0) Promotion(boardPos.x, boardPos.y);

                            }
                            else
                            { // 흑

                                //앙파상으로 잡은 경우
                                foreach (Transform pieceinGroup in PieceGroup)
                                {
                                    PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();
                                    if (basic.EnPassant)
                                    {
                                        if (boardPos.x == basic.x && boardPos.x != piece.x)
                                        {
                                            Destroy(pieceinGroup.gameObject);
                                            CaptureIcon(isWhiteTurn, basic.PieceType);
                                            break;
                                        }
                                    }
                                }

                                //폰 첫턴에 두칸 움직이면 앙파상 가능
                                if (piece.y + 2 == boardPos.y) piece.EnPassant = true;

                                //프로모션
                                if (boardPos.y == 7) Promotion(boardPos.x, boardPos.y);
                            }

                        }


                        else if (piece.PieceType == 5)
                        {
                            //왼쪽 캐슬링
                            if (piece.x - 2 == boardPos.x)
                            {
                                foreach (Transform pieceinGroup in PieceGroup)
                                {
                                    PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();

                                    if (basic.ColorType == isWhiteTurn && basic.PieceType == 1 && basic.x == 0)
                                    {
                                        MovePiece(pieceinGroup.gameObject, piece.x - 1, piece.y);
                                    }
                                }
                            }
                            //오른쪽 캐슬링
                            else if (piece.x + 2 == boardPos.x)
                            {
                                foreach (Transform pieceinGroup in PieceGroup)
                                {
                                    PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();

                                    if (basic.ColorType == isWhiteTurn && basic.PieceType == 1 && basic.x == 7)
                                    {
                                        MovePiece(pieceinGroup.gameObject, piece.x + 1, piece.y);
                                    }
                                }
                            }
                        }


                            //턴 종료시 적 기물 앙파상 불가능하게 변경
                            foreach (Transform pieceinGroup in PieceGroup)
                        {
                            PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();
                            if (basic.ColorType != isWhiteTurn && basic.EnPassant)
                            {
                                basic.EnPassant = false;
                            }
                        }

                        MovePiece(HoldingPiece, boardPos.x, boardPos.y);
                        isWhiteTurn = !isWhiteTurn;
                        markmanager.RemoveGreen_Click();


                        //체크메이트 확인
                        StartCoroutine(WaitAndCheckMate());
                    }
                    else
                    {// 원래 자리로
                        MovePiece(HoldingPiece, piece.x, piece.y);
                    }
                }
                IsClick = false;
            }
        }
    }

    IEnumerator WaitAndCheckMate()
    {
        yield return null; // 한 프레임 대기
        CheckMate();
    }

    public bool ClickedPieceCheck(int x,int y){
        foreach (Transform child in PieceGroup.transform)
        {
            PieceBasic piece = child.GetComponent<PieceBasic>();
            if (piece != null && piece.x == x && piece.y == y)
            {
                HoldingPiece = child.gameObject;
                piece.isDragging = true;
                return true;
            }
        }

        // 빈 공간
        return false;
    }
    public void DefineBoardPositions()
    {
        float boardHeight = board.rect.height;
        float boardWidth = board.rect.width;

        float cellHeight = boardHeight / 8f;
        float cellWidth = boardWidth / 8f;

        // 왼쪽 위가 (0,0)
        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                // 각 칸의 중앙 위치 계산 (UI 좌표 기준)
                float posX = -boardWidth / 2 + (x + 0.5f) * cellWidth;
                float posY = boardHeight / 2 - (y + 0.5f) * cellHeight;

                cellPositions[x, y] = new Vector2(posX, posY);
            }
        }
    }

    //시작할 때 기물 배치용 함수
    public void StartSetPiece() {
        //Black
        for (int x = 0; x < 8; x++)
        {
            SetPiece(Pawn_Black, x, 1);
        }
        SetPiece(Rook_Black, 0, 0);
        SetPiece(Knight_Black, 1, 0);
        SetPiece(Bishop_Black, 2, 0);
        SetPiece(Queen_Black, 3, 0);
        SetPiece(King_Black, 4, 0);
        SetPiece(Bishop_Black, 5, 0);
        SetPiece(Knight_Black, 6, 0);
        SetPiece(Rook_Black, 7, 0);

        for (int x = 0; x < 8; x++)
        {
            SetPiece(Pawn_White, x, 6);
        }
        SetPiece(Rook_White, 0, 7);
        SetPiece(Knight_White, 1, 7);
        SetPiece(Bishop_White, 2, 7);
        SetPiece(Queen_White, 3, 7);
        SetPiece(King_White, 4, 7);
        SetPiece(Bishop_White, 5, 7);
        SetPiece(Knight_White, 6, 7);
        SetPiece(Rook_White, 7, 7);

    }

    // 기물 배치
    public void SetPiece(GameObject prefab, int x, int y)
    {
        float cellHeight = board.rect.height / 8f;

        GameObject piece = Instantiate(prefab, PieceGroup);
        RectTransform pieceRect = piece.GetComponent<RectTransform>();

        PieceBasic data = piece.GetComponent<PieceBasic>();
        data.x = x;
        data.y = y;

        pieceRect.anchoredPosition = cellPositions[x, y];

        pieceRect.localScale = new Vector3(scaleFactor, scaleFactor, 1f);

        float newHeight = cellHeight * scaleFactor;
        float ratio = newHeight / pieceRect.rect.height;
        pieceRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newHeight);
        pieceRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, pieceRect.rect.width * ratio);
    }


    public void MovePiece(GameObject Piece, int x, int y) {
        PieceBasic data = Piece.GetComponent<PieceBasic>();
        //정말로 위치가 바뀌는 경우
        if (data.x != x || data.y != y) {
            markmanager.RemoveGreen_Move();
            markmanager.MarkGreen_AfterMove(x, y);
            markmanager.MarkGreen_AfterMove(data.x, data.y);


        }

        float cellHeight = board.rect.height / 8f;

        RectTransform pieceRect = Piece.GetComponent<RectTransform>();
        pieceRect.anchoredPosition = cellPositions[x, y];

        pieceRect.localScale = new Vector3(scaleFactor, scaleFactor, 1f);

        float newHeight = cellHeight * scaleFactor;
        float ratio = newHeight / pieceRect.rect.height;
        pieceRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newHeight);
        pieceRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, pieceRect.rect.width * ratio);

        data.x = x;
        data.y = y;
    }

    public void PieceRenewal()
    {
        float boardHeight = board.rect.height;
        float boardWidth = board.rect.width;

        float cellHeight = boardHeight / 8f;
        float cellWidth = boardWidth / 8f;

        // 1. cellPositions 다시 계산
        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                float posX = -boardWidth / 2 + (x + 0.5f) * cellWidth;
                float posY = boardHeight / 2 - (y + 0.5f) * cellHeight;
                cellPositions[x, y] = new Vector2(posX, posY);
            }
        }

        // 2. board 하위 모든 기물 위치 재조정
        foreach (Transform piece in PieceGroup)
        {
            RectTransform rect = piece.GetComponent<RectTransform>();
            PieceBasic data = piece.GetComponent<PieceBasic>();

            // 위치 재설정
            rect.anchoredPosition = cellPositions[data.x, data.y];

            // 크기 재조정
            float newHeight = cellHeight * scaleFactor;
            float ratio = newHeight / rect.rect.height;
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newHeight);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, rect.rect.width * ratio);

            // scale 유지
            rect.localScale = new Vector3(scaleFactor, scaleFactor, 1f);
        }
    }

    public Vector2Int GetBoardXY() {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            board, Input.mousePosition, null, out localPoint
        );

        // 보드 크기 계산
        float boardWidth = board.rect.width;
        float boardHeight = board.rect.height;

        float cellWidth = boardWidth / 8f;
        float cellHeight = boardHeight / 8f;

        // 로컬 좌표는 (0,0)이 중앙 기준이므로 변환 필요
        float startX = -boardWidth / 2f;
        float startY = boardHeight / 2f;

        // 각 셀 인덱스 계산
        int x = Mathf.FloorToInt((localPoint.x - startX) / cellWidth);
        int y = Mathf.FloorToInt((startY - localPoint.y) / cellHeight);

        // 보드 밖 클릭 방지
        if (x < 0 || x > 7 || y < 0 || y > 7)
            return new Vector2Int(-1, -1); // 범위 밖이면 (-1, -1) 리턴

        return new Vector2Int(x, y);
    }

    // 0 -> 그 위치에 기물 없음 , 1 -> 경로에 아군 기물 , 2-> 경로에 적 기물
    public int PiecePlace(bool Color,int x, int y) {
        foreach (Transform piece in PieceGroup) {
            PieceBasic basic = piece.GetComponent<PieceBasic>();
            if (basic.x == x && basic.y == y)
            {
                if (basic.ColorType == Color) return 1;
                else return 2;
            }
        }
        return 0;
    }

    // true -> 앙파상 가능 , false -> 앙파상 불가능
    public bool PiecePlaceForEnPassant(bool Color, int x, int y) {
        foreach (Transform piece in PieceGroup)
        {
            PieceBasic basic = piece.GetComponent<PieceBasic>();
            if (basic.x == x && basic.y == y && basic.EnPassant)
            {
                if (basic.ColorType != Color) return true;
            }
        }
        return false;
    }
    public void CaptureIcon(bool inputColorType , int PieceType) {
        if (!inputColorType) //백
        {
            GameObject icon;
            if (PieceType == 0)
                icon = Instantiate(WhitePawnIcon, Blackpanel);
            else if(PieceType == 1)
                icon = Instantiate(WhiteRockIcon, Blackpanel);
            else if (PieceType == 2)
                icon = Instantiate(WhiteKnightIcon, Blackpanel);
            else if (PieceType == 3)
                icon = Instantiate(WhiteBishopIcon, Blackpanel);
            else
                icon = Instantiate(WhiteQueenIcon, Blackpanel);

            float iconHeight = Whitepanel.rect.height / 4f;
            float iconWidth = iconHeight;

            RectTransform iconRect = icon.GetComponent<RectTransform>();
            iconRect.sizeDelta = new Vector2(iconWidth, iconHeight);

            //한줄 에 배치할 수 있는 최대 개수
            int iconsPerRow = Mathf.FloorToInt(Blackpanel.rect.width / iconWidth);
            int row = capturedCountWhite / iconsPerRow;
            int col = capturedCountWhite % iconsPerRow;

            // 왼쪽 위 기준으로 오른쪽으로 나열
            float startX = iconWidth / 2;
            float startY = -iconHeight / 2;


            float posX = startX + col * iconWidth;
            float posY = startY - row * iconHeight;

            iconRect.anchoredPosition = new Vector2(posX, posY);

            capturedCountWhite++;
        }
        else {
            GameObject icon;
            if (PieceType == 0)
                icon = Instantiate(BlackPawnIcon, Whitepanel);
            else if (PieceType == 1)
                icon = Instantiate(BlackRockIcon, Whitepanel);
            else if (PieceType == 2)
                icon = Instantiate(BlackKnightIcon, Whitepanel);
            else if (PieceType == 3)
                icon = Instantiate(BlackBishopIcon, Whitepanel);
            else
                icon = Instantiate(BlackQueenIcon, Whitepanel);

            float iconHeight = Whitepanel.rect.height / 4f;
            float iconWidth = iconHeight;

            RectTransform iconRect = icon.GetComponent<RectTransform>();
            iconRect.sizeDelta = new Vector2(iconWidth, iconHeight);

            //한줄 에 배치할 수 있는 최대 개수
            int iconsPerRow = Mathf.FloorToInt(Whitepanel.rect.width / iconWidth);
            int row = capturedCountBlack / iconsPerRow;
            int col = capturedCountBlack % iconsPerRow;

            // 왼쪽 위 기준으로 오른쪽으로 나열
            float startX = iconWidth / 2;
            float startY = -iconHeight / 2;


            float posX = startX + col * iconWidth;
            float posY = startY - row * iconHeight;

            iconRect.anchoredPosition = new Vector2(posX, posY);

            capturedCountBlack++;
        }
    }

    //프로모션 패널 띄우기
    public void Promotion(int x , int y) {
        isPromotionPanel = true;

        // 패널을 띄우고
        if (isWhiteTurn)
        {
            WhitePromotiomPanel.gameObject.SetActive(true);
            WhitePromotiomPanel.anchoredPosition = cellPositions[x, y];

            //위치 변경
            Vector2 pos = WhitePromotiomPanel.anchoredPosition;
            pos.y = 0f;
            WhitePromotiomPanel.anchoredPosition = pos;
        }
        else 
        {
            BlackPromotiomPanel.gameObject.SetActive(true);
            BlackPromotiomPanel.anchoredPosition = cellPositions[x, y];

            //위치 변경
            Vector2 pos = BlackPromotiomPanel.anchoredPosition;
            pos.y = 0f;
            BlackPromotiomPanel.anchoredPosition = pos;
        }


    }

    public void PromotionBtn(int PieceType) {
        /*
         0 -> 백퀸
         1 -> 백나이트
         2 -> 백룩
         3 -> 백비숍

         4 -> 흑퀸
         5 -> 흑나이트
         6 -> 흑룩
         7 -> 흑비숍
         */

        isPromotionPanel = false;

        //기물 변경
        PieceBasic basic = HoldingPiece.GetComponent<PieceBasic>();
        int x = basic.x;
        int y = basic.y;


        if (PieceType == 0) SetPiece(Queen_White, x, y);
        else if (PieceType == 1) SetPiece(Knight_White, x, y);
        else if (PieceType == 2) SetPiece(Rook_White, x, y);
        else if (PieceType == 3) SetPiece(Bishop_White, x, y);

        else if (PieceType == 4) SetPiece(Queen_Black, x, y);
        else if (PieceType == 5) SetPiece(Knight_Black, x, y);
        else if (PieceType == 6) SetPiece(Rook_Black, x, y);
        else SetPiece(Bishop_Black, x, y);

        Destroy(HoldingPiece.gameObject);

        //패널 끄기
        WhitePromotiomPanel.gameObject.SetActive(false);
        BlackPromotiomPanel.gameObject.SetActive(false);
    }


    public GameObject SetPieceGameObject(int x, int y) {
        foreach (Transform pieceinGroup in PieceGroup)
        {
            PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();
            if (basic.x == x && basic.y == y) {
                return pieceinGroup.gameObject;
            }
        }

        return null;
    }

    // 그 좌표에 킹이 있는지 확인
    public bool IsKing(int x, int y)
    {
        foreach (Transform piece in PieceGroup)
        {
            PieceBasic basic = piece.GetComponent<PieceBasic>();
            if (basic.x == x && basic.y == y && basic.PieceType == 5)
            {
                return true;
            }
        }
        return false;
    }

    //적의 모든 기물의 이동경로를 대조해서 그 내 킹이 공격받는지 확인
    public bool isAttackedKing() // true -> 공격받음 , false -> 공격 안받음
    {
        bool NowTurn = isWhiteTurn;
        foreach (Transform pieceinGroup in PieceGroup)
        {
            PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();

            // 적 기물

            //상대 턴 으로 하고 계산후 되돌리기
            isWhiteTurn = !NowTurn;
            List<Vector2Int> possibleMoves = basic.Movement();
            isWhiteTurn = NowTurn;
            foreach (Vector2Int move in possibleMoves)
            {

                if (IsKing(move.x, move.y)) return true;
            }
        }
        return false;
    }

    // 내 기물이 이동시 내 킹이 공격 받는지 확인해서 진짜 갈 수있는 위치만 반환
    public List<Vector2Int> GetLegalMoves(PieceBasic piece) {
        List<Vector2Int> allMoves = piece.Movement(); // 모든 후보 좌표
        List<Vector2Int> legalMoves = new List<Vector2Int>();

        if (piece.PieceType == 5) allMoves = CastlingBetweenAttack(piece);

        foreach (var move in allMoves)
        {
            // 백업
            Vector2Int oldPos = new Vector2Int(piece.x, piece.y);
            GameObject captured = SetPieceGameObject(move.x, move.y); // 해당 위치 기물 저장

            Transform oldParent = null;

            // 임시 이동 시뮬레이션
            piece.x = move.x;
            piece.y = move.y;
            if (captured != null) { 
                oldParent = captured.transform.parent; 
                captured.transform.SetParent(PieceTempGroup); }

            // 공격받지 않으면 합법 수
            if (!isAttackedKing()) legalMoves.Add(move);

            // 복구
            piece.x = oldPos.x;
            piece.y = oldPos.y;
            if (captured != null) {
                captured.transform.SetParent(oldParent);
            }
        }

        return legalMoves;
    }


    public List<Vector2Int> CastlingBetweenAttack(PieceBasic piece)
    {
        List<Vector2Int> allMoves = piece.Movement(); // 모든 후보 좌표
        List<Vector2Int> legalMoves = new List<Vector2Int>();

        foreach (var move in allMoves)
        {
            //왼쪽
            if (piece.x - 2 == move.x) 
            {
                if(!isAttackPose(piece.x - 1, piece.y) && !isAttackPose(piece.x - 2, piece.y)) legalMoves.Add(move);
            }
            //오른쪽
            else if (piece.x - 2 == move.x)
            {
                if (!isAttackPose(piece.x - 1, piece.y) && !isAttackPose(piece.x - 2, piece.y)) legalMoves.Add(move);
            }
            else legalMoves.Add(move);
        }

        return legalMoves;
    }


    public bool isAttackPose(int inputx, int inputy) {
        bool NowTurn = isWhiteTurn;
        foreach (Transform pieceinGroup in PieceGroup)
        {
            PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();

            // 적 기물

            //상대 턴 으로 하고 계산후 되돌리기
            isWhiteTurn = !NowTurn;
            List<Vector2Int> possibleMoves = basic.Movement();
            isWhiteTurn = NowTurn;
            foreach (Vector2Int move in possibleMoves)
            {

                if (move.x == inputx && move.y == inputy) return true;
            }
        }
        return false;
    }


    //true -> 움직인 적 있음 , false -> 움직인적 없음
    public bool RockMoved(bool ColorType, bool isLeft)// true -> left , false -> right
    {
        foreach (Transform pieceinGroup in PieceGroup)
        {
            PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();

            if (basic.ColorType == ColorType && basic.PieceType == 1 && !basic.PawnFirstMove) {

                if (isLeft)
                {
                    if (basic.x == 0) return false;
                }
                else
                {
                    if (basic.x == 7) return false;
                }
            }
        }

        return true;
    }


    //체크메이트와 스테일 메이트
    public void CheckMate() {

        // 내 기물의 경로를 모두 조회해서 이동할 수 있는 기물이 있는지 체크
        foreach (Transform pieceinGroup in PieceGroup) {

            PieceBasic basic = pieceinGroup.GetComponent<PieceBasic>();

            if (basic.ColorType == isWhiteTurn) {

                List<Vector2Int> possibleMoves = GetLegalMoves(basic);

                if (possibleMoves.Count != 0) {
                    return;
                }
            }
        }

        // 갈 수 있는 곳이 없다는 뜻
        isPromotionPanel = true; //기물 이동 기능을 막고
        EndingPnael.gameObject.SetActive(true);

        // 스테일 메이트인지 확인 ( 킹이 공격받고 있는지)
        if (isAttackedKing())
        {
            if (isWhiteTurn) EndingText.text = "Balck Win! \n for CheckMate.";
            else EndingText.text = "White Win! \n for CheckMate.";
        }
        else {
            EndingText.text = "Draw! \n for StaleMate.";
        }
    }
}
