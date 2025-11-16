using UnityEngine;

public class BoardSize : MonoBehaviour
{
    private RectTransform rectTransform;
    private Vector2 lastScreenSize;

    public GameManager gamemanager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        UpdateBoardSize();

        gamemanager.DefineBoardPositions();
        gamemanager.StartSetPiece();
    }

    // Update is called once per frame
    void Update()
    {
        if (Screen.width != lastScreenSize.x || Screen.height != lastScreenSize.y)
        {
            UpdateBoardSize();
        }
    }

    void UpdateBoardSize()
    {
        // 현재 화면 크기 저장
        lastScreenSize = new Vector2(Screen.width, Screen.height);

        // 화면 높이를 기준으로 정사각형 설정
        float size = Screen.height;

        // UI Canvas 상에서 사이즈 반영
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);

        // 중앙 정렬
        rectTransform.anchoredPosition = Vector2.zero;

        //바뀐 기물 위치 정렬
        gamemanager.PieceRenewal();
    }
}
