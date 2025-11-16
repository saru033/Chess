using UnityEngine;

public class MarkManager : MonoBehaviour
{
    public GameManager gamemanager;
    public RectTransform MarkRedGroup;
    public RectTransform MarkArrowGroup;
    public RectTransform board;

    public GameObject redMarkPrefab;
    public GameObject ArrowPrefab;


    // 기물 들고 움직일 때 쓸 프리팹
    public GameObject greenMarkPrefab;
    public GameObject MoveHighlightPrefab;
    public GameObject greenMark_AfterMovePrefab;
    public GameObject MovePreViewPrefab;
    public GameObject CatchPreViewPrefab;

    private Vector2Int StartCoord;
    private Vector2Int EndCoord;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // 좌클릭
        {
            foreach (Transform child in MarkRedGroup.transform)
            {
                if (child.CompareTag("Red"))
                {
                    Destroy(child.gameObject);
                }
                else if (child.CompareTag("GreenMove"))
                {
                    child.gameObject.SetActive(true);
                }
            }


            foreach (Transform child in MarkArrowGroup.transform)
            {
                Destroy(child.gameObject);
            }
        }


        if (Input.GetMouseButtonDown(1)) // 우클릭
        {
            StartCoord = gamemanager.GetBoardXY();

            foreach (Transform child in MarkRedGroup.transform)
            {
                if (child.CompareTag("Green"))
                {
                    Destroy(child.gameObject);
                }
            }
        }

        if (Input.GetMouseButtonUp(1)) {
            EndCoord = gamemanager.GetBoardXY();

            // 클릭 마크
            if (StartCoord == EndCoord)
            {
                if (EndCoord.x != -1)
                {
                    MarkRed(EndCoord.x, EndCoord.y);
                }
            }
            // 화살표 마크
            else {
                if (EndCoord.x != -1 && StartCoord.x != -1) {
                    MarkArrow(StartCoord.x, StartCoord.y, EndCoord.x, EndCoord.y);
                }

            }
        }
    }


    public void RemoveGreen_Click() {
        foreach (Transform child in MarkRedGroup.transform)
        {
            if (child.CompareTag("Green"))
            {
                Destroy(child.gameObject);
            }
        }
    }
    public void RemoveGray_Click()
    {
        foreach (Transform child in MarkRedGroup.transform)
        {
            if (child.CompareTag("gray"))
            {
                Destroy(child.gameObject);
            }
        }
    }

    public void RemoveGreen_Move()
    {
        foreach (Transform child in MarkRedGroup.transform)
        {
            if (child.CompareTag("GreenMove"))
            {
                Destroy(child.gameObject);
            }
        }
    }

    public void MarkRed(int x, int y)
    {
        {
            // 이미 마크가 있는지 검사
            Transform existingMark = null;
            foreach (Transform child in MarkRedGroup.transform)
            {
                ArrowBasic piece = child.GetComponent<ArrowBasic>();
                if (piece != null && piece.StartX == x && piece.StartY == y)
                {
                    if (child.CompareTag("Red")) {
                        existingMark = child;
                        break;
                    }
                }
            }

            if (existingMark != null)
            {
                // 이미 존재 → 삭제
                Destroy(existingMark.gameObject);

                //움직여서 생긴 초록 마크가 다시 활성화
                foreach (Transform child in MarkRedGroup.transform)
                {
                    if (child.CompareTag("GreenMove"))
                    {
                        ArrowBasic child2 = child.GetComponent<ArrowBasic>();

                        if (child2.StartX == x & child2.StartY == y)
                        {
                            child.gameObject.SetActive(true);
                        }
                    }
                }

            }
            else
            {
                //움직여서 생긴 초록 마크가 있다면 일단 비활성화
                foreach (Transform child in MarkRedGroup.transform)
                {
                    if (child.CompareTag("GreenMove"))
                    {
                        ArrowBasic child2 = child.GetComponent<ArrowBasic>();

                        if (child2.StartX == x & child2.StartY == y) {
                            child.gameObject.SetActive(false);
                        }
                    }
                }

                float cellHeight = board.rect.height / 8f;
                float cellWidth = board.rect.width / 8f;

                GameObject currentMark = Instantiate(redMarkPrefab, MarkRedGroup);

                RectTransform markRect = currentMark.GetComponent<RectTransform>();

                // 위치 중앙 정렬
                markRect.anchoredPosition = gamemanager.cellPositions[x, y];

                // 셀 크기에 맞춰 사이즈 조정
                markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cellHeight);
                markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, cellWidth);

                ArrowBasic piece = currentMark.GetComponent<ArrowBasic>();
                piece.StartX = x;
                piece.StartY = y;
            }
        }
    }

    public void MarkArrow(int startX, int startY, int endX, int endY)
    {
        //이미 마크가 있는지 확인
        Transform existingMark = null;
        foreach (Transform child in MarkArrowGroup.transform)
        {
            ArrowBasic basic = child.GetComponent<ArrowBasic>();
            if (basic != null && basic.StartX == startX && basic.StartY == startY && basic.EndX == endX && basic.EndY == endY)
            {
                existingMark = child;
                break;
            }
        }

        if (existingMark != null)
        {
            // 이미 존재 → 삭제
            Destroy(existingMark.gameObject);
        }
        else
        {
            GameObject ArrowCurrent = Instantiate(ArrowPrefab, MarkArrowGroup);
            RectTransform arrowRect = ArrowCurrent.GetComponent<RectTransform>();


            //셀 중심 좌표
            Vector2 startPos = gamemanager.cellPositions[startX, startY];
            Vector2 endPos = gamemanager.cellPositions[endX, endY];


            Transform ArrowEdge = ArrowCurrent.transform.Find("Arrow_Edge");
            RectTransform ArrowEdgeRect = ArrowEdge.GetComponent<RectTransform>();
            float edgeHeight = ArrowEdgeRect.rect.height * ArrowEdgeRect.lossyScale.y;
            Vector2 dir = endPos - startPos;
            float distance = (dir.magnitude * 5f) - (edgeHeight * 5f);

            Transform ArrowBody = ArrowCurrent.transform.Find("Arrow_Body");
            RectTransform ArrowBodyRect = ArrowBody.GetComponent<RectTransform>();

            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

            // 몸통 길이 늘리기
            ArrowBodyRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, distance);

            arrowRect.anchoredPosition = endPos;
            arrowRect.localRotation = Quaternion.Euler(0, 0, angle);


            ArrowBasic basic = ArrowCurrent.GetComponent<ArrowBasic>();
            basic.StartX = startX;
            basic.StartY = startY;
            basic.EndX = endX;
            basic.EndY = endY;
        }
    }

    // 기물을 들고 움직일 때 사용
    public void MarkGreen_Click(int x, int y)
    {
        foreach (Transform child in MarkRedGroup.transform)
        {
            if (child.CompareTag("Green"))
            {
                Destroy(child.gameObject);
            }
        }

        float cellHeight = board.rect.height / 8f;
        float cellWidth = board.rect.width / 8f;

        GameObject currentMark = Instantiate(greenMarkPrefab, MarkRedGroup);

        RectTransform markRect = currentMark.GetComponent<RectTransform>();

        // 위치 중앙 정렬
        markRect.anchoredPosition = gamemanager.cellPositions[x, y];

        // 셀 크기에 맞춰 사이즈 조정
        markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cellHeight);
        markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, cellWidth);

        ArrowBasic piece = currentMark.GetComponent<ArrowBasic>();
        piece.StartX = x;
        piece.StartY = y;
    }

    //든 기물 이동경로 표시 ( Green이랑 같은 취급)
    public void MarkMovePreView(int x, int y)
    {
        float cellHeight = board.rect.height / 8f;
        float cellWidth = board.rect.width / 8f;

        GameObject currentMark = Instantiate(MovePreViewPrefab, MarkRedGroup);

        RectTransform markRect = currentMark.GetComponent<RectTransform>();

        // 셀 크기에 맞춰 사이즈 조정
        markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cellHeight * 0.3f);
        markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, cellHeight * 0.3f);

        // 위치 중앙 정렬
        markRect.anchoredPosition = gamemanager.cellPositions[x, y];

        ArrowBasic piece = currentMark.GetComponent<ArrowBasic>();
        piece.StartX = x;
        piece.StartY = y;
    }

    public void MarkCatchPreView(int x, int y)
    {
        float cellHeight = board.rect.height / 8f;
        float cellWidth = board.rect.width / 8f;

        GameObject currentMark = Instantiate(CatchPreViewPrefab, MarkRedGroup);

        RectTransform markRect = currentMark.GetComponent<RectTransform>();

        // 셀 크기에 맞춰 사이즈 조정
        markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cellHeight);
        markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, cellWidth);

        // 위치 중앙 정렬
        markRect.anchoredPosition = gamemanager.cellPositions[x, y];

        ArrowBasic piece = currentMark.GetComponent<ArrowBasic>();
        piece.StartX = x;
        piece.StartY = y;
    }

    public void MarkGreen_AfterMove(int x, int y) {
        float cellHeight = board.rect.height / 8f;
        float cellWidth = board.rect.width / 8f;

        GameObject currentMark = Instantiate(greenMark_AfterMovePrefab, MarkRedGroup);

        RectTransform markRect = currentMark.GetComponent<RectTransform>();

        // 위치 중앙 정렬
        markRect.anchoredPosition = gamemanager.cellPositions[x, y];

        // 셀 크기에 맞춰 사이즈 조정
        markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cellHeight);
        markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, cellWidth);

        ArrowBasic piece = currentMark.GetComponent<ArrowBasic>();
        piece.StartX = x;
        piece.StartY = y;
    }

    public void HighLight_gray(int x, int y) {
        foreach (Transform child in MarkRedGroup.transform)
        {
            if (child.CompareTag("gray"))
            {
                Destroy(child.gameObject);
            }
        }

        float cellHeight = board.rect.height / 8f;
        float cellWidth = board.rect.width / 8f;

        GameObject currentMark = Instantiate(MoveHighlightPrefab, MarkRedGroup);

        RectTransform markRect = currentMark.GetComponent<RectTransform>();

        // 위치 중앙 정렬
        markRect.anchoredPosition = gamemanager.cellPositions[x, y];

        // 셀 크기에 맞춰 사이즈 조정
        markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, cellHeight);
        markRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, cellWidth);

        ArrowBasic piece = currentMark.GetComponent<ArrowBasic>();
        piece.StartX = x;
        piece.StartY = y;
    }
}
